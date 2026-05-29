'use client'

import { useParams, useRouter } from 'next/navigation'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ArrowLeft, Send, Trash2, FileText, List } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { formsService } from '@/features/forms/services'
import { FormBuilderContainer } from '@/features/forms/components/builder/form-builder-container'
import { FormRenderer } from '@/features/forms/components/form-renderer'
import { formatDate } from '@/shared/lib/utils'
import { useState } from 'react'

const statusLabel: Record<string, string> = {
  Draft: 'Rascunho',
  Published: 'Publicado',
  Archived: 'Arquivado',
}

const statusVariant: Record<string, string> = {
  Draft: 'bg-amber-100 text-amber-700',
  Published: 'bg-emerald-100 text-emerald-700',
  Archived: 'bg-gray-100 text-gray-600',
}

export default function FormDetailPage() {
  const { id } = useParams<{ id: string }>()
  const router = useRouter()
  const queryClient = useQueryClient()
  const [tab, setTab] = useState<'builder' | 'preview'>('builder')

  const { data, isLoading } = useQuery({
    queryKey: ['form', id],
    queryFn: () => formsService.getById(id),
  })

  const publishMutation = useMutation({
    mutationFn: () => formsService.publish(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['form', id] }),
  })

  const deleteMutation = useMutation({
    mutationFn: () => formsService.delete(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['forms'] })
      router.push('/forms')
    },
  })

  if (isLoading || !data?.value) {
    return (
      <DashboardShell>
        <div className="flex items-center justify-center py-12 text-muted-foreground">Carregando...</div>
      </DashboardShell>
    )
  }

  const form = data.value

  return (
    <DashboardShell>
      {tab === 'builder' ? (
        <FormBuilderContainer formId={id} />
      ) : (
        <>
          <div className="flex items-center justify-between mb-6">
            <div className="flex items-center gap-4">
              <Button variant="ghost" size="icon-sm" onClick={() => setTab('builder')}>
                <ArrowLeft className="h-4 w-4" />
              </Button>
              <div>
                <div className="flex items-center gap-2">
                  <h1 className="text-xl font-semibold">{form.name}</h1>
                  <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${statusVariant[form.status] ?? ''}`}>
                    {statusLabel[form.status] ?? form.status}
                  </span>
                  <Badge variant="secondary">v{form.version}</Badge>
                </div>
                {form.description && (
                  <p className="text-sm text-muted-foreground mt-1">{form.description}</p>
                )}
              </div>
            </div>
            <div className="flex items-center gap-2">
              {form.status !== 'Published' && (
                <Button variant="outline" size="sm" onClick={() => publishMutation.mutate()} disabled={publishMutation.isPending}>
                  <Send className="h-4 w-4 mr-1" />
                  Publicar
                </Button>
              )}
              <Button variant="destructive" size="sm" onClick={() => { if (confirm('Tem certeza que deseja excluir este formulário?')) deleteMutation.mutate() }} disabled={deleteMutation.isPending}>
                <Trash2 className="h-4 w-4 mr-1" />
                Excluir
              </Button>
            </div>
          </div>
          <div className="max-w-2xl mx-auto">
            <div className="rounded-lg border p-6">
              <h2 className="text-lg font-semibold mb-1">{form.name}</h2>
              {form.description && <p className="text-sm text-muted-foreground mb-6">{form.description}</p>}
              <FormRenderer form={form} />
            </div>
          </div>
        </>
      )}
    </DashboardShell>
  )
}
