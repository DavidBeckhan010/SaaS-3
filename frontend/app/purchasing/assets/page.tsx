'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { Plus, Monitor } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable } from '@/shared/components/data-table'
import type { Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Input } from '@/components/ui/input'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import type { AssetListItem } from '@/features/purchasing/types'
import { ASSET_STATUS_OPTIONS, ASSET_STATUS_VARIANT } from '@/features/purchasing/types'

export default function AssetsPage() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['assets', { search, status: statusFilter }],
    queryFn: () => purchasingService.getAssets({ search: search || undefined, status: statusFilter || undefined }),
  })

  const assets = data?.value ?? []

  const deleteMutation = useMutation({
    mutationFn: (id: string) => purchasingService.deleteAsset(id),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['assets'] }),
  })

  const columns: Column<AssetListItem>[] = [
    {
      key: 'assetTag',
      header: 'Tag',
      render: (item) => (
        <div className="flex items-center gap-2">
          <Monitor className="h-4 w-4 text-muted-foreground" />
          <span className="font-mono text-sm">{item.assetTag}</span>
        </div>
      ),
    },
    { key: 'name', header: 'Nome' },
    {
      key: 'status',
      header: 'Status',
      render: (item) => (
        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${ASSET_STATUS_VARIANT[item.status] ?? ''}`}>
          {ASSET_STATUS_OPTIONS.find(s => s.value === item.status)?.label ?? item.status}
        </span>
      ),
    },
    {
      key: 'categoryName',
      header: 'Categoria',
      render: (item) => item.categoryName ? <Badge variant="secondary">{item.categoryName}</Badge> : '-',
    },
    { key: 'location', header: 'Localização', render: (item) => item.location ?? '-' },
    { key: 'createdAt', header: 'Criado em', render: (item) => formatDate(item.createdAt) },
  ]

  return (
    <DashboardShell>
      <PageHeader
        title="Patrimônio"
        description="Controle de ativos"
        actions={
          <Button onClick={() => router.push('/purchasing/assets/new')}>
            <Plus className="h-4 w-4" />
            Novo Ativo
          </Button>
        }
      />

      <div className="flex items-center gap-4 mt-4">
        <div className="relative flex-1 max-w-sm">
          <Input
            placeholder="Buscar ativos..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>
        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="h-9 rounded-lg border border-input bg-transparent px-3 text-sm outline-none"
        >
          <option value="">Todos os Status</option>
          {ASSET_STATUS_OPTIONS.map(s => (
            <option key={s.value} value={s.value}>{s.label}</option>
          ))}
        </select>
      </div>

      <div className="mt-4">
        <DataTable
          columns={columns}
          data={assets}
          loading={isLoading}
          onRowClick={(item) => router.push(`/purchasing/assets/${item.id}`)}
          emptyMessage="Nenhum ativo encontrado."
        />
      </div>
    </DashboardShell>
  )
}
