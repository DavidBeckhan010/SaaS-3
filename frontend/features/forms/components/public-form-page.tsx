'use client'

import { useQuery } from '@tanstack/react-query'
import { notFound } from 'next/navigation'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { apiClient } from '@/shared/services/api-client'
import { FormRenderer } from './form-renderer'
import type { FormDetail } from '../types'

interface PublicFormPageProps {
  formId: string
}

function FormContent({ form }: { form: FormDetail }) {
  return (
    <div className="flex min-h-screen items-center justify-center p-4">
      <Card className="w-full max-w-2xl">
        <CardHeader className="text-center">
          <CardTitle className="text-xl">{form.name}</CardTitle>
          {form.description && (
            <p className="text-sm text-muted-foreground mt-1">{form.description}</p>
          )}
        </CardHeader>
        <CardContent>
          <FormRenderer
            form={form}
            onSuccess={() => {
              // Could redirect to a thank you page
            }}
          />
        </CardContent>
      </Card>
    </div>
  )
}

export function PublicFormPage({ formId }: PublicFormPageProps) {
  const { data, isLoading } = useQuery({
    queryKey: ['public-form', formId],
    queryFn: () => apiClient.get<{ value: FormDetail }>(`/public/forms/${formId}`),
  })

  if (isLoading) {
    return (
      <div className="flex min-h-screen items-center justify-center p-4">
        <div className="text-muted-foreground">Carregando...</div>
      </div>
    )
  }

  if (!data?.value) return notFound()

  return <FormContent form={data.value} />
}
