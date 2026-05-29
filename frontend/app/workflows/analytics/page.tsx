'use client'

import { useQuery } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { ArrowLeft, GitBranch, Activity, CheckCircle, Clock, Gauge, AlertTriangle } from 'lucide-react'
import {
  BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, CartesianGrid, PieChart, Pie, Cell, Legend,
} from 'recharts'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { workflowsService } from '@/features/workflows/services'
import { formatDuration, formatPercent } from '@/features/workflows/types'

const PIE_COLORS = ['#22c55e', '#ef4444', '#6b7280', '#3b82f6']

export default function WorkflowsAnalyticsPage() {
  const router = useRouter()

  const { data, isLoading } = useQuery({
    queryKey: ['workflows-analytics'],
    queryFn: () => workflowsService.getAnalytics(),
  })

  const analytics = data?.value

  if (isLoading || !analytics) {
    return <DashboardShell><div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div></DashboardShell>
  }

  const pieData = [
    { name: 'Concluídas', value: analytics.completedExecutions },
    { name: 'Falhas', value: analytics.failedExecutions },
    { name: 'Outras', value: analytics.totalExecutions - analytics.completedExecutions - analytics.failedExecutions },
  ]

  return (
    <DashboardShell>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon-sm" onClick={() => router.push('/workflows')}>
            <ArrowLeft className="h-4 w-4" />
          </Button>
          <div>
            <h1 className="text-xl font-semibold">Relatórios de Workflows</h1>
            <p className="text-sm text-muted-foreground">Métricas e indicadores de desempenho</p>
          </div>
        </div>
      </div>

      {/* Summary Cards */}
      <div className="grid grid-cols-5 gap-4 mb-6">
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase flex items-center gap-1"><GitBranch className="h-3 w-3" />Workflows</CardTitle></CardHeader>
          <CardContent><p className="text-2xl font-bold">{analytics.totalWorkflows}</p><p className="text-xs text-muted-foreground">{analytics.activeWorkflows} ativos</p></CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase flex items-center gap-1"><Activity className="h-3 w-3" />Execuções</CardTitle></CardHeader>
          <CardContent><p className="text-2xl font-bold">{analytics.totalExecutions}</p></CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase flex items-center gap-1"><Clock className="h-3 w-3" />Média Duração</CardTitle></CardHeader>
          <CardContent><p className="text-2xl font-bold">{formatDuration(analytics.avgDurationSeconds)}</p></CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase flex items-center gap-1"><Gauge className="h-3 w-3" />SLA</CardTitle></CardHeader>
          <CardContent>
            <p className="text-2xl font-bold">{formatPercent(analytics.avgSlaCompliancePercent)}</p>
            {analytics.slaBreachedCount > 0 && (
              <p className="text-xs text-destructive flex items-center gap-1 mt-1">
                <AlertTriangle className="h-3 w-3" />{analytics.slaBreachedCount} violações
              </p>
            )}
          </CardContent>
        </Card>
        <Card>
          <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase flex items-center gap-1"><CheckCircle className="h-3 w-3" />Sucesso</CardTitle></CardHeader>
          <CardContent>
            <p className="text-2xl font-bold">{analytics.totalExecutions > 0 ? formatPercent((analytics.completedExecutions / analytics.totalExecutions) * 100) : '-'}</p>
            <p className="text-xs text-muted-foreground">{analytics.completedExecutions} / {analytics.totalExecutions}</p>
          </CardContent>
        </Card>
      </div>

      <div className="grid grid-cols-2 gap-6">
        {/* Execution Trend Chart */}
        {analytics.executionTrend.length > 0 && (
          <Card>
            <CardHeader><CardTitle className="text-sm">Execuções nos últimos 7 dias</CardTitle></CardHeader>
            <CardContent>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={analytics.executionTrend}>
                    <CartesianGrid strokeDasharray="3 3" />
                    <XAxis dataKey="period" tick={{ fontSize: 11 }} />
                    <YAxis allowDecimals={false} />
                    <Tooltip />
                    <Bar dataKey="count" fill="#3b82f6" radius={[4, 4, 0, 0]} />
                  </BarChart>
                </ResponsiveContainer>
              </div>
            </CardContent>
          </Card>
        )}

        {/* Status Distribution Pie */}
        {analytics.totalExecutions > 0 && (
          <Card>
            <CardHeader><CardTitle className="text-sm">Distribuição de Status</CardTitle></CardHeader>
            <CardContent>
              <div className="h-64">
                <ResponsiveContainer width="100%" height="100%">
                  <PieChart>
                    <Pie data={pieData} cx="50%" cy="50%" innerRadius={50} outerRadius={80} dataKey="value" label>
                      {pieData.map((_, idx) => <Cell key={idx} fill={PIE_COLORS[idx]} />)}
                    </Pie>
                    <Tooltip />
                    <Legend />
                  </PieChart>
                </ResponsiveContainer>
              </div>
            </CardContent>
          </Card>
        )}
      </div>

      {/* Top Workflows */}
      {analytics.topWorkflows.length > 0 && (
        <Card className="mt-6">
          <CardHeader><CardTitle className="text-sm">Top Workflows por Execuções</CardTitle></CardHeader>
          <CardContent>
            <div className="space-y-3">
              {analytics.topWorkflows.map((wf) => (
                <div key={wf.id} className="flex items-center justify-between border-b pb-2 last:border-0">
                  <div>
                    <p className="text-sm font-medium cursor-pointer hover:text-primary"
                      onClick={() => router.push(`/workflows/${wf.id}`)}>
                      {wf.name}
                    </p>
                    <p className="text-xs text-muted-foreground">{wf.completedCount} concluídas • {formatDuration(wf.avgDurationSeconds)} média</p>
                  </div>
                  <Badge variant="secondary">{wf.executionCount} execuções</Badge>
                </div>
              ))}
            </div>
          </CardContent>
        </Card>
      )}

      {analytics.totalExecutions === 0 && analytics.totalWorkflows === 0 && (
        <div className="flex items-center justify-center py-16 text-sm text-muted-foreground border-2 border-dashed rounded-lg mt-6">
          Nenhum dado disponível para análise
        </div>
      )}
    </DashboardShell>
  )
}
