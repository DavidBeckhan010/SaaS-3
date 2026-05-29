'use client'

import { useQuery } from '@tanstack/react-query'
import { ArrowDown, ArrowUp, ArrowRight, Settings } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import { INVENTORY_MOVEMENT_TYPE_OPTIONS, INVENTORY_MOVEMENT_TYPE_VARIANT } from '@/features/purchasing/types'

const typeIcon: Record<string, React.ReactNode> = {
  Entry: <ArrowDown className="h-4 w-4 text-emerald-600" />,
  Output: <ArrowUp className="h-4 w-4 text-amber-600" />,
  Transfer: <ArrowRight className="h-4 w-4 text-blue-600" />,
  Adjustment: <Settings className="h-4 w-4 text-violet-600" />,
}

export default function InventoryMovementsPage() {
  const { data, isLoading } = useQuery({
    queryKey: ['inventory-movements'],
    queryFn: () => purchasingService.getInventoryMovements(),
  })

  const movements = data?.value ?? []

  return (
    <DashboardShell>
      <PageHeader
        title="Movimentações de Estoque"
        description="Histórico de todas as movimentações"
      />

      <div className="mt-6 space-y-3">
        {movements.length === 0 && !isLoading && (
          <div className="flex items-center justify-center py-12 text-sm text-muted-foreground border-2 border-dashed rounded-lg">
            Nenhuma movimentação encontrada
          </div>
        )}

        {movements.map((m) => (
          <Card key={m.id}>
            <CardContent className="flex items-center justify-between py-4">
              <div className="flex items-center gap-3">
                {typeIcon[m.type]}
                <div>
                  <p className="text-sm font-medium">{m.itemName}</p>
                  <p className="text-xs text-muted-foreground">
                    {m.previousQuantity} → {m.newQuantity} ({m.type === 'Entry' || m.type === 'Adjustment' ? '+' : '-'}{m.quantity})
                  </p>
                </div>
              </div>
              <div className="text-right">
                <Badge className={INVENTORY_MOVEMENT_TYPE_VARIANT[m.type] ?? ''}>
                  {INVENTORY_MOVEMENT_TYPE_OPTIONS.find(o => o.value === m.type)?.label ?? m.type}
                </Badge>
                <p className="text-xs text-muted-foreground mt-1">{formatDate(m.createdAt)}</p>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </DashboardShell>
  )
}
