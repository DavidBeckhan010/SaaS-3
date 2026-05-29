'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { ClipboardList, Plus } from 'lucide-react'
import { toast } from 'sonner'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Input } from '@/components/ui/input'
import { Button } from '@/components/ui/button'
import { apiClient } from '@/shared/services/api-client'

interface OnboardingTemplate {
  id: string
  name: string
  description: string
  stepCount: number
}

export default function OnboardingPage() {
  const queryClient = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [newName, setNewName] = useState('')
  const [newDescription, setNewDescription] = useState('')

  const { data: templates, isLoading } = useQuery<OnboardingTemplate[]>({
    queryKey: ['onboarding-templates'],
    queryFn: () => apiClient.get('/onboarding/templates'),
  })

  const createMutation = useMutation({
    mutationFn: (data: { name: string; description: string }) =>
      apiClient.post('/onboarding/templates', data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['onboarding-templates'] })
      toast.success('Template criado com sucesso')
      setShowForm(false)
      setNewName('')
      setNewDescription('')
    },
  })

  return (
    <DashboardShell>
      <div className="space-y-6">
        <PageHeader
          title="Onboarding"
          description="Gerencie os templates de onboarding"
          actions={
            <Button onClick={() => setShowForm(!showForm)}>
              <Plus className="h-4 w-4" />
              Novo Template
            </Button>
          }
        />

        {showForm && (
          <Card className="border-dashed">
            <CardContent className="flex flex-col gap-3 pt-4">
              <Input
                placeholder="Nome do template"
                value={newName}
                onChange={(e) => setNewName(e.target.value)}
              />
              <Input
                placeholder="Descrição"
                value={newDescription}
                onChange={(e) => setNewDescription(e.target.value)}
              />
              <div className="flex gap-2">
                <Button
                  onClick={() =>
                    createMutation.mutate({ name: newName, description: newDescription })
                  }
                  disabled={!newName || createMutation.isPending}
                >
                  {createMutation.isPending ? 'Salvando...' : 'Salvar'}
                </Button>
                <Button variant="ghost" onClick={() => setShowForm(false)}>
                  Cancelar
                </Button>
              </div>
            </CardContent>
          </Card>
        )}

        {isLoading ? (
          <div className="flex items-center justify-center py-12">
            <p className="text-sm text-muted-foreground">Carregando...</p>
          </div>
        ) : templates && templates.length > 0 ? (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {templates.map((template) => (
              <Card key={template.id}>
                <CardHeader>
                  <div className="flex items-center gap-2">
                    <ClipboardList className="h-5 w-5 text-muted-foreground" />
                    <CardTitle>{template.name}</CardTitle>
                  </div>
                </CardHeader>
                <CardContent>
                  <p className="text-sm text-muted-foreground">
                    {template.description || 'Sem descrição'}
                  </p>
                  <p className="mt-3 text-xs text-muted-foreground">
                    {template.stepCount} etapa{template.stepCount !== 1 ? 's' : ''}
                  </p>
                </CardContent>
              </Card>
            ))}
          </div>
        ) : (
          <Card>
            <CardContent className="flex flex-col items-center gap-2 py-12 text-center">
              <ClipboardList className="h-8 w-8 text-muted-foreground" />
              <p className="text-sm text-muted-foreground">
                Nenhum template encontrado.
              </p>
              <p className="text-xs text-muted-foreground">
                Crie um novo template para começar.
              </p>
            </CardContent>
          </Card>
        )}
      </div>
    </DashboardShell>
  )
}
