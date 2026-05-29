'use client'

import { useCallback, useState } from 'react'
import { useParams, useRouter } from 'next/navigation'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import {
  ArrowLeft, Trash2, Plus, Calendar,
  MessageSquare, CheckSquare, Send
} from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Badge } from '@/components/ui/badge'
import { tasksService } from '@/features/tasks/services'
import { formatDate, formatDateTime } from '@/shared/lib/utils'
import {
  STATUS_OPTIONS, STATUS_VARIANT,
  PRIORITY_OPTIONS, PRIORITY_VARIANT,
} from '@/features/tasks/types'
import type { ChecklistItem, TaskDetail } from '@/features/tasks/types'

function ChecklistSection({ task, taskId }: { task: TaskDetail; taskId: string }) {
  const queryClient = useQueryClient()
  const [newItem, setNewItem] = useState('')
  const [items, setItems] = useState<ChecklistItem[]>(task.checklists)

  const saveMutation = useMutation({
    mutationFn: (checklistItems: ChecklistItem[]) =>
      tasksService.saveChecklist(taskId, checklistItems.map((c, i) => ({
        id: c.id || null,
        title: c.title,
        isCompleted: c.isCompleted,
        order: i,
      }))),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['task', taskId] }),
  })

  const toggleItem = (itemId: string) => {
    setItems(prev => prev.map(i =>
      i.id === itemId ? { ...i, isCompleted: !i.isCompleted } : i
    ))
  }

  const addItem = () => {
    if (!newItem.trim()) return
    const temp: ChecklistItem = {
      id: `new_${Date.now()}`,
      title: newItem.trim(),
      isCompleted: false,
      order: items.length,
    }
    setItems(prev => [...prev, temp])
    setNewItem('')
  }

  const removeItem = (itemId: string) => {
    setItems(prev => prev.filter(i => i.id !== itemId))
  }

  const progress = items.length > 0
    ? Math.round((items.filter(i => i.isCompleted).length / items.length) * 100)
    : 0

  return (
    <div className="space-y-3">
      <div className="flex items-center justify-between">
        <h3 className="text-sm font-semibold flex items-center gap-2">
          <CheckSquare className="h-4 w-4" />
          Checklist ({items.filter(i => i.isCompleted).length}/{items.length})
        </h3>
        <div className="flex items-center gap-2">
          <div className="h-2 w-24 rounded-full bg-muted overflow-hidden">
            <div className="h-full bg-primary rounded-full transition-all" style={{ width: `${progress}%` }} />
          </div>
          <Button size="sm" variant="outline" onClick={() => saveMutation.mutate(items)} disabled={saveMutation.isPending}>
            Salvar
          </Button>
        </div>
      </div>
      <div className="space-y-1">
        {items.map((item) => (
          <div key={item.id} className="flex items-center gap-2 group">
            <input
              type="checkbox"
              checked={item.isCompleted}
              onChange={() => toggleItem(item.id)}
              className="accent-primary"
            />
            <span className={`text-sm flex-1 ${item.isCompleted ? 'line-through text-muted-foreground' : ''}`}>
              {item.title}
            </span>
            <button onClick={() => removeItem(item.id)} className="opacity-0 group-hover:opacity-100 text-xs text-destructive">
              <Trash2 className="h-3 w-3" />
            </button>
          </div>
        ))}
      </div>
      <div className="flex items-center gap-2">
        <Input
          value={newItem}
          onChange={(e) => setNewItem(e.target.value)}
          placeholder="Adicionar item..."
          className="text-sm h-8"
          onKeyDown={(e) => e.key === 'Enter' && addItem()}
        />
        <Button size="sm" variant="ghost" onClick={addItem}>
          <Plus className="h-3 w-3" />
        </Button>
      </div>
    </div>
  )
}

function CommentsSection({ task, taskId }: { task: TaskDetail; taskId: string }) {
  const queryClient = useQueryClient()
  const [newComment, setNewComment] = useState('')

  const addCommentMutation = useMutation({
    mutationFn: (content: string) => tasksService.addComment(taskId, content),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['task', taskId] })
      setNewComment('')
    },
  })

  return (
    <div className="space-y-3">
      <h3 className="text-sm font-semibold flex items-center gap-2">
        <MessageSquare className="h-4 w-4" />
        Comentários ({task.comments.length})
      </h3>
      <div className="space-y-2 max-h-64 overflow-y-auto">
        {task.comments.map((comment) => (
          <div key={comment.id} className="rounded-lg bg-muted/30 p-3">
            <div className="flex items-center justify-between text-xs text-muted-foreground mb-1">
              <span className="font-medium">Usuário</span>
              <span>{formatDateTime(comment.createdAt)}</span>
            </div>
            <p className="text-sm">{comment.content}</p>
          </div>
        ))}
        {task.comments.length === 0 && (
          <p className="text-xs text-muted-foreground text-center py-4">Nenhum comentário ainda.</p>
        )}
      </div>
      <div className="flex items-center gap-2">
        <Input
          value={newComment}
          onChange={(e) => setNewComment(e.target.value)}
          placeholder="Adicionar comentário..."
          className="text-sm"
          onKeyDown={(e) => e.key === 'Enter' && newComment.trim() && addCommentMutation.mutate(newComment)}
        />
        <Button
          size="sm"
          onClick={() => newComment.trim() && addCommentMutation.mutate(newComment)}
          disabled={addCommentMutation.isPending || !newComment.trim()}
        >
          <Send className="h-3 w-3" />
        </Button>
      </div>
    </div>
  )
}

export default function TaskDetailPage() {
  const { id } = useParams<{ id: string }>()
  const router = useRouter()
  const queryClient = useQueryClient()

  const { data, isLoading } = useQuery({
    queryKey: ['task', id],
    queryFn: () => tasksService.getById(id),
  })

  const changeStatusMutation = useMutation({
    mutationFn: (status: string) => tasksService.changeStatus(id, status),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['task', id] }),
  })

  const deleteMutation = useMutation({
    mutationFn: () => tasksService.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['tasks'] })
      router.push('/tasks')
    },
  })

  if (isLoading || !data?.value) {
    return (
      <DashboardShell>
        <div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div>
      </DashboardShell>
    )
  }

  const task = data.value

  return (
    <DashboardShell>
      <div className="flex items-center justify-between mb-6">
        <div className="flex items-center gap-4">
          <Button variant="ghost" size="icon-sm" onClick={() => router.push('/tasks')}>
            <ArrowLeft className="h-4 w-4" />
          </Button>
          <div>
            <div className="flex items-center gap-2">
              <h1 className="text-xl font-semibold">{task.title}</h1>
              <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${STATUS_VARIANT[task.status] ?? ''}`}>
                {STATUS_OPTIONS.find(s => s.value === task.status)?.label ?? task.status}
              </span>
              <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${PRIORITY_VARIANT[task.priority] ?? ''}`}>
                {PRIORITY_OPTIONS.find(p => p.value === task.priority)?.label ?? task.priority}
              </span>
            </div>
            {task.description && (
              <p className="text-sm text-muted-foreground mt-1">{task.description}</p>
            )}
          </div>
        </div>
        <div className="flex items-center gap-2">
          <select
            value={task.status}
            onChange={(e) => changeStatusMutation.mutate(e.target.value)}
            className="h-8 rounded-lg border border-input bg-transparent px-2.5 py-1 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
          >
            {STATUS_OPTIONS.map(o => <option key={o.value} value={o.value}>{o.label}</option>)}
          </select>
          <Button
            variant="destructive"
            size="sm"
            onClick={() => {
              if (confirm('Excluir tarefa?')) deleteMutation.mutate()
            }}
            disabled={deleteMutation.isPending}
          >
            <Trash2 className="h-4 w-4 mr-1" />
            Excluir
          </Button>
        </div>
      </div>

      <div className="grid grid-cols-3 gap-6">
        <div className="col-span-2 space-y-6">
          <div className="rounded-lg border p-4">
            <ChecklistSection task={task} taskId={id} />
          </div>
          <div className="rounded-lg border p-4">
            <CommentsSection task={task} taskId={id} />
          </div>
        </div>

        <div className="space-y-4">
          <div className="rounded-lg border p-4 space-y-3">
            <h3 className="text-sm font-semibold">Detalhes</h3>
            <div className="space-y-2 text-sm">
              <div className="flex items-center justify-between">
                <span className="text-muted-foreground">Criada em</span>
                <span>{formatDate(task.createdAt)}</span>
              </div>
              {task.dueDate && (
                <div className="flex items-center justify-between">
                  <span className="text-muted-foreground flex items-center gap-1">
                    <Calendar className="h-3 w-3" /> Vencimento
                  </span>
                  <span>{formatDate(task.dueDate)}</span>
                </div>
              )}
              {task.completedAt && (
                <div className="flex items-center justify-between">
                  <span className="text-muted-foreground">Concluída em</span>
                  <span>{formatDate(task.completedAt)}</span>
                </div>
              )}
              {task.module && (
                <div className="flex items-center justify-between">
                  <span className="text-muted-foreground">Módulo</span>
                  <Badge variant="secondary">{task.module}</Badge>
                </div>
              )}
              <div className="flex items-center justify-between">
                <span className="text-muted-foreground">Checklist</span>
                <span>{task.checklists.filter(c => c.isCompleted).length}/{task.checklists.length}</span>
              </div>
              <div className="flex items-center justify-between">
                <span className="text-muted-foreground">Comentários</span>
                <span>{task.comments.length}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </DashboardShell>
  )
}
