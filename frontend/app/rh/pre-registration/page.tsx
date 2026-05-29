'use client'

import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { CheckCircle, XCircle, Clock } from 'lucide-react'
import { toast } from 'sonner'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable, type Column } from '@/shared/components/data-table'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { EnterpriseDatePicker } from '@/shared/components/date-picker/enterprise-date-picker'
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogFooter,
} from '@/components/ui/dialog'
import { apiClient } from '@/shared/services/api-client'
import { formatDate } from '@/shared/lib/utils'

interface PreRegistration {
  id: string
  name: string
  email: string
  document?: string
  phone?: string
  status: 'Pending' | 'Approved' | 'Rejected'
  source: string
  createdAt: string
}

interface ApprovePayload {
  employeeType: string
  departmentId: string
  hireDate: string
  approvedBy: string
}

export default function PreRegistrationsPage() {
  const queryClient = useQueryClient()
  const [selectedId, setSelectedId] = useState<string | null>(null)
  const [dialogOpen, setDialogOpen] = useState(false)
  const [selectedName, setSelectedName] = useState('')
  const [employeeType, setEmployeeType] = useState('Employee')
  const [departmentId, setDepartmentId] = useState('')
  const [hireDate, setHireDate] = useState('')

  const { data: preRegistrations, isLoading } = useQuery({
    queryKey: ['pre-registrations'],
    queryFn: () => apiClient.get<{ items: PreRegistration[] }>('/pre-registration'),
  })

  const { data: departments } = useQuery({
    queryKey: ['departments-flat'],
    queryFn: () => apiClient.get<{ id: string; name: string }[]>('/departments'),
  })

  const approveMutation = useMutation({
    mutationFn: ({ id, data }: { id: string; data: ApprovePayload }) =>
      apiClient.post(`/pre-registration/${id}/approve`, data),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['pre-registrations'] })
      toast.success('Pré-cadastro aprovado com sucesso')
      setDialogOpen(false)
      setSelectedId(null)
    },
  })

  const openApproveDialog = (item: PreRegistration) => {
    setSelectedId(item.id)
    setSelectedName(item.name)
    setDialogOpen(true)
  }

  const handleApprove = () => {
    if (!selectedId) return
    approveMutation.mutate({
      id: selectedId,
      data: {
        employeeType,
        departmentId,
        hireDate,
        approvedBy: '00000000-0000-0000-0000-000000000000',
      },
    })
  }

  const statusBadge = (status: string) => {
    const map: Record<string, { label: string; variant: 'default' | 'secondary' | 'destructive' }> = {
      Pending: { label: 'Pendente', variant: 'secondary' },
      Approved: { label: 'Aprovado', variant: 'default' },
      Rejected: { label: 'Rejeitado', variant: 'destructive' },
    }
    const { label, variant } = map[status] ?? { label: status, variant: 'secondary' as const }
    return <Badge variant={variant}>{label}</Badge>
  }

  const columns: Column<PreRegistration>[] = [
    { key: 'name', header: 'Nome' },
    { key: 'email', header: 'E-mail' },
    { key: 'status', header: 'Status', render: (item) => statusBadge(item.status) },
    { key: 'source', header: 'Origem' },
    { key: 'createdAt', header: 'Data', render: (item) => formatDate(item.createdAt) },
    {
      key: 'actions',
      header: '',
      render: (item) =>
        item.status === 'Pending' ? (
          <Button size="sm" variant="outline" onClick={() => openApproveDialog(item)}>
            Aprovar
          </Button>
        ) : null,
    },
  ]

  return (
    <DashboardShell>
      <div className="space-y-6">
        <PageHeader
          title="Pré-cadastros"
          description="Gerencie os pré-cadastros realizados"
        />

        <DataTable
          columns={columns}
          data={preRegistrations?.items ?? []}
          loading={isLoading}
        />

        <Dialog open={dialogOpen} onOpenChange={setDialogOpen}>
          <DialogContent>
            <DialogHeader>
              <DialogTitle>Aprovar {selectedName}</DialogTitle>
            </DialogHeader>
            <div className="space-y-4 py-2">
              <div className="space-y-1">
                <label className="text-sm font-medium">Tipo de Contrato</label>
                <select
                  className="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 py-1 text-sm outline-none"
                  value={employeeType}
                  onChange={(e) => setEmployeeType(e.target.value)}
                >
                  <option value="Employee">Funcionário</option>
                  <option value="Intern">Estagiário</option>
                  <option value="Contractor">Consultor</option>
                  <option value="Fellow">Bolsista</option>
                </select>
              </div>
              <div className="space-y-1">
                <label className="text-sm font-medium">Departamento</label>
                <select
                  className="h-8 w-full rounded-lg border border-input bg-transparent px-2.5 py-1 text-sm outline-none"
                  value={departmentId}
                  onChange={(e) => setDepartmentId(e.target.value)}
                >
                  <option value="">Selecione...</option>
                  {departments?.map((dept: { id: string; name: string }) => (
                    <option key={dept.id} value={dept.id}>
                      {dept.name}
                    </option>
                  ))}
                </select>
              </div>
              <div className="space-y-1">
                <EnterpriseDatePicker
                  label="Data de Admissão"
                  value={hireDate}
                  onChange={(v) => setHireDate(v ?? '')}
                />
              </div>
            </div>
            <DialogFooter>
              <Button
                onClick={handleApprove}
                disabled={!departmentId || !hireDate || approveMutation.isPending}
              >
                {approveMutation.isPending ? 'Aprovando...' : 'Confirmar Aprovação'}
              </Button>
            </DialogFooter>
          </DialogContent>
        </Dialog>
      </div>
    </DashboardShell>
  )
}
