'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Building2, Plus, Trash2, ChevronRight, ChevronDown } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { apiClient } from '@/shared/services/api-client'
import { cn } from '@/shared/lib/utils'

interface DepartmentNode {
  id: string
  name: string
  slug: string
  description?: string
  parentId?: string
  managerName?: string
  userCount: number
  children: DepartmentNode[]
}

interface CreateDepartmentData {
  name: string
  description?: string
  parentId?: string
  managerId?: string
}

export default function DepartmentsPage() {
  const queryClient = useQueryClient()
  const [showCreateForm, setShowCreateForm] = useState(false)
  const [expandedIds, setExpandedIds] = useState<Set<string>>(new Set())
  const [newName, setNewName] = useState('')
  const [newDescription, setNewDescription] = useState('')
  const [newParentId, setNewParentId] = useState('')
  const [newManagerId, setNewManagerId] = useState('')

  const { data: departments } = useQuery<DepartmentNode[]>({
    queryKey: ['departments'],
    queryFn: () => apiClient.get('/departments'),
  })

  const { data: users } = useQuery<{ id: string; name: string }[]>({
    queryKey: ['users'],
    queryFn: () => apiClient.get('/users'),
  })

  const createMutation = useMutation({
    mutationFn: (data: CreateDepartmentData) =>
      apiClient.post('/departments', data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['departments'] })
      setShowCreateForm(false)
      setNewName('')
      setNewDescription('')
      setNewParentId('')
      setNewManagerId('')
    },
  })

  const deleteMutation = useMutation({
    mutationFn: (id: string) => apiClient.delete(`/departments/${id}`),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['departments'] })
    },
  })

  const toggleExpand = (id: string) => {
    setExpandedIds((prev) => {
      const next = new Set(prev)
      if (next.has(id)) next.delete(id)
      else next.add(id)
      return next
    })
  }

  const renderTree = (nodes: DepartmentNode[], depth = 0) => {
    return nodes.map((dept) => {
      const isExpanded = expandedIds.has(dept.id)
      const hasChildren = dept.children.length > 0

      return (
        <div key={dept.id}>
          <div
            className={cn(
              'flex items-center gap-2 rounded-lg px-3 py-2 transition-colors hover:bg-muted/50',
              depth > 0 && 'ml-6'
            )}
          >
            {hasChildren ? (
              <button
                onClick={() => toggleExpand(dept.id)}
                className="text-muted-foreground hover:text-foreground"
              >
                {isExpanded ? (
                  <ChevronDown className="h-4 w-4" />
                ) : (
                  <ChevronRight className="h-4 w-4" />
                )}
              </button>
            ) : (
              <span className="w-4" />
            )}
            <Building2 className="h-4 w-4 text-muted-foreground shrink-0" />
            <div className="flex-1 min-w-0">
              <span className="text-sm font-medium">{dept.name}</span>
              {dept.managerName && (
                <span className="ml-2 text-xs text-muted-foreground">
                  ({dept.managerName})
                </span>
              )}
            </div>
            <div className="flex items-center gap-2 shrink-0">
              <Badge variant="secondary" className="text-xs">
                {dept.userCount}
              </Badge>
              <Button
                variant="ghost"
                size="icon-xs"
                onClick={() => deleteMutation.mutate(dept.id)}
                disabled={deleteMutation.isPending}
              >
                <Trash2 className="h-3 w-3" />
              </Button>
            </div>
          </div>
          {hasChildren && isExpanded && (
            <div className="border-l border-border ml-5">
              {renderTree(dept.children, depth + 1)}
            </div>
          )}
        </div>
      )
    })
  }

  return (
    <DashboardShell>
      <div className="space-y-6">
        <PageHeader
          title="Departamentos"
          actions={
            <Button onClick={() => setShowCreateForm(!showCreateForm)}>
              <Plus className="mr-1 h-4 w-4" />
              Novo Departamento
            </Button>
          }
        />

        {showCreateForm && (
          <Card className="border-dashed">
            <CardContent className="flex flex-col gap-3 pt-4">
              <Input
                placeholder="Nome do departamento"
                value={newName}
                onChange={(e) => setNewName(e.target.value)}
              />
              <Input
                placeholder="Descrição"
                value={newDescription}
                onChange={(e) => setNewDescription(e.target.value)}
              />
              <select
                className="h-8 w-full min-w-0 rounded-lg border border-input bg-transparent px-2.5 py-1 text-base transition-colors outline-none md:text-sm"
                value={newParentId}
                onChange={(e) => setNewParentId(e.target.value)}
              >
                <option value="">Sem departamento pai</option>
                {departments?.map((dept) => (
                  <option key={dept.id} value={dept.id}>
                    {dept.name}
                  </option>
                ))}
              </select>
              <select
                className="h-8 w-full min-w-0 rounded-lg border border-input bg-transparent px-2.5 py-1 text-base transition-colors outline-none md:text-sm"
                value={newManagerId}
                onChange={(e) => setNewManagerId(e.target.value)}
              >
                <option value="">Sem gestor</option>
                {users?.map((user) => (
                  <option key={user.id} value={user.id}>
                    {user.name}
                  </option>
                ))}
              </select>
              <div className="flex gap-2">
                <Button
                  onClick={() =>
                    createMutation.mutate({
                      name: newName,
                      description: newDescription,
                      parentId: newParentId || undefined,
                      managerId: newManagerId || undefined,
                    })
                  }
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
                    setNewParentId('')
                    setNewManagerId('')
                  }}
                >
                  Cancelar
                </Button>
              </div>
            </CardContent>
          </Card>
        )}

        <Card>
          <CardContent className="pt-4">
            {departments && departments.length > 0 ? (
              renderTree(departments)
            ) : (
              <p className="text-sm text-muted-foreground text-center py-8">
                Nenhum departamento encontrado.
              </p>
            )}
          </CardContent>
        </Card>
      </div>
    </DashboardShell>
  )
}
