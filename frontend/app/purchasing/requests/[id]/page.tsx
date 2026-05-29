'use client'

import { useParams, useRouter } from 'next/navigation'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, Send, CheckCircle, XCircle } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import {
  REQUEST_STATUS_OPTIONS, REQUEST_STATUS_VARIANT, PRIORITY_VARIANT,
  APPROVAL_STEP_STATUS_VARIANT, formatCurrency,
} from '@/features/purchasing/types'
import { useState } from 'react'

export default function PurchaseRequestDetailPage() {
  const { id } = useParams<{ id: string }>()
  const router = useRouter()
  const queryClient = useQueryClient()
  const [rejectReason, setRejectReason] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['purchasing-request', id],
    queryFn: () => purchasingService.getRequestById(id),
  })

  const submitMutation = useMutation({
    mutationFn: () => purchasingService.submitRequest(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['purchasing-request', id] }),
  })

  const approveMutation = useMutation({
    mutationFn: () => purchasingService.approveRequest(id, '00000000-0000-0000-0000-000000000001', 'Aprovado'),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['purchasing-request', id] }),
  })

  const rejectMutation = useMutation({
    mutationFn: () => purchasingService.rejectRequest(id, '00000000-0000-0000-0000-000000000001', rejectReason),
    onSuccess: () => { queryClient.invalidateQueries({ queryKey: ['purchasing-request', id] }); setRejectReason('') },
  })

  const deleteMutation = useMutation({
    mutationFn: () => purchasingService.deleteRequest(id),
    onSuccess: () => { queryClient.invalidateQueries({ queryKey: ['purchasing-requests'] }); router.push('/purchasing/requests') },
  })

  if (isLoading || !data?.value) {
    return <DashboardShell><div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div></DashboardShell>
  }

  const request = data.value

  return (
    <DashboardShell>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon-sm" onClick={() => router.push('/purchasing/requests')}>
            <ArrowLeft className="h-4 w-4" />
          </Button>
          <div>
            <div className="flex items-center gap-2">
              <h1 className="text-xl font-semibold">{request.requestNumber}</h1>
              <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${REQUEST_STATUS_VARIANT[request.status] ?? ''}`}>
                {REQUEST_STATUS_OPTIONS.find(s => s.value === request.status)?.label ?? request.status}
              </span>
              <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${PRIORITY_VARIANT[request.priority] ?? ''}`}>
                {request.priority}
              </span>
            </div>
            <p className="text-sm text-muted-foreground mt-1">{request.title}</p>
          </div>
        </div>
        <div className="flex items-center gap-2">
          {request.status === 'Draft' && (
            <>
              <Button size="sm" onClick={() => submitMutation.mutate()} disabled={submitMutation.isPending}>
                <Send className="h-4 w-4 mr-1" />
                Submeter
              </Button>
              <Button variant="destructive" size="sm" onClick={() => { if (confirm('Excluir solicitação?')) deleteMutation.mutate() }} disabled={deleteMutation.isPending}>
                Excluir
              </Button>
            </>
          )}
          {request.status === 'PendingApproval' && (
            <>
              <Button size="sm" onClick={() => approveMutation.mutate()} disabled={approveMutation.isPending}>
                <CheckCircle className="h-4 w-4 mr-1" />
                Aprovar
              </Button>
              <div className="flex items-center gap-2">
                <input
                  type="text"
                  value={rejectReason}
                  onChange={(e) => setRejectReason(e.target.value)}
                  placeholder="Motivo da rejeição"
                  className="h-8 rounded-lg border border-input bg-transparent px-2.5 text-sm"
                />
                <Button variant="destructive" size="sm" onClick={() => rejectMutation.mutate()} disabled={rejectMutation.isPending || !rejectReason}>
                  <XCircle className="h-4 w-4 mr-1" />
                  Rejeitar
                </Button>
              </div>
            </>
          )}
        </div>
      </div>

      <div className="grid grid-cols-3 gap-6">
        <div className="col-span-2 space-y-6">
          <Card>
            <CardHeader><CardTitle className="text-sm">Itens da Solicitação</CardTitle></CardHeader>
            <CardContent>
              <div className="space-y-2">
                {request.items.map((item) => (
                  <div key={item.id} className="flex items-center justify-between border-b pb-2 last:border-0">
                    <div>
                      <p className="text-sm font-medium">{item.productName}</p>
                      <p className="text-xs text-muted-foreground">{item.quantity} {item.unit} × {formatCurrency(item.estimatedPrice)}</p>
                    </div>
                    <span className="text-sm font-medium">{formatCurrency(item.quantity * item.estimatedPrice)}</span>
                  </div>
                ))}
                <div className="flex items-center justify-between pt-2 border-t font-medium">
                  <span>Total Estimado</span>
                  <span>{formatCurrency(request.totalEstimatedValue)}</span>
                </div>
              </div>
            </CardContent>
          </Card>

          {request.approvalSteps.length > 0 && (
            <Card>
              <CardHeader><CardTitle className="text-sm">Fluxo de Aprovação</CardTitle></CardHeader>
              <CardContent>
                <div className="space-y-3">
                  {request.approvalSteps.map((step) => (
                    <div key={step.id} className="flex items-center justify-between">
                      <div className="flex items-center gap-2">
                        <span className="text-xs text-muted-foreground">Nível {step.level}</span>
                        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${APPROVAL_STEP_STATUS_VARIANT[step.status] ?? ''}`}>
                          {step.status}
                        </span>
                      </div>
                      {step.comments && <span className="text-xs text-muted-foreground">{step.comments}</span>}
                      {step.approvedAt && <span className="text-xs text-muted-foreground">{formatDate(step.approvedAt)}</span>}
                    </div>
                  ))}
                </div>
              </CardContent>
            </Card>
          )}
        </div>

        <div className="space-y-4">
          <Card>
            <CardHeader><CardTitle className="text-sm">Detalhes</CardTitle></CardHeader>
            <CardContent className="space-y-2 text-sm">
              <div className="flex justify-between"><span className="text-muted-foreground">Criado em</span><span>{formatDate(request.createdAt)}</span></div>
              {request.neededByDate && <div className="flex justify-between"><span className="text-muted-foreground">Necessário até</span><span>{formatDate(request.neededByDate)}</span></div>}
              {request.justification && <div><span className="text-muted-foreground">Justificativa</span><p className="mt-1">{request.justification}</p></div>}
              {request.rejectedReason && <div><span className="text-muted-foreground">Motivo rejeição</span><p className="mt-1 text-red-600">{request.rejectedReason}</p></div>}
            </CardContent>
          </Card>
        </div>
      </div>
    </DashboardShell>
  )
}
