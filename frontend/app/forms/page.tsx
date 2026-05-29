'use client'

import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { Plus, ClipboardList, Eye, Send, Copy, Archive, Globe } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable } from '@/shared/components/data-table'
import type { Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { formsService } from '@/features/forms/services'
import { FormDialog } from '@/features/forms/components/form-dialog'
import { formatDate } from '@/shared/lib/utils'
import type { FormListItem } from '@/features/forms/types'

const statusVariant: Record<string, string> = {
  Draft: 'bg-amber-100 text-amber-700',
  Published: 'bg-emerald-100 text-emerald-700',
  Archived: 'bg-gray-100 text-gray-600',
}

const statusLabel: Record<string, string> = {
  Draft: 'Rascunho',
  Published: 'Publicado',
  Archived: 'Arquivado',
}

export default function FormsPage() {
  const router = useRouter()
  const [dialogOpen, setDialogOpen] = useState(false)
  const [selectedForm, setSelectedForm] = useState<FormListItem | undefined>()

  const { data, isLoading } = useQuery({
    queryKey: ['forms'],
    queryFn: () => formsService.getAll(),
  })

  const forms = data?.value ?? []

  const columns: Column<FormListItem>[] = [
    {
      key: 'name',
      header: 'Nome',
      render: (item) => (
        <div className="flex items-center gap-2">
          <ClipboardList className="h-4 w-4 text-muted-foreground" />
          <span className="font-medium">{item.name}</span>
        </div>
      ),
    },
    {
      key: 'description',
      header: 'Descrição',
      render: (item) => item.description ?? '-',
    },
    {
      key: 'module',
      header: 'Módulo',
      render: (item) => item.module ? <Badge variant="secondary">{item.module}</Badge> : '-',
    },
    {
      key: 'version',
      header: 'Versão',
      render: (item) => `v${item.version}`,
    },
    {
      key: 'status',
      header: 'Status',
      render: (item) => (
        <span className={`inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ${statusVariant[item.status] ?? ''}`}>
          {item.status === 'Published' && <Globe className="h-3 w-3 mr-1" />}
          {statusLabel[item.status] ?? item.status}
        </span>
      ),
    },
    {
      key: 'submissionCount',
      header: 'Respostas',
    },
    {
      key: 'createdAt',
      header: 'Criado em',
      render: (item) => formatDate(item.createdAt),
    },
    {
      key: 'actions',
      header: '',
      render: (item) => (
        <div className="flex items-center justify-end gap-1" onClick={(e) => e.stopPropagation()}>
          <Button
            variant="ghost"
            size="icon-sm"
            onClick={() => router.push(`/forms/${item.id}`)}
            title="Editar campos"
          >
            <Eye className="h-4 w-4" />
          </Button>
          <Button
            variant="ghost"
            size="icon-sm"
            onClick={async () => {
              try {
                await formsService.publish(item.id)
              } catch { /* ignore */ }
            }}
            title="Publicar"
          >
            <Send className="h-4 w-4" />
          </Button>
          <Button
            variant="ghost"
            size="icon-sm"
            onClick={() => navigator.clipboard.writeText(`${window.location.origin}/forms/${item.id}/public`)}
            title="Copiar link público"
          >
            <Copy className="h-4 w-4" />
          </Button>
        </div>
      ),
      className: 'w-24',
    },
  ]

  return (
    <DashboardShell>
      <PageHeader
        title="Formulários"
        description="Crie e gerencie formulários dinâmicos"
        actions={
          <Button onClick={() => { setSelectedForm(undefined); setDialogOpen(true) }}>
            <Plus className="h-4 w-4" />
            Novo Formulário
          </Button>
        }
      />

      <div className="mt-4">
        <DataTable
          columns={columns}
          data={forms}
          loading={isLoading}
          onRowClick={(item) => router.push(`/forms/${item.id}`)}
          emptyMessage="Nenhum formulário encontrado."
        />
      </div>

      <FormDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        form={selectedForm}
      />
    </DashboardShell>
  )
}
