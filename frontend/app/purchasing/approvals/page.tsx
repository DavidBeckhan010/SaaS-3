'use client'

import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { CheckCircle, XCircle, Clock } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import { REQUEST_STATUS_VARIANT, formatCurrency } from '@/features/purchasing/types'

export default function PurchasingApprovalsPage() {
  const router = useRouter()
  const queryClient = useQueryClient()

  const { data } = useQuery({
    queryKey: ['purchasing-requests', { status: 'PendingApproval' }],
    queryFn: () => purchasingService.getRequests({ status: 'PendingApproval' }),
  })

  const approveMutation = useMutation({
    mutationFn: (id: string) => purchasingService.approveRequest(id, '00000000-0000-0000-0000-000000000001', 'Aprovado'),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['purchasing-requests'] }),
  })

  const rejectMutation = useMutation({
    mutationFn: (id: string) => purchasingService.rejectRequest(id, '00000000-0000-0000-0000-000000000001', 'Rejeitado pelo aprovador'),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['purchasing-requests'] }),
  })

  const requests = data?.value ?? []

  return (
    <DashboardShell>
      <PageHeader
        title="Aprovações Pendentes"
        description="Solicitações aguardando aprovação"
      />

      <div className="mt-6 space-y-4">
        {requests.length === 0 && (
          <div className="flex items-center justify-center py-12 text-sm text-muted-foreground border-2 border-dashed rounded-lg">
            Nenhuma aprovação pendente
          </div>
        )}

        {requests.map((req) => (
          <Card key={req.id}>
            <CardHeader className="flex flex-row items-center justify-between">
              <div>
                <CardTitle className="text-sm flex items-center gap-2">
                  <Clock className="h-4 w-4 text-amber-600" />
                  {req.requestNumber} — {req.title}
                </CardTitle>
                <p className="text-xs text-muted-foreground mt-1">
                  Nível {req.currentApprovalLevel} • {req.itemCount} itens • {formatCurrency(req.totalEstimatedValue)}
                </p>
              </div>
              <div className="flex items-center gap-2">
                <Button size="sm" onClick={() => router.push(`/purchasing/requests/${req.id}`)}>
                  Ver Detalhes
                </Button>
                <Button size="sm" variant="outline" onClick={() => approveMutation.mutate(req.id)} disabled={approveMutation.isPending}>
                  <CheckCircle className="h-4 w-4 mr-1" />
                  Aprovar
                </Button>
                <Button size="sm" variant="destructive" onClick={() => rejectMutation.mutate(req.id)} disabled={rejectMutation.isPending}>
                  <XCircle className="h-4 w-4 mr-1" />
                  Rejeitar
                </Button>
              </div>
            </CardHeader>
          </Card>
        ))}
      </div>
    </DashboardShell>
  )
}
