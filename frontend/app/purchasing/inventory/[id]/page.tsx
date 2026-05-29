'use client'

import { useParams, useRouter } from 'next/navigation'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, Trash2, ArrowDown, ArrowUp, ArrowRight, Settings } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import { INVENTORY_MOVEMENT_TYPE_OPTIONS, INVENTORY_MOVEMENT_TYPE_VARIANT } from '@/features/purchasing/types'

const typeIcon: Record<string, React.ReactNode> = {
  Entry: <ArrowDown className="h-4 w-4 text-emerald-600" />,
  Output: <ArrowUp className="h-4 w-4 text-amber-600" />,
  Transfer: <ArrowRight className="h-4 w-4 text-blue-600" />,
  Adjustment: <Settings className="h-4 w-4 text-violet-600" />,
}

export default function InventoryItemDetailPage() {
  const { id } = useParams<{ id: string }>()
  const router = useRouter()
  const queryClient = useQueryClient()

  const { data, isLoading } = useQuery({
    queryKey: ['inventory-item', id],
    queryFn: () => purchasingService.getInventoryItemById(id),
  })

  const { data: movementsData } = useQuery({
    queryKey: ['inventory-movements', id],
    queryFn: () => purchasingService.getInventoryMovements(id),
  })

  const deleteMutation = useMutation({
    mutationFn: () => purchasingService.deleteInventoryItem(id),
    onSuccess: () => { queryClient.invalidateQueries({ queryKey: ['inventory'] }); router.push('/purchasing/inventory') },
  })

  if (isLoading || !data?.value) {
    return <DashboardShell><div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div></DashboardShell>
  }

  const item = data.value
  const movements = movementsData?.value ?? []

  return (
    <DashboardShell>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon-sm" onClick={() => router.push('/purchasing/inventory')}>
            <ArrowLeft className="h-4 w-4" />
          </Button>
          <div>
            <h1 className="text-xl font-semibold">{item.name}</h1>
            <p className="text-sm text-muted-foreground">
              {item.quantity} {item.unit} disponível(is)
              {item.isLowStock && <span className="ml-2 text-destructive font-medium">⚠ Estoque baixo</span>}
            </p>
          </div>
        </div>
        <Button variant="destructive" size="sm" onClick={() => { if (confirm('Excluir item?')) deleteMutation.mutate() }} disabled={deleteMutation.isPending}>
          <Trash2 className="h-4 w-4 mr-1" />
          Excluir
        </Button>
      </div>

      <div className="grid grid-cols-2 gap-6">
        <Card>
          <CardHeader><CardTitle className="text-sm">Detalhes do Item</CardTitle></CardHeader>
          <CardContent className="space-y-3 text-sm">
            <div className="flex justify-between"><span className="text-muted-foreground">Nome</span><span>{item.name}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Quantidade</span><span className={item.isLowStock ? 'text-destructive font-medium' : 'font-medium'}>{item.quantity} {item.unit}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Estoque Mínimo</span><span>{item.minimumStock} {item.unit}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Localização</span><span>{item.location ?? '-'}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Categoria</span><span>{item.categoryName ?? '-'}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Criado em</span><span>{formatDate(item.createdAt)}</span></div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader><CardTitle className="text-sm">Movimentações Recentes</CardTitle></CardHeader>
          <CardContent>
            {movements.length === 0 && (
              <p className="text-sm text-muted-foreground">Nenhuma movimentação registrada.</p>
            )}
            <div className="space-y-2">
              {movements.slice(0, 5).map((m) => (
                <div key={m.id} className="flex items-center justify-between border-b pb-2 last:border-0">
                  <div className="flex items-center gap-2">
                    {typeIcon[m.type]}
                    <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${INVENTORY_MOVEMENT_TYPE_VARIANT[m.type] ?? ''}`}>
                      {INVENTORY_MOVEMENT_TYPE_OPTIONS.find(o => o.value === m.type)?.label ?? m.type}
                    </span>
                    <span className="text-sm">{m.quantity} {item.unit}</span>
                  </div>
                  <div className="text-right">
                    <p className="text-xs text-muted-foreground">{m.previousQuantity} → {m.newQuantity}</p>
                    <p className="text-xs text-muted-foreground">{formatDate(m.createdAt)}</p>
                  </div>
                </div>
              ))}
            </div>
            {movements.length > 0 && (
              <Button variant="ghost" size="sm" className="w-full mt-2" onClick={() => router.push('/purchasing/inventory/movements')}>
                Ver todas as movimentações
              </Button>
            )}
          </CardContent>
        </Card>
      </div>
    </DashboardShell>
  )
}
