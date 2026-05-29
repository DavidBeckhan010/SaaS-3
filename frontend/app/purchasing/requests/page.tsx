'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { Plus, FileText } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable } from '@/shared/components/data-table'
import type { Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { Input } from '@/components/ui/input'
import { purchasingService } from '@/features/purchasing/services'
import { formatDate } from '@/shared/lib/utils'
import type { PurchaseRequestListItem } from '@/features/purchasing/types'
import { REQUEST_STATUS_OPTIONS, REQUEST_STATUS_VARIANT, PRIORITY_VARIANT, formatCurrency } from '@/features/purchasing/types'

export default function PurchaseRequestsPage() {
  const router = useRouter()
  const queryClient = useQueryClient()
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('')

  const { data, isLoading } = useQuery({
    queryKey: ['purchasing-requests', { search, status: statusFilter }],
    queryFn: () => purchasingService.getRequests({ search: search || undefined, status: statusFilter || undefined }),
  })

  const requests = data?.value ?? []

  const columns: Column<PurchaseRequestListItem>[] = [
    {
      key: 'requestNumber',
      header: 'Nº Solicitação',
      render: (item) => (
        <div className="flex items-center gap-2">
          <FileText className="h-4 w-4 text-muted-foreground" />
          <span className="font-medium">{item.requestNumber}</span>
        </div>
      ),
    },
    { key: 'title', header: 'Título' },
    {
      key: 'status',
      header: 'Status',
      render: (item) => (
        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${REQUEST_STATUS_VARIANT[item.status] ?? ''}`}>
          {REQUEST_STATUS_OPTIONS.find(s => s.value === item.status)?.label ?? item.status}
        </span>
      ),
    },
    {
      key: 'priority',
      header: 'Prioridade',
      render: (item) => (
        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${PRIORITY_VARIANT[item.priority] ?? ''}`}>
          {item.priority}
        </span>
      ),
    },
    { key: 'itemCount', header: 'Itens' },
    {
      key: 'totalEstimatedValue',
      header: 'Valor Estimado',
      render: (item) => formatCurrency(item.totalEstimatedValue),
    },
    { key: 'createdAt', header: 'Criado em', render: (item) => formatDate(item.createdAt) },
  ]

  return (
    <DashboardShell>
      <PageHeader
        title="Solicitações de Compra"
        description="Gerenciar solicitações de compra"
        actions={
          <Button onClick={() => router.push('/purchasing/requests/new')}>
            <Plus className="h-4 w-4" />
            Nova Solicitação
          </Button>
        }
      />

      <div className="flex items-center gap-4 mt-4">
        <div className="relative flex-1 max-w-sm">
          <Input
            placeholder="Buscar solicitações..."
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
          {REQUEST_STATUS_OPTIONS.map(s => (
            <option key={s.value} value={s.value}>{s.label}</option>
          ))}
        </select>
      </div>

      <div className="mt-4">
        <DataTable
          columns={columns}
          data={requests}
          loading={isLoading}
          onRowClick={(item) => router.push(`/purchasing/requests/${item.id}`)}
          emptyMessage="Nenhuma solicitação encontrada."
        />
      </div>
    </DashboardShell>
  )
}
