'use client'

import { useParams, useRouter } from 'next/navigation'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, UserPlus, RotateCcw, Trash2 } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import { formatCurrency } from '@/features/purchasing/types'
import { ASSET_STATUS_OPTIONS, ASSET_STATUS_VARIANT } from '@/features/purchasing/types'

export default function AssetDetailPage() {
  const { id } = useParams<{ id: string }>()
  const router = useRouter()
  const queryClient = useQueryClient()

  const { data, isLoading } = useQuery({
    queryKey: ['asset', id],
    queryFn: () => purchasingService.getAssetById(id),
  })

  const returnMutation = useMutation({
    mutationFn: () => purchasingService.returnAsset(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['asset', id] }),
  })

  const deleteMutation = useMutation({
    mutationFn: () => purchasingService.deleteAsset(id),
    onSuccess: () => { queryClient.invalidateQueries({ queryKey: ['assets'] }); router.push('/purchasing/assets') },
  })

  if (isLoading || !data?.value) {
    return <DashboardShell><div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div></DashboardShell>
  }

  const asset = data.value

  return (
    <DashboardShell>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon-sm" onClick={() => router.push('/purchasing/assets')}>
            <ArrowLeft className="h-4 w-4" />
          </Button>
          <div>
            <div className="flex items-center gap-2">
              <h1 className="text-xl font-semibold">{asset.name}</h1>
              <span className="font-mono text-sm text-muted-foreground">{asset.assetTag}</span>
              <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${ASSET_STATUS_VARIANT[asset.status] ?? ''}`}>
                {ASSET_STATUS_OPTIONS.find(s => s.value === asset.status)?.label ?? asset.status}
              </span>
            </div>
            {asset.categoryName && <p className="text-sm text-muted-foreground mt-1">{asset.categoryName}</p>}
          </div>
        </div>
        <div className="flex items-center gap-2">
          {asset.status === 'Assigned' && (
            <Button size="sm" onClick={() => returnMutation.mutate()} disabled={returnMutation.isPending}>
              <RotateCcw className="h-4 w-4 mr-1" />
              Devolver
            </Button>
          )}
          <Button variant="destructive" size="sm" onClick={() => { if (confirm('Excluir ativo?')) deleteMutation.mutate() }} disabled={deleteMutation.isPending}>
            <Trash2 className="h-4 w-4 mr-1" />
            Excluir
          </Button>
        </div>
      </div>

      <div className="grid grid-cols-2 gap-6">
        <Card>
          <CardHeader><CardTitle className="text-sm">Informações do Ativo</CardTitle></CardHeader>
          <CardContent className="space-y-3 text-sm">
            <div className="flex justify-between"><span className="text-muted-foreground">Tag</span><span className="font-mono">{asset.assetTag}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Nome</span><span>{asset.name}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Categoria</span><span>{asset.categoryName ?? '-'}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Número de Série</span><span>{asset.serialNumber ?? '-'}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Localização</span><span>{asset.location ?? '-'}</span></div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader><CardTitle className="text-sm">Aquisição e Atribuição</CardTitle></CardHeader>
          <CardContent className="space-y-3 text-sm">
            <div className="flex justify-between"><span className="text-muted-foreground">Data de Compra</span><span>{asset.purchaseDate ? formatDate(asset.purchaseDate) : '-'}</span></div>
            <div className="flex justify-between"><span className="text-muted-foreground">Valor</span><span>{formatCurrency(asset.purchaseValue)}</span></div>
            <div className="flex justify-between">
              <span className="text-muted-foreground">Atribuído a</span>
              <span>{asset.assignedToUserId ? 'Usuário atribuído' : 'Disponível'}</span>
            </div>
            {asset.assignedAt && <div className="flex justify-between"><span className="text-muted-foreground">Atribuído em</span><span>{formatDate(asset.assignedAt)}</span></div>}
            {asset.returnedAt && <div className="flex justify-between"><span className="text-muted-foreground">Devolvido em</span><span>{formatDate(asset.returnedAt)}</span></div>}
          </CardContent>
        </Card>
      </div>
    </DashboardShell>
  )
}
