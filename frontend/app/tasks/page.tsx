'use client'

import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { Plus, Search, CheckSquare, MessageSquare, Calendar } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable } from '@/shared/components/data-table'
import type { Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Badge } from '@/components/ui/badge'
import { tasksService } from '@/features/tasks/services'
import { TaskDialog } from '@/features/tasks/components/task-dialog'
import { formatDate } from '@/shared/lib/utils'
import type { TaskListItem } from '@/features/tasks/types'
import { STATUS_VARIANT, PRIORITY_VARIANT, STATUS_OPTIONS, PRIORITY_OPTIONS } from '@/features/tasks/types'

export default function TasksPage() {
  const router = useRouter()
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  const [priorityFilter, setPriorityFilter] = useState('')
  const [dialogOpen, setDialogOpen] = useState(false)
  const [selectedTask, setSelectedTask] = useState<TaskListItem | undefined>()

  const { data, isLoading } = useQuery({
    queryKey: ['tasks', { search, status: statusFilter, priority: priorityFilter }],
    queryFn: () => tasksService.getAll({
      search: search || undefined,
      status: statusFilter || undefined,
      priority: priorityFilter || undefined,
    }),
  })

  const tasks = data?.value ?? []

  const columns: Column<TaskListItem>[] = [
    {
      key: 'title',
      header: 'Tarefa',
      render: (item) => (
        <div>
          <span className="font-medium">{item.title}</span>
          {item.dueDate && (
            <div className="flex items-center gap-1 text-xs text-muted-foreground mt-0.5">
              <Calendar className="h-3 w-3" />
              {formatDate(item.dueDate)}
            </div>
          )}
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Status',
      render: (item) => (
        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${STATUS_VARIANT[item.status] ?? ''}`}>
          {STATUS_OPTIONS.find(s => s.value === item.status)?.label ?? item.status}
        </span>
      ),
    },
    {
      key: 'priority',
      header: 'Prioridade',
      render: (item) => (
        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${PRIORITY_VARIANT[item.priority] ?? ''}`}>
          {PRIORITY_OPTIONS.find(p => p.value === item.priority)?.label ?? item.priority}
        </span>
      ),
    },
    {
      key: 'checklistCount',
      header: 'Checklist',
      render: (item) => (
        <span className="text-xs text-muted-foreground">
          {item.completedChecklistCount}/{item.checklistCount}
        </span>
      ),
    },
    {
      key: 'commentCount',
      header: '',
      render: (item) => item.commentCount > 0 ? (
        <span className="flex items-center gap-1 text-xs text-muted-foreground">
          <MessageSquare className="h-3 w-3" />
          {item.commentCount}
        </span>
      ) : null,
    },
    {
      key: 'createdAt',
      header: 'Criada em',
      render: (item) => formatDate(item.createdAt),
    },
  ]

  return (
    <DashboardShell>
      <PageHeader
        title="Tarefas"
        description="Gerencie tarefas e atividades"
        actions={
          <Button onClick={() => { setSelectedTask(undefined); setDialogOpen(true) }}>
            <Plus className="h-4 w-4" />
            Nova Tarefa
          </Button>
        }
      />

      <div className="mt-4 flex items-center gap-3">
        <div className="relative flex-1">
          <Search className="absolute left-2.5 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            placeholder="Buscar tarefa..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="pl-8"
          />
        </div>
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="h-8 w-40 rounded-lg border border-input bg-transparent px-2.5 py-1 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
        >
          <option value="">Todos Status</option>
          {STATUS_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
        </select>
        <select
          value={priorityFilter}
          onChange={(e) => setPriorityFilter(e.target.value)}
          className="h-8 w-40 rounded-lg border border-input bg-transparent px-2.5 py-1 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
        >
          <option value="">Todas Prioridades</option>
          {PRIORITY_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
        </select>
      </div>

      <div className="mt-4">
        <DataTable
          columns={columns}
          data={tasks}
          loading={isLoading}
          onRowClick={(item) => router.push(`/tasks/${item.id}`)}
          emptyMessage="Nenhuma tarefa encontrada."
        />
      </div>

      <TaskDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        task={selectedTask}
      />
    </DashboardShell>
  )
}
