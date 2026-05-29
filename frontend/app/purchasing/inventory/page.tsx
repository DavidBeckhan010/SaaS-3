'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { Plus, Package, AlertTriangle } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable } from '@/shared/components/data-table'
import type { Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Input } from '@/components/ui/input'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import type { InventoryItemListItem } from '@/features/purchasing/types'

export default function InventoryPage() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const [search, setSearch] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['inventory', { search }],
    queryFn: () => purchasingService.getInventoryItems({ search: search || undefined }),
  })

  const items = data?.value ?? []

  const deleteMutation = useMutation({
    mutationFn: (id: string) => purchasingService.deleteInventoryItem(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['inventory'] }),
  })

  const columns: Column<InventoryItemListItem>[] = [
    {
      key: 'name',
      header: 'Nome',
      render: (item) => (
        <div className="flex items-center gap-2">
          <Package className="h-4 w-4 text-muted-foreground" />
          <span className="font-medium">{item.name}</span>
        </div>
      ),
    },
    {
      key: 'quantity',
      header: 'Quantidade',
      render: (item) => (
        <div className="flex items-center gap-1">
          <span className={item.isLowStock ? 'text-destructive font-medium' : ''}>{item.quantity}</span>
          {item.isLowStock && <AlertTriangle className="h-3 w-3 text-destructive" />}
        </div>
      ),
    },
    { key: 'minimumStock', header: 'Mínimo' },
    { key: 'unit', header: 'Unidade' },
    { key: 'location', header: 'Local', render: (item) => item.location ?? '-' },
    { key: 'categoryName', header: 'Categoria', render: (item) => item.categoryName ? <Badge variant="secondary">{item.categoryName}</Badge> : '-' },
    { key: 'createdAt', header: 'Criado em', render: (item) => formatDate(item.createdAt) },
  ]

  return (
    <DashboardShell>
      <PageHeader
        title="Estoque"
        description="Controle de itens de estoque"
        actions={
          <Button onClick={() => router.push('/purchasing/inventory/new')}>
            <Plus className="h-4 w-4" />
            Novo Item
          </Button>
        }
      />

      <div className="flex items-center gap-4 mt-4">
        <div className="relative flex-1 max-w-sm">
          <Input
            placeholder="Buscar itens..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
      </div>

      <div className="mt-4">
        <DataTable
          columns={columns}
          data={items}
          loading={isLoading}
          onRowClick={(item) => router.push(`/purchasing/inventory/${item.id}`)}
          emptyMessage="Nenhum item de estoque encontrado."
        />
      </div>
    </DashboardShell>
  )
}
