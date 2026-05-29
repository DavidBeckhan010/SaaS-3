'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { Plus, GitBranch, Play, Pause, BarChart3 } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable } from '@/shared/components/data-table'
import type { Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { workflowsService } from '@/features/workflows/services'
import { WorkflowDialog } from '@/features/workflows/components/workflow-dialog'
import { formatDate } from '@/shared/lib/utils'
import type { WorkflowListItem } from '@/features/workflows/types'
import { WORKFLOW_STATUS_OPTIONS, WORKFLOW_STATUS_VARIANT } from '@/features/workflows/types'

export default function WorkflowsPage() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const [dialogOpen, setDialogOpen] = useState(false)
  const [selectedWorkflow, setSelectedWorkflow] = useState<WorkflowListItem | undefined>()

  const { data, isLoading } = useQuery({
    queryKey: ['workflows'],
    queryFn: () => workflowsService.getAll(),
  })

  const workflows = data?.value ?? []

  const activateMutation = useMutation({
    mutationFn: (id: string) => workflowsService.changeStatus(id, 'Active'),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['workflows'] }),
  })

  const columns: Column<WorkflowListItem>[] = [
    {
      key: 'name',
      header: 'Nome',
      render: (item) => (
        <div className="flex items-center gap-2">
          <GitBranch className="h-4 w-4 text-muted-foreground" />
          <span className="font-medium">{item.name}</span>
        </div>
      ),
    },
    { key: 'description', header: 'Descrição', render: (item) => item.description ?? '-' },
    {
      key: 'module',
      header: 'Módulo',
      render: (item) => item.module ? <Badge variant="secondary">{item.module}</Badge> : '-',
    },
    {
      key: 'status',
      header: 'Status',
      render: (item) => (
        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${WORKFLOW_STATUS_VARIANT[item.status] ?? ''}`}>
          {WORKFLOW_STATUS_OPTIONS.find(s => s.value === item.status)?.label ?? item.status}
        </span>
      ),
    },
    {
      key: 'slaExpectedMinutes',
      header: 'SLA',
      render: (item) => item.slaExpectedMinutes ? `${item.slaExpectedMinutes}min` : '-',
    },
    { key: 'nodeCount', header: 'Nós' },
    { key: 'executionCount', header: 'Execuções' },
    { key: 'createdAt', header: 'Criado em', render: (item) => formatDate(item.createdAt) },
    {
      key: 'actions',
      header: '',
      render: (item) => (
        <div className="flex items-center justify-end gap-1" onClick={(e) => e.stopPropagation()}>
          {item.status === 'Draft' && (
            <Button variant="ghost" size="icon-sm" onClick={() => activateMutation.mutate(item.id)} title="Ativar">
              <Play className="h-4 w-4 text-emerald-600" />
            </Button>
          )}
          {item.status === 'Active' && (
            <Button variant="ghost" size="icon-sm" onClick={() => workflowsService.changeStatus(item.id, 'Paused')} title="Pausar">
              <Pause className="h-4 w-4 text-amber-600" />
            </Button>
          )}
        </div>
      ),
      className: 'w-16',
    },
  ]

  return (
    <DashboardShell>
      <PageHeader
        title="Workflows"
        description="Automação de processos"
        actions={
          <div className="flex gap-2">
            <Button variant="outline" onClick={() => router.push('/workflows/analytics')}>
              <BarChart3 className="h-4 w-4" />
              Relatórios
            </Button>
            <Button onClick={() => { setSelectedWorkflow(undefined); setDialogOpen(true) }}>
              <Plus className="h-4 w-4" />
              Novo Workflow
            </Button>
          </div>
        }
      />
      <div className="mt-4">
        <DataTable
          columns={columns}
          data={workflows}
          loading={isLoading}
          onRowClick={(item) => router.push(`/workflows/${item.id}`)}
          emptyMessage="Nenhum workflow encontrado."
        />
      </div>
      <WorkflowDialog open={dialogOpen} onOpenChange={setDialogOpen} workflow={selectedWorkflow} />
    </DashboardShell>
  )
}
