'use client'

import { useState, useEffect } from 'react'
import { useQuery, useQueryClient } from '@tanstack/react-query'
import { Search, Plus, Trash2 } from 'lucide-react'
import { toast } from 'sonner'

import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { DataTable, type Column } from '@/shared/components/data-table'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Badge } from '@/components/ui/badge'
import { UserDialog } from '@/features/admin/components/user-dialog'
import { usersService } from '@/features/admin/services/users'
import type { UserListItem, UserDetail } from '@/features/admin/types'
import { formatDate } from '@/shared/lib/utils'

export default function UsersPage() {
  const queryClient = useQueryClient()
  const [search, setSearch] = useState('')
  const [debouncedSearch, setDebouncedSearch] = useState('')
  const [page, setPage] = useState(1)
  const [dialogOpen, setDialogOpen] = useState(false)
  const [selectedUser, setSelectedUser] = useState<UserDetail | undefined>(undefined)

  useEffect(() => {
    const timer = setTimeout(() => {
      setDebouncedSearch(search)
      setPage(1)
    }, 500)
    return () => clearTimeout(timer)
  }, [search])

  const { data, isLoading } = useQuery({
    queryKey: ['users', { search: debouncedSearch, page }],
    queryFn: () => usersService.getAll({ search: debouncedSearch, page }),
  })

  const handleRowClick = async (item: UserListItem) => {
    try {
      const user = await usersService.getById(item.id)
      setSelectedUser(user)
      setDialogOpen(true)
    } catch {
      toast.error('Erro ao carregar dados do usuário')
    }
  }

  const handleDelete = async (item: UserListItem) => {
    if (!window.confirm(`Tem certeza que deseja excluir ${item.name}?`)) return
    try {
      await usersService.delete(item.id)
      toast.success('Usuário excluído com sucesso')
      queryClient.invalidateQueries({ queryKey: ['users'] })
    } catch {
      toast.error('Erro ao excluir usuário')
    }
  }

  const columns: Column<UserListItem>[] = [
    { key: 'name', header: 'Nome' },
    { key: 'email', header: 'E-mail' },
    {
      key: 'department',
      header: 'Departamento',
      render: (item) => item.department ?? '-',
    },
    {
      key: 'role',
      header: 'Perfil',
      render: (item) => item.role ?? '-',
    },
    {
      key: 'isActive',
      header: 'Status',
      render: (item) => (
        <Badge variant={item.isActive ? 'default' : 'secondary'}>
          {item.isActive ? 'Ativo' : 'Inativo'}
        </Badge>
      ),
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
        <div className="flex items-center gap-1" onClick={(e) => e.stopPropagation()}>
          <Button
            variant="ghost"
            size="icon-sm"
            onClick={() => handleDelete(item)}
          >
            <Trash2 className="h-4 w-4" />
          </Button>
        </div>
      ),
    },
  ]

  return (
    <DashboardShell>
      <div className="space-y-6">
        <PageHeader
          title="Usuários"
          actions={
            <Button
              onClick={() => {
                setSelectedUser(undefined)
                setDialogOpen(true)
              }}
            >
              <Plus className="h-4 w-4" />
              Novo Usuário
            </Button>
          }
        />

        <div className="relative w-full max-w-sm">
          <Search className="absolute left-2.5 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
          <Input
            placeholder="Buscar usuários..."
            className="pl-8"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
        </div>

        <DataTable
          columns={columns}
          data={data?.items ?? []}
          loading={isLoading}
          page={data?.page}
          totalPages={data?.totalPages}
          onPageChange={setPage}
          onRowClick={handleRowClick}
        />
      </div>

      <UserDialog
        open={dialogOpen}
        onOpenChange={(open) => {
          setDialogOpen(open)
          if (!open) setSelectedUser(undefined)
        }}
        user={selectedUser}
      />
    </DashboardShell>
  )
}
