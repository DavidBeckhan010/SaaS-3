'use client'

import { useEffect, useMemo } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { toast } from 'sonner'
import { Loader2 } from 'lucide-react'

import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { EnterpriseDatePicker } from '@/shared/components/date-picker/enterprise-date-picker'
import { employeesService } from '@/features/rh/services'
import { apiClient } from '@/shared/services/api-client'
import { cn } from '@/shared/lib/utils'
import type { EmployeeDetail, CreateEmployeeRequest } from '@/features/rh/types'
import type { Department } from '@/shared/types/user'

interface EmployeeDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  employee?: EmployeeDetail
  onSuccess?: () => void
}

const phoneRegex = /^\(?\d{2}\)?\s?\d{4,5}-?\d{4}$/
const documentRegex = /^\d{3}\.?\d{3}\.?\d{3}-?\d{2}$|^\d{2}\.?\d{3}\.?\d{3}\/?\d{4}-?\d{2}$/

const schema = z.object({
  name: z.string().min(1, 'Nome é obrigatório'),
  email: z.string().email('Email inválido'),
  document: z.string().optional().refine(
    (v) => !v || documentRegex.test(v),
    'Documento inválido (CPF: 000.000.000-00 ou CNPJ: 00.000.000/0000-00)'
  ),
  phone: z.string().optional().refine(
    (v) => !v || phoneRegex.test(v),
    'Telefone inválido (formato: (XX) XXXXX-XXXX)'
  ),
  birthDate: z.string().optional(),
  type: z.string().min(1, 'Tipo é obrigatório'),
  departmentId: z.string().optional(),
  hireDate: z.string().optional(),
})

type FormData = z.infer<typeof schema>

export function EmployeeDialog({ open, onOpenChange, employee, onSuccess }: EmployeeDialogProps) {
  const isEditing = !!employee
  const queryClient = useQueryClient()

  const {
    register,
    handleSubmit,
    reset,
    watch,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<FormData>({
    resolver: zodResolver(schema),
  })

  useEffect(() => {
    if (employee) {
      reset({
        name: employee.name,
        email: employee.email,
        document: employee.document ?? '',
        phone: employee.phone ?? '',
        birthDate: employee.birthDate ?? '',
        type: employee.type,
        departmentId: employee.departmentId ?? '',
        hireDate: employee.hireDate ?? '',
      })
    } else {
      reset({
        name: '',
        email: '',
        document: '',
        phone: '',
        birthDate: '',
        type: 'employee',
        departmentId: '',
        hireDate: '',
      })
    }
  }, [employee, reset])

  const { data: departments, isLoading: loadingDepts } = useQuery({
    queryKey: ['departments'],
    queryFn: () => apiClient.get<Department[]>('/departments'),
  })

  const onSubmit = async (data: FormData) => {
    try {
      const payload: CreateEmployeeRequest = {
        name: data.name,
        email: data.email,
        document: data.document || undefined,
        phone: data.phone || undefined,
        birthDate: data.birthDate || undefined,
        type: data.type,
        departmentId: data.departmentId || undefined,
        hireDate: data.hireDate || undefined,
      }

      if (isEditing && employee) {
        await employeesService.update(employee.id, { ...payload, status: employee.status })
        toast.success('Colaborador atualizado com sucesso')
      } else {
        await employeesService.create(payload)
        toast.success('Colaborador criado com sucesso')
      }

      queryClient.invalidateQueries({ queryKey: ['employees'] })
      onSuccess?.()
      onOpenChange(false)
    } catch {
      toast.error(isEditing ? 'Erro ao atualizar colaborador' : 'Erro ao criar colaborador')
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>
            {isEditing ? 'Editar Colaborador' : 'Novo Colaborador'}
          </DialogTitle>
        </DialogHeader>

        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div className="space-y-2">
            <label htmlFor="name" className="text-sm font-medium">Nome</label>
            <Input id="name" {...register('name')} />
            {errors.name && <p className="text-xs text-destructive">{errors.name.message}</p>}
          </div>

          <div className="space-y-2">
            <label htmlFor="email" className="text-sm font-medium">E-mail</label>
            <Input id="email" type="email" {...register('email')} />
            {errors.email && <p className="text-xs text-destructive">{errors.email.message}</p>}
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div className="space-y-2">
              <label htmlFor="document" className="text-sm font-medium">Documento</label>
              <Input id="document" {...register('document')} />
            </div>

            <div className="space-y-2">
              <label htmlFor="phone" className="text-sm font-medium">Telefone</label>
              <Input id="phone" {...register('phone')} />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div className="space-y-2">
              <EnterpriseDatePicker
                label="Data de Nascimento"
                value={watch('birthDate')}
                onChange={(v) => setValue('birthDate', v ?? '')}
                error={errors.birthDate?.message}
              />
            </div>

            <div className="space-y-2">
              <EnterpriseDatePicker
                label="Data de Contratação"
                value={watch('hireDate')}
                onChange={(v) => setValue('hireDate', v ?? '')}
                error={errors.hireDate?.message}
              />
            </div>
          </div>

          <div className="space-y-2">
            <label htmlFor="type" className="text-sm font-medium">Tipo</label>
              <select
                id="type"
                {...register('type')}
                className={cn(
                  'h-8 w-full min-w-0 rounded-lg border border-input bg-background px-2.5 py-1 text-base text-foreground transition-colors outline-none',
                  'focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50',
                  'disabled:cursor-not-allowed disabled:opacity-50',
                  'md:text-sm'
                )}
              >
              <option value="employee">Funcionário</option>
              <option value="intern">Estagiário</option>
              <option value="contractor">Consultor</option>
              <option value="fellow">Bolsista</option>
            </select>
            {errors.type && <p className="text-xs text-destructive">{errors.type.message}</p>}
          </div>

          <div className="space-y-2">
            <label htmlFor="departmentId" className="text-sm font-medium">Departamento</label>
            <select
                id="departmentId"
                {...register('departmentId')}
                className={cn(
                  'h-8 w-full min-w-0 rounded-lg border border-input bg-background px-2.5 py-1 text-base text-foreground transition-colors outline-none',
                  'focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50',
                  'disabled:cursor-not-allowed disabled:opacity-50',
                  'md:text-sm'
                )}
              >
              <option value="">Selecione um departamento</option>
              {departments?.map((dept) => (
                <option key={dept.id} value={dept.id}>{dept.name}</option>
              ))}
            </select>
            {loadingDepts && <p className="text-xs text-muted-foreground">Carregando...</p>}
          </div>

          <div className="flex justify-end gap-2 pt-2">
            <Button type="button" variant="outline" onClick={() => onOpenChange(false)}>
              Cancelar
            </Button>
            <Button type="submit" disabled={isSubmitting}>
              {isSubmitting && <Loader2 className="mr-2 h-4 w-4 animate-spin" />}
              {isEditing ? 'Salvar' : 'Criar'}
            </Button>
          </div>
        </form>
      </DialogContent>
    </Dialog>
  )
}
