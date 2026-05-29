'use client'

import { useRouter } from 'next/navigation'
import { useQuery } from '@tanstack/react-query'
import { ShoppingCart, FileText, Clock, CheckCircle, XCircle, Package } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { purchasingService } from '@/features/purchasing/services'

export default function PurchasingDashboardPage() {
  const router = useRouter()

  const { data } = useQuery({
    queryKey: ['purchasing-requests'],
    queryFn: () => purchasingService.getRequests(),
  })

  const requests = data?.value ?? []
  const stats = {
    total: requests.length,
    pending: requests.filter(r => r.status === 'PendingApproval').length,
    approved: requests.filter(r => r.status === 'Approved').length,
    rejected: requests.filter(r => r.status === 'Rejected').length,
  }

  const cards = [
    { title: 'Total Solicitações', value: stats.total, icon: FileText, color: 'text-blue-600' },
    { title: 'Pendentes Aprovação', value: stats.pending, icon: Clock, color: 'text-amber-600' },
    { title: 'Aprovadas', value: stats.approved, icon: CheckCircle, color: 'text-emerald-600' },
    { title: 'Rejeitadas', value: stats.rejected, icon: XCircle, color: 'text-red-600' },
  ]

  return (
    <DashboardShell>
      <div className="space-y-6">
        <PageHeader
          title="Compras"
          description="Gestão de solicitações de compra"
        />

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
          {cards.map((card) => (
            <Card key={card.title} className="cursor-pointer hover:border-primary/50 transition-colors" onClick={() => router.push('/purchasing/requests')}>
              <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
                <CardTitle className="text-sm font-medium">{card.title}</CardTitle>
                <card.icon className={`h-4 w-4 ${card.color}`} />
              </CardHeader>
              <CardContent>
                <div className="text-2xl font-bold">{card.value}</div>
              </CardContent>
            </Card>
          ))}
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card className="cursor-pointer hover:border-primary/50 transition-colors" onClick={() => router.push('/purchasing/requests')}>
            <CardHeader>
              <CardTitle className="text-base flex items-center gap-2">
                <FileText className="h-4 w-4" />
                Solicitações Recentes
              </CardTitle>
            </CardHeader>
            <CardContent>
              {requests.length === 0 ? (
                <p className="text-sm text-muted-foreground">Nenhuma solicitação encontrada.</p>
              ) : (
                <div className="space-y-2">
                  {requests.slice(0, 5).map((req) => (
                    <div key={req.id} className="flex items-center justify-between text-sm">
                      <span className="font-medium">{req.requestNumber}</span>
                      <span className="text-muted-foreground">{req.title}</span>
                    </div>
                  ))}
                </div>
              )}
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle className="text-base flex items-center gap-2">
                <Package className="h-4 w-4" />
                Ações Rápidas
              </CardTitle>
            </CardHeader>
            <CardContent className="space-y-2">
              <button onClick={() => router.push('/purchasing/requests')} className="w-full text-left text-sm text-muted-foreground hover:text-foreground transition-colors">
                Ver todas as solicitações
              </button>
              <button onClick={() => router.push('/purchasing/approvals')} className="w-full text-left text-sm text-muted-foreground hover:text-foreground transition-colors">
                Aprovações pendentes
              </button>
            </CardContent>
          </Card>
        </div>
      </div>
    </DashboardShell>
  )
}
