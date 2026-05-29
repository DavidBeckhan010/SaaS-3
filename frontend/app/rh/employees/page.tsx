'use client'

import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { Plus, Search, Pencil, Trash2 } from 'lucide-react'

import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable } from '@/shared/components/data-table'
import type { Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Badge } from '@/components/ui/badge'
import { employeesService } from '@/features/rh/services'
import { EmployeeDialog } from '@/features/rh/components/employee-dialog'
import { formatDate } from '@/shared/lib/utils'
import type { EmployeeListItem } from '@/features/rh/types'

const statusVariant: Record<string, string> = {
  Active: 'bg-emerald-100 text-emerald-700',
  Pending: 'bg-amber-100 text-amber-700',
  PreRegistration: 'bg-blue-100 text-blue-700',
  Terminated: 'bg-gray-100 text-gray-600',
}

const employeeTypeLabel: Record<string, string> = {
  employee: 'Funcionário',
  intern: 'Estagiário',
  contractor: 'Consultor',
  fellow: 'Bolsista',
}

export default function EmployeesPage() {
  const [search, setSearch] = useState('')
  const [statusFilter, setStatusFilter] = useState('')
  const [typeFilter, setTypeFilter] = useState('')
  const [dialogOpen, setDialogOpen] = useState(false)
  const [selectedEmployee, setSelectedEmployee] = useState<EmployeeListItem | undefined>()

  const { data, isLoading } = useQuery({
    queryKey: ['employees', { search, status: statusFilter, type: typeFilter }],
    queryFn: () =>
      employeesService.getAll({
        search: search || undefined,
        status: statusFilter || undefined,
        type: typeFilter || undefined,
      }),
  })

  const employees = data?.items ?? []

  const columns: Column<EmployeeListItem>[] = [
    {
      key: 'name',
      header: 'Nome',
      render: (item) => <span className="font-medium">{item.name}</span>,
    },
    {
      key: 'email',
      header: 'E-mail',
    },
    {
      key: 'type',
      header: 'Tipo',
      render: (item) => (
        <Badge variant="secondary">{employeeTypeLabel[item.type] ?? item.type}</Badge>
      ),
    },
    {
      key: 'status',
      header: 'Status',
      render: (item) => (
        <span
          className={[
            'inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium',
            statusVariant[item.status] ?? 'bg-gray-100 text-gray-600',
          ].join(' ')}
        >
          {item.status}
        </span>
      ),
    },
    {
      key: 'department',
      header: 'Departamento',
      render: (item) => item.department ?? '-',
    },
    {
      key: 'hireDate',
      header: 'Data de Contratação',
      render: (item) => (item.hireDate ? formatDate(item.hireDate) : '-'),
    },
    {
      key: 'actions',
      header: '',
      render: (item) => (
        <div className="flex items-center justify-end gap-1" onClick={(e) => e.stopPropagation()}>
          <Button
            variant="ghost"
            size="icon-sm"
            onClick={() => {
              setSelectedEmployee(item)
              setDialogOpen(true)
            }}
          >
            <Pencil className="h-4 w-4" />
          </Button>
          <Button
            variant="ghost"
            size="icon-sm"
            onClick={async () => {
              if (confirm('Tem certeza que deseja excluir este colaborador?')) {
                try {
                  await employeesService.delete(item.id)
                } catch {
                  // handled by interceptors
                }
              }
            }}
          >
            <Trash2 className="h-4 w-4" />
          </Button>
        </div>
      ),
      className: 'w-16',
    },
  ]

  return (
    <DashboardShell>
      <PageHeader
        title="Colaboradores"
        actions={
          <Button
            onClick={() => {
              setSelectedEmployee(undefined)
              setDialogOpen(true)
            }}
          >
            <Plus className="h-4 w-4" />
            Novo Colaborador
          </Button>
        }
      />

      <div className="mt-4 flex items-center gap-3">
        <div className="relative flex-1">
          <Search className="absolute left-2.5 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            placeholder="Buscar colaborador..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="pl-8"
          />
        </div>

        <select
          value={statusFilter}
          onChange={(e) => setStatusFilter(e.target.value)}
          className="h-8 w-40 rounded-lg border border-input bg-transparent px-2.5 py-1 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
        >
          <option value="">Todos Status</option>
          <option value="Active">Ativo</option>
          <option value="Pending">Pendente</option>
          <option value="Terminated">Desligado</option>
        </select>

        <select
          value={typeFilter}
          onChange={(e) => setTypeFilter(e.target.value)}
          className="h-8 w-40 rounded-lg border border-input bg-transparent px-2.5 py-1 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50"
        >
          <option value="">Todos Tipos</option>
          <option value="employee">Funcionário</option>
          <option value="intern">Estagiário</option>
          <option value="contractor">Consultor</option>
          <option value="fellow">Bolsista</option>
        </select>
      </div>

      <div className="mt-4">
        <DataTable
          columns={columns}
          data={employees}
          loading={isLoading}
          onRowClick={(item) => {
            setSelectedEmployee(item)
            setDialogOpen(true)
          }}
        />
      </div>

      <EmployeeDialog
        open={dialogOpen}
        onOpenChange={setDialogOpen}
        employee={selectedEmployee}
      />
    </DashboardShell>
  )
}
