'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Plus, Trash2, Tag } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Input } from '@/components/ui/input'
import { purchasingService } from '@/features/purchasing/services'

export default function AssetCategoriesPage() {
  const queryClient = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [newName, setNewName] = useState('')
  const [newDescription, setNewDescription] = useState('')

  const { data: categories, isLoading } = useQuery({
    queryKey: ['asset-categories'],
    queryFn: () => purchasingService.getAssetCategories(),
  })

  const createMutation = useMutation({
    mutationFn: (data: { name: string; description?: string | null }) => purchasingService.createAssetCategory(data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['asset-categories'] })
      setShowForm(false)
      setNewName('')
      setNewDescription('')
    },
  })

  const deleteMutation = useMutation({
    mutationFn: (id: string) => purchasingService.deleteAssetCategory(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['asset-categories'] }),
  })

  const items = categories?.value ?? []

  return (
    <DashboardShell>
      <PageHeader
        title="Categorias de Patrimônio"
        description="Gerenciar categorias de ativos"
        actions={
          <Button onClick={() => setShowForm(!showForm)}>
            <Plus className="h-4 w-4" />
            Nova Categoria
          </Button>
        }
      />

      {showForm && (
        <Card className="border-dashed mt-4">
          <CardContent className="flex flex-col gap-3 pt-4">
            <Input
              placeholder="Nome da categoria"
              value={newName}
              onChange={(e) => setNewName(e.target.value)}
            />
            <Input
              placeholder="Descrição"
              value={newDescription}
              onChange={(e) => setNewDescription(e.target.value)}
            />
            <div className="flex gap-2">
              <Button onClick={() => createMutation.mutate({ name: newName, description: newDescription || null })} disabled={!newName || createMutation.isPending}>
                {createMutation.isPending ? 'Salvando...' : 'Salvar'}
              </Button>
              <Button variant="ghost" onClick={() => setShowForm(false)}>Cancelar</Button>
            </div>
          </CardContent>
        </Card>
      )}

      <div className="grid gap-4 mt-4 sm:grid-cols-2 lg:grid-cols-3">
        {items.map((cat) => (
          <Card key={cat.id}>
            <CardHeader className="flex flex-row items-center justify-between">
              <div className="flex items-center gap-2">
                <Tag className="h-4 w-4 text-muted-foreground" />
                <CardTitle className="text-sm">{cat.name}</CardTitle>
              </div>
              <Button variant="ghost" size="icon-sm" onClick={() => { if (confirm('Excluir categoria?')) deleteMutation.mutate(cat.id) }}>
                <Trash2 className="h-3 w-3 text-destructive" />
              </Button>
            </CardHeader>
            <CardContent>
              <p className="text-xs text-muted-foreground">{cat.description ?? 'Sem descrição'}</p>
              <p className="text-xs text-muted-foreground mt-2">
                <Badge variant="secondary">{cat.assetCount}</Badge> ativo(s)
              </p>
            </CardContent>
          </Card>
        ))}
      </div>

      {items.length === 0 && !isLoading && (
        <div className="flex items-center justify-center py-12 text-sm text-muted-foreground border-2 border-dashed rounded-lg mt-4">
          Nenhuma categoria encontrada.
        </div>
      )}
    </DashboardShell>
  )
}
