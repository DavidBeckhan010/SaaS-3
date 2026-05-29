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
import { usersService } from '@/features/admin/services/users'
import { departmentsService } from '@/features/admin/services/departments'
import { rolesService } from '@/features/admin/services/roles'
import type { UserDetail } from '@/features/admin/types'
import { cn } from '@/shared/lib/utils'

interface UserDialogProps {
  open: boolean
  onOpenChange: (open: boolean) => void
  user?: UserDetail
  onSuccess?: () => void
}

export function UserDialog({ open, onOpenChange, user, onSuccess }: UserDialogProps) {
  const isEditing = !!user
  const queryClient = useQueryClient()

  const schema = useMemo(() => {
    const base = {
      name: z.string().min(1, 'Nome é obrigatório'),
      email: z.string().email('Email inválido'),
      phone: z.string().optional(),
      departmentId: z.string().optional(),
      roleId: z.string().optional(),
    }
    if (isEditing) {
      return z.object({ ...base, password: z.string().optional() })
    }
    return z.object({ ...base, password: z.string().min(6, 'Senha deve ter no mínimo 6 caracteres') })
  }, [isEditing])

  type FormData = z.infer<typeof schema>

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<FormData>({
    resolver: zodResolver(schema),
  })

  useEffect(() => {
    if (user) {
      reset({
        name: user.name,
        email: user.email,
        phone: user.phone ?? '',
        departmentId: user.departmentId ?? '',
        roleId: user.roleId ?? '',
        password: '',
      })
    } else {
      reset({
        name: '',
        email: '',
        password: '',
        phone: '',
        departmentId: '',
        roleId: '',
      })
    }
  }, [user, reset])

  const { data: departments, isLoading: loadingDepts } = useQuery({
    queryKey: ['departments'],
    queryFn: () => departmentsService.getAll(),
  })

  const { data: roles, isLoading: loadingRoles } = useQuery({
    queryKey: ['roles'],
    queryFn: () => rolesService.getAll(),
  })

  const onSubmit = async (data: FormData) => {
    try {
      if (isEditing && user) {
        await usersService.update(user.id, {
          id: user.id,
          name: data.name,
          phone: data.phone || undefined,
          departmentId: data.departmentId || undefined,
          roleId: data.roleId || undefined,
          isActive: user.isActive,
        })
        toast.success('Usuário atualizado com sucesso')
      } else {
        await usersService.create({
          name: data.name,
          email: data.email,
          password: data.password!,
          phone: data.phone || undefined,
          departmentId: data.departmentId || undefined,
          roleId: data.roleId || undefined,
        })
        toast.success('Usuário criado com sucesso')
      }
      queryClient.invalidateQueries({ queryKey: ['users'] })
      onSuccess?.()
      onOpenChange(false)
    } catch {
      toast.error(isEditing ? 'Erro ao atualizar usuário' : 'Erro ao criar usuário')
    }
  }

  return (
    <Dialog open={open} onOpenChange={onOpenChange}>
      <DialogContent className="sm:max-w-md">
        <DialogHeader>
          <DialogTitle>
            {isEditing ? 'Editar Usuário' : 'Novo Usuário'}
          </DialogTitle>
        </DialogHeader>

        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div className="space-y-2">
            <label htmlFor="name" className="text-sm font-medium">
              Nome
            </label>
            <Input id="name" {...register('name')} />
            {errors.name && (
              <p className="text-xs text-destructive">{errors.name.message}</p>
            )}
          </div>

          <div className="space-y-2">
            <label htmlFor="email" className="text-sm font-medium">
              E-mail
            </label>
            <Input id="email" type="email" {...register('email')} />
            {errors.email && (
              <p className="text-xs text-destructive">{errors.email.message}</p>
            )}
          </div>

          <div className="space-y-2">
            <label htmlFor="password" className="text-sm font-medium">
              Senha
            </label>
            <Input id="password" type="password" {...register('password')} />
            {isEditing && (
              <p className="text-xs text-muted-foreground">
                Deixe em branco para manter a senha atual.
              </p>
            )}
            {errors.password && (
              <p className="text-xs text-destructive">{errors.password.message}</p>
            )}
          </div>

          <div className="space-y-2">
            <label htmlFor="phone" className="text-sm font-medium">
              Telefone
            </label>
            <Input id="phone" {...register('phone')} />
          </div>

          <div className="space-y-2">
            <label htmlFor="departmentId" className="text-sm font-medium">
              Departamento
            </label>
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
                <option key={dept.id} value={dept.id}>
                  {dept.name}
                </option>
              ))}
            </select>
            {loadingDepts && (
              <p className="text-xs text-muted-foreground">Carregando...</p>
            )}
          </div>

          <div className="space-y-2">
            <label htmlFor="roleId" className="text-sm font-medium">
              Perfil
            </label>
            <select
              id="roleId"
              {...register('roleId')}
              className={cn(
                'h-8 w-full min-w-0 rounded-lg border border-input bg-background px-2.5 py-1 text-base text-foreground transition-colors outline-none',
                'focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50',
                'disabled:cursor-not-allowed disabled:opacity-50',
                'md:text-sm'
              )}
            >
              <option value="">Selecione um perfil</option>
              {roles?.map((role) => (
                <option key={role.id} value={role.id}>
                  {role.name}
                </option>
              ))}
            </select>
            {loadingRoles && (
              <p className="text-xs text-muted-foreground">Carregando...</p>
            )}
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
