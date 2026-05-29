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
  DialogClose,
} from '@/components/ui/dialog'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { formsService } from '../services'
import type { FormListItem } from '../types'

const schema = z.object({
  name: z.string().min(1, 'Nome é obrigatório').max(200),
  description: z.string().max(1000).optional(),
  module: z.string().optional(),
})

type FormData = z.infer<typeof schema>

interface FormDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  form?: FormListItem
}

export function FormDialog({ open, onOpenChange, form }: FormDialogProps) {
  const queryClient = useQueryClient()
  const { register, handleSubmit, reset, formState: { errors } } = useForm<FormData>({
    resolver: zodResolver(schema),
    defaultValues: form
      ? { name: form.name, description: form.description ?? '' }
      : { name: '', description: '', module: '' },
  })

  const createMutation = useMutation({
    mutationFn: (data: FormData) => formsService.create({
      name: data.name,
      description: data.description || null,
      module: data.module || null,
    }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['forms'] })
      onOpenChange(false)
      reset()
    },
  })

  const updateMutation = useMutation({
    mutationFn: (data: FormData) =>
      formsService.update(form!.id, { name: data.name, description: data.description || null }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['forms'] })
      onOpenChange(false)
      reset()
    },
  })

  const onSubmit = (data: FormData) => {
    if (form) {
      updateMutation.mutate(data)
    } else {
      createMutation.mutate(data)
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{form ? 'Editar Formulário' : 'Novo Formulário'}</DialogTitle>
        </DialogHeader>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div>
            <label className="text-sm font-medium">Nome</label>
            <Input {...register('name')} placeholder="Nome do formulário" />
            {errors.name && (<p className="text-xs text-destructive mt-1">{errors.name.message}</p>)}
          </div>
          <div>
            <label className="text-sm font-medium">Descrição</label>
            <Input {...register('description')} placeholder="Descrição opcional" />
          </div>
          {!form && (
            <div>
              <label className="text-sm font-medium">Módulo</label>
              <Input {...register('module')} placeholder="Ex: rh, admin" />
            </div>
          )}
          <DialogFooter showCloseButton>
            <Button type="submit" disabled={createMutation.isPending || updateMutation.isPending}>
              {form ? 'Salvar' : 'Criar'}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  )
}
