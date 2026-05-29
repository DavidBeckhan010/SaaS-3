'use client'

import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogFooter,
} from '@/components/ui/dialog'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { EnterpriseDatePicker } from '@/shared/components/date-picker/enterprise-date-picker'
import { tasksService } from '../services'
import { PRIORITY_OPTIONS } from '../types'
import type { TaskListItem } from '../types'

const schema = z.object({
  title: z.string().min(1, 'Título é obrigatório').max(300),
  description: z.string().optional(),
  priority: z.string().min(1),
  dueDate: z.string().optional(),
})

type FormData = z.infer<typeof schema>

interface TaskDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  task?: TaskListItem
}

export function TaskDialog({ open, onOpenChange, task }: TaskDialogProps) {
  const queryClient = useQueryClient()
  const { register, handleSubmit, reset, watch, setValue, formState: { errors } } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: task
      ? { title: task.title, priority: task.priority, dueDate: task.dueDate?.split('T')[0] ?? '' }
      : { title: '', description: '', priority: 'Medium', dueDate: '' },
  })

  const createMutation = useMutation({
    mutationFn: (data: FormData) => tasksService.create({
      title: data.title,
      description: data.description || null,
      priority: data.priority,
      dueDate: data.dueDate ? new Date(data.dueDate).toISOString() : null,
    }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['tasks'] })
      onOpenChange(false)
      reset()
    },
  })

  const updateMutation = useMutation({
    mutationFn: (data: FormData) => tasksService.update(task!.id, {
      title: data.title,
      description: data.description || null,
      priority: data.priority,
      dueDate: data.dueDate ? new Date(data.dueDate).toISOString() : null,
    }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['tasks'] })
      onOpenChange(false)
      reset()
    },
  })

  const onSubmit = (data: FormData) => {
    if (task) updateMutation.mutate(data)
    else createMutation.mutate(data)
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{task ? 'Editar Tarefa' : 'Nova Tarefa'}</DialogTitle>
        </DialogHeader>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div>
            <label className="text-sm font-medium">Título *</label>
            <Input {...register('title')} placeholder="Título da tarefa" />
            {errors.title && <p className="text-xs text-destructive mt-1">{errors.title.message}</p>}
          </div>
          <div>
            <label className="text-sm font-medium">Descrição</label>
            <textarea
              {...register('description')}
              className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
              rows={3}
              placeholder="Descrição opcional"
            />
          </div>
          <div>
            <label className="text-sm font-medium">Prioridade</label>
            <select
              {...register('priority')}
              className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
            >
              {PRIORITY_OPTIONS.map(o => (
                <option key={o.value} value={o.value}>{o.label}</option>
              ))}
            </select>
          </div>
          <div>
            <EnterpriseDatePicker
              label="Data de Vencimento"
              value={watch('dueDate')}
              onChange={(v) => setValue('dueDate', v ?? '')}
            />
          </div>
          <DialogFooter showCloseButton>
            <Button type="submit" disabled={createMutation.isPending || updateMutation.isPending}>
              {task ? 'Salvar' : 'Criar'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
