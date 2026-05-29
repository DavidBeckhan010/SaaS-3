'use client'

import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { Send } from 'lucide-react'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'
import { apiClient } from '@/shared/services/api-client'

const preRegistrationSchema = z.object({
  name: z.string().min(1, 'Nome é obrigatório'),
  email: z.string().email('Email inválido'),
  document: z.string().optional(),
  phone: z.string().optional(),
})

type PreRegistrationData = z.infer<typeof preRegistrationSchema>

export default function PreRegistrationPage() {
  const [submitted, setSubmitted] = useState(false)
  const [loading, setLoading] = useState(false)

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<PreRegistrationData>({
    resolver: zodResolver(preRegistrationSchema),
  })

  const onSubmit = async (data: PreRegistrationData) => {
    setLoading(true)
    try {
      await apiClient.post('/pre-registration/public', data)
      setSubmitted(true)
    } catch {
      // error handled by interceptor
    } finally {
      setLoading(false)
    }
  }

  if (submitted) {
    return (
      <div className="flex min-h-screen items-center justify-center p-4">
        <Card className="w-full max-w-md">
          <CardContent className="flex flex-col items-center gap-4 pt-6 text-center">
            <div className="rounded-full bg-emerald-100 p-3 dark:bg-emerald-900/30">
              <Send className="h-6 w-6 text-emerald-600" />
            </div>
            <p className="text-lg font-medium">Pré-cadastro realizado com sucesso!</p>
            <p className="text-sm text-muted-foreground">
              Seus dados foram enviados. Entraremos em contato em breve.
            </p>
          </CardContent>
        </Card>
      </div>
    )
  }

  return (
    <div className="flex min-h-screen items-center justify-center p-4">
      <Card className="w-full max-w-md">
        <CardHeader className="text-center">
          <div className="mb-2 flex items-center justify-center gap-2 text-xl font-bold">
            <Send className="h-5 w-5 text-primary" />
            SaaS3 - Pré-cadastro
          </div>
          <CardTitle className="text-base font-normal text-muted-foreground">
            Preencha seus dados para iniciar o cadastro
          </CardTitle>
        </CardHeader>
        <CardContent>
          <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
            <div className="space-y-1">
              <label className="text-sm font-medium">Nome *</label>
              <Input {...register('name')} placeholder="Seu nome completo" />
              {errors.name && (
                <p className="text-xs text-destructive">{errors.name.message}</p>
              )}
            </div>

            <div className="space-y-1">
              <label className="text-sm font-medium">E-mail *</label>
              <Input {...register('email')} type="email" placeholder="seu@email.com" />
              {errors.email && (
                <p className="text-xs text-destructive">{errors.email.message}</p>
              )}
            </div>

            <div className="space-y-1">
              <label className="text-sm font-medium">Documento</label>
              <Input {...register('document')} placeholder="CPF ou CNPJ" />
            </div>

            <div className="space-y-1">
              <label className="text-sm font-medium">Telefone</label>
              <Input {...register('phone')} placeholder="(11) 99999-9999" />
            </div>

            <Button type="submit" className="w-full" disabled={loading}>
              <Send className="h-4 w-4" />
              {loading ? 'Enviando...' : 'Enviar Pré-cadastro'}
            </Button>
          </form>
        </CardContent>
      </Card>
    </div>
  )
}
