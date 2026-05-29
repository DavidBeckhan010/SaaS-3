'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Shield, Plus, Trash2 } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { apiClient } from '@/shared/services/api-client'
import { cn } from '@/shared/lib/utils'

interface Role {
  id: string
  name: string
  slug: string
  description?: string
  userCount: number
}

interface RoleDetail extends Role {
  isSystem: boolean
  permissions: string[]
}

export default function RolesPage() {
  const queryClient = useQueryClient()
  const [showCreateForm, setShowCreateForm] = useState(false)
  const [selectedRoleId, setSelectedRoleId] = useState<string | null>(null)
  const [newName, setNewName] = useState('')
  const [newDescription, setNewDescription] = useState('')

  const { data: roles } = useQuery<Role[]>({
    queryKey: ['roles'],
    queryFn: () => apiClient.get('/roles'),
  })

  const { data: selectedRole } = useQuery<RoleDetail>({
    queryKey: ['roles', selectedRoleId],
    queryFn: () => apiClient.get(`/roles/${selectedRoleId}`),
    enabled: !!selectedRoleId,
  })

  const createMutation = useMutation({
    mutationFn: (data: { name: string; description?: string }) =>
      apiClient.post('/roles', data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['roles'] })
      setShowCreateForm(false)
      setNewName('')
      setNewDescription('')
    },
  })

  const deleteMutation = useMutation({
    mutationFn: (id: string) => apiClient.delete(`/roles/${id}`),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['roles'] })
      if (selectedRoleId) setSelectedRoleId(null)
    },
  })

  return (
    <DashboardShell>
      <div className="space-y-6">
        <PageHeader
          title="Funções"
          actions={
            <Button onClick={() => setShowCreateForm(!showCreateForm)}>
              <Plus className="mr-1 h-4 w-4" />
              Nova Função
            </Button>
          }
        />

        {showCreateForm && (
          <Card className="border-dashed">
            <CardContent className="flex flex-col gap-3 pt-4">
              <Input
                placeholder="Nome da função"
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
                  onClick={() => createMutation.mutate({ name: newName, description: newDescription })}
                  disabled={!newName || createMutation.isPending}
                >
                  {createMutation.isPending ? 'Salvando...' : 'Salvar'}
                </Button>
                <Button
                  variant="ghost"
                  onClick={() => {
                    setShowCreateForm(false)
                    setNewName('')
                    setNewDescription('')
                  }}
                >
                  Cancelar
                </Button>
              </div>
            </CardContent>
          </Card>
        )}

        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
          {roles?.map((role) => (
            <Card
              key={role.id}
              className={cn(
                'cursor-pointer transition-colors hover:border-primary/50',
                selectedRoleId === role.id && 'border-primary'
              )}
              onClick={() => setSelectedRoleId(selectedRoleId === role.id ? null : role.id)}
            >
              <CardHeader className="flex flex-row items-center justify-between">
                <div className="flex items-center gap-2">
                  <Shield className="h-4 w-4 text-muted-foreground" />
                  <CardTitle className="text-sm">{role.name}</CardTitle>
                </div>
                <Badge variant="secondary">{role.userCount}</Badge>
              </CardHeader>
              {role.description && (
                <CardContent className="pt-0">
                  <p className="text-sm text-muted-foreground">{role.description}</p>
                </CardContent>
              )}
            </Card>
          ))}
        </div>

        {selectedRole && (
          <Card>
            <CardHeader className="flex flex-row items-center justify-between">
              <CardTitle className="text-base">{selectedRole.name}</CardTitle>
              <div className="flex items-center gap-2">
                <Badge variant={selectedRole.isSystem ? 'secondary' : 'default'}>
                  {selectedRole.isSystem ? 'Sistema' : 'Personalizada'}
                </Badge>
                <Button
                  variant="destructive"
                  size="sm"
                  onClick={() => deleteMutation.mutate(selectedRole.id)}
                  disabled={selectedRole.isSystem || deleteMutation.isPending}
                >
                  <Trash2 className="h-4 w-4" />
                </Button>
              </div>
            </CardHeader>
            <CardContent className="space-y-4">
              <div>
                <p className="text-sm font-medium text-muted-foreground">Identificador</p>
                <p className="text-sm">{selectedRole.slug}</p>
              </div>
              {selectedRole.description && (
                <div>
                  <p className="text-sm font-medium text-muted-foreground">Descrição</p>
                  <p className="text-sm">{selectedRole.description}</p>
                </div>
              )}
              <div>
                <p className="text-sm font-medium text-muted-foreground">Usuários</p>
                <p className="text-sm">{selectedRole.userCount} usuário(s)</p>
              </div>
              {selectedRole.permissions.length > 0 && (
                <div>
                  <p className="text-sm font-medium text-muted-foreground mb-2">Permissões</p>
                  <div className="flex flex-wrap gap-1">
                    {selectedRole.permissions.map((permission) => (
                      <Badge key={permission} variant="outline">
                        {permission}
                      </Badge>
                    ))}
                  </div>
                </div>
              )}
            </CardContent>
          </Card>
        )}
      </div>
    </DashboardShell>
  )
}
