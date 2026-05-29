'use client'

import { useParams, useRouter } from 'next/navigation'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, Play, Trash2, History, BarChart3, Clock } from 'lucide-react'
import {
  BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, CartesianGrid,
} from 'recharts'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { workflowsService } from '@/features/workflows/services'
import { WorkflowEditor } from '@/features/workflows/components/workflow-editor'
import { formatDate } from '@/shared/lib/utils'
import {
  WORKFLOW_STATUS_OPTIONS, WORKFLOW_STATUS_VARIANT, EXECUTION_STATUS_VARIANT,
  SLA_STATUS_VARIANT, formatDuration, formatPercent,
} from '@/features/workflows/types'
import { useState } from 'react'

export default function WorkflowDetailPage() {
  const { id } = useParams<{ id: string }>()
  const router = useRouter()
  const queryClient = useQueryClient()
  const [tab, setTab] = useState<'editor' | 'history' | 'analytics'>('editor')

  const { data, isLoading } = useQuery({
    queryKey: ['workflow', id],
    queryFn: () => workflowsService.getById(id),
  })

  const { data: executionsData } = useQuery({
    queryKey: ['workflow-executions', id],
    queryFn: () => workflowsService.getExecutions(id),
    enabled: tab === 'history',
  })

  const { data: analyticsData } = useQuery({
    queryKey: ['workflow-analytics', id],
    queryFn: () => workflowsService.getAnalyticsById(id),
    enabled: tab === 'analytics',
  })

  const triggerMutation = useMutation({
    mutationFn: () => workflowsService.trigger(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['workflow-executions', id] }),
  })

  const deleteMutation = useMutation({
    mutationFn: () => workflowsService.delete(id),
    onSuccess: () => { queryClient.invalidateQueries({ queryKey: ['workflows'] }); router.push('/workflows') },
  })

  const executions = executionsData?.value ?? []
  const analytics = analyticsData?.value

  if (isLoading || !data?.value) {
    return <DashboardShell><div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div></DashboardShell>
  }

  const workflow = data.value

  return (
    <DashboardShell>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon-sm" onClick={() => router.push('/workflows')}>
            <ArrowLeft className="h-4 w-4" />
          </Button>
          <div>
            <div className="flex items-center gap-2">
              <h1 className="text-xl font-semibold">{workflow.name}</h1>
              <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${WORKFLOW_STATUS_VARIANT[workflow.status] ?? ''}`}>
                {WORKFLOW_STATUS_OPTIONS.find(s => s.value === workflow.status)?.label ?? workflow.status}
              </span>
              <Badge variant="secondary">v{workflow.version}</Badge>
              {workflow.slaExpectedMinutes && (
                <Badge variant="outline" className="gap-1">
                  <Clock className="h-3 w-3" />
                  SLA {workflow.slaExpectedMinutes}min
                </Badge>
              )}
            </div>
            {workflow.description && <p className="text-sm text-muted-foreground mt-1">{workflow.description}</p>}
          </div>
        </div>
        <div className="flex items-center gap-2">
          {workflow.status === 'Active' && (
            <Button size="sm" onClick={() => triggerMutation.mutate()} disabled={triggerMutation.isPending}>
              <Play className="h-4 w-4 mr-1" />
              Executar
            </Button>
          )}
          <Button variant="destructive" size="sm" onClick={() => { if (confirm('Excluir workflow?')) deleteMutation.mutate() }} disabled={deleteMutation.isPending}>
            <Trash2 className="h-4 w-4 mr-1" />
            Excluir
          </Button>
        </div>
      </div>

      <div className="flex items-center gap-4 border-b mb-6">
        <button onClick={() => setTab('editor')} className={`pb-2 text-sm font-medium border-b-2 transition-colors ${tab === 'editor' ? 'border-primary text-primary' : 'border-transparent text-muted-foreground'}`}>
          Editor Visual
        </button>
        <button onClick={() => setTab('analytics')} className={`pb-2 text-sm font-medium border-b-2 transition-colors ${tab === 'analytics' ? 'border-primary text-primary' : 'border-transparent text-muted-foreground'}`}>
          <BarChart3 className="h-4 w-4 inline mr-1" />
          Relatórios
        </button>
        <button onClick={() => setTab('history')} className={`pb-2 text-sm font-medium border-b-2 transition-colors ${tab === 'history' ? 'border-primary text-primary' : 'border-transparent text-muted-foreground'}`}>
          <History className="h-4 w-4 inline mr-1" />
          Histórico ({workflow.nodes.length > 0 ? executions.length : 0})
        </button>
      </div>

      {tab === 'editor' && <WorkflowEditor workflow={workflow} />}

      {tab === 'analytics' && analytics && (
        <div className="space-y-6">
          <div className="grid grid-cols-4 gap-4">
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Total de Execuções</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{analytics.totalExecutions}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Média de Duração</CardTitle></CardHeader>
              <CardContent><p className="text-2xl font-bold">{formatDuration(analytics.avgDurationSeconds)}</p></CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Conformidade SLA</CardTitle></CardHeader>
              <CardContent>
                <p className="text-2xl font-bold">{formatPercent(analytics.avgSlaCompliancePercent)}</p>
                {analytics.slaBreachedCount > 0 && (
                  <p className="text-xs text-destructive mt-1">{analytics.slaBreachedCount} violações</p>
                )}
              </CardContent>
            </Card>
            <Card>
              <CardHeader className="pb-2"><CardTitle className="text-xs text-muted-foreground uppercase">Status</CardTitle></CardHeader>
              <CardContent>
                <div className="flex gap-2 text-xs">
                  <span className="text-emerald-600">{analytics.completedExecutions} concluídas</span>
                  <span className="text-red-600">{analytics.failedExecutions} falhas</span>
                </div>
              </CardContent>
            </Card>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <Card>
              <CardHeader><CardTitle className="text-sm">Duração</CardTitle></CardHeader>
              <CardContent>
                <div className="space-y-2 text-sm">
                  <div className="flex justify-between"><span>Média</span><span className="font-medium">{formatDuration(analytics.avgDurationSeconds)}</span></div>
                  <div className="flex justify-between"><span>Melhor</span><span className="font-medium">{formatDuration(analytics.bestDurationSeconds)}</span></div>
                  <div className="flex justify-between"><span>Pior</span><span className="font-medium">{formatDuration(analytics.worstDurationSeconds)}</span></div>
                  <div className="flex justify-between"><span>Média por nó</span><span className="font-medium">{formatDuration(analytics.avgNodeExecutionSeconds)}</span></div>
                </div>
              </CardContent>
            </Card>
            <Card>
              <CardHeader><CardTitle className="text-sm">Configuração SLA</CardTitle></CardHeader>
              <CardContent>
                <div className="space-y-2 text-sm">
                  <div className="flex justify-between">
                    <span>Tempo esperado</span>
                    <span className="font-medium">{analytics.slaExpectedMinutes ? `${analytics.slaExpectedMinutes} min` : '-'}</span>
                  </div>
                  <div className="flex justify-between">
                    <span>Alerta em</span>
                    <span className="font-medium">{analytics.slaWarningMinutes ? `${analytics.slaWarningMinutes} min` : '-'}</span>
                  </div>
                </div>
              </CardContent>
            </Card>
          </div>

          {analytics.executionTrend.length > 0 && (
            <Card>
              <CardHeader><CardTitle className="text-sm">Execuções nos últimos 30 dias</CardTitle></CardHeader>
              <CardContent>
                <div className="h-48">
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

          {analytics.totalExecutions === 0 && (
            <div className="flex items-center justify-center py-12 text-sm text-muted-foreground border-2 border-dashed rounded-lg">
              Nenhuma execução para análise
            </div>
          )}
        </div>
      )}

      {tab === 'history' && (
        <div className="space-y-2">
          {executions.length === 0 && (
            <div className="flex items-center justify-center py-12 text-sm text-muted-foreground border-2 border-dashed rounded-lg">
              Nenhuma execução ainda
            </div>
          )}
          {executions.map((ex) => (
            <div key={ex.id} className="rounded-lg border p-4">
              <div className="flex items-center justify-between">
                <div className="flex items-center gap-2">
                  <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${EXECUTION_STATUS_VARIANT[ex.status] ?? ''}`}>
                    {ex.status}
                  </span>
                  <span className="text-sm text-muted-foreground">{formatDate(ex.createdAt)}</span>
                  <Badge variant="secondary" className="text-xs">{ex.triggeredByType}</Badge>
                  {ex.slaStatus && (
                    <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${SLA_STATUS_VARIANT[ex.slaStatus] ?? ''}`}>
                      {ex.slaStatus}
                    </span>
                  )}
                </div>
                <div className="flex items-center gap-2 text-xs text-muted-foreground">
                  {ex.durationSeconds != null && <span>{formatDuration(ex.durationSeconds)}</span>}
                  <span>{ex.logCount} log(s)</span>
                </div>
              </div>
              {(ex.completedAt || ex.startedAt) && (
                <p className="text-xs text-muted-foreground mt-1">
                  {ex.startedAt && `Início: ${formatDate(ex.startedAt)}`}
                  {ex.completedAt && ` • Fim: ${formatDate(ex.completedAt)}`}
                </p>
              )}
            </div>
          ))}
        </div>
      )}
    </DashboardShell>
  )
}
