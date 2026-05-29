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
import { workflowsService } from '../services'
import type { WorkflowListItem } from '../types'

const schema = z.object({
  name: z.string().min(1, 'Nome é obrigatório').max(200),
  description: z.string().optional(),
  module: z.string().optional(),
  slaExpectedMinutes: z.string().optional(),
  slaWarningMinutes: z.string().optional(),
})

type FormData = z.infer<typeof schema>

interface WorkflowDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  workflow?: WorkflowListItem
}

function toNumber(value: string | undefined): number | null {
  if (!value || value.trim() === '') return null
  const n = Number(value)
  return Number.isNaN(n) ? null : n
}

export function WorkflowDialog({ open, onOpenChange, workflow }: WorkflowDialogProps) {
  const queryClient = useQueryClient()
  const { register, handleSubmit, reset, formState: { errors } } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: workflow
      ? {
          name: workflow.name,
          description: workflow.description ?? '',
          slaExpectedMinutes: workflow.slaExpectedMinutes?.toString() ?? '',
          slaWarningMinutes: workflow.slaWarningMinutes?.toString() ?? '',
        }
      : { name: '', description: '', module: '', slaExpectedMinutes: '', slaWarningMinutes: '' },
  })

  const createMutation = useMutation({
    mutationFn: (data: FormData) => workflowsService.create({
      name: data.name,
      description: data.description || null,
      module: data.module || null,
      slaExpectedMinutes: toNumber(data.slaExpectedMinutes),
      slaWarningMinutes: toNumber(data.slaWarningMinutes),
    }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['workflows'] })
      onOpenChange(false)
      reset()
    },
  })

  const updateMutation = useMutation({
    mutationFn: (data: FormData) =>
      workflowsService.update(workflow!.id, {
        name: data.name,
        description: data.description || null,
        slaExpectedMinutes: toNumber(data.slaExpectedMinutes),
        slaWarningMinutes: toNumber(data.slaWarningMinutes),
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['workflows'] })
      onOpenChange(false)
      reset()
    },
  })

  const onSubmit = (data: FormData) => {
    if (workflow) updateMutation.mutate(data)
    else createMutation.mutate(data)
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{workflow ? 'Editar Workflow' : 'Novo Workflow'}</DialogTitle>
        </DialogHeader>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div>
            <label className="text-sm font-medium">Nome *</label>
            <Input {...register('name')} placeholder="Nome do workflow" />
            {errors.name && <p className="text-xs text-destructive mt-1">{errors.name.message}</p>}
          </div>
          <div>
            <label className="text-sm font-medium">Descrição</label>
            <Input {...register('description')} placeholder="Descrição opcional" />
          </div>
          {!workflow && (
            <div>
              <label className="text-sm font-medium">Módulo</label>
              <Input {...register('module')} placeholder="Ex: rh, admin" />
            </div>
          )}
          <div className="grid grid-cols-2 gap-4">
            <div>
              <label className="text-sm font-medium">SLA (minutos)</label>
              <Input {...register('slaExpectedMinutes')} type="number" min={0} placeholder="Previsto" />
            </div>
            <div>
              <label className="text-sm font-medium">Alerta SLA (min)</label>
              <Input {...register('slaWarningMinutes')} type="number" min={0} placeholder="Alerta" />
            </div>
          </div>
          <DialogFooter showCloseButton>
            <Button type="submit" disabled={createMutation.isPending || updateMutation.isPending}>
              {workflow ? 'Salvar' : 'Criar'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
