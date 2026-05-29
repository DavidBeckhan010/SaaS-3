'use client'

import { useQuery } from '@tanstack/react-query'
import { Cake } from 'lucide-react'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { apiClient } from '@/shared/services/api-client'
import { formatDate } from '@/shared/lib/utils'

interface BirthdayEmployee {
  id: string
  name: string
  department: string
  birthDate: string
  daysUntilBirthday: number
}

function getDaysBadge(days: number) {
  if (days === 0) return <Badge variant="default">Hoje!</Badge>
  if (days <= 7) return <Badge variant="secondary">{days} dias</Badge>
  return <Badge variant="outline">{days} dias</Badge>
}

export default function BirthdaysPage() {
  const { data: birthdays, isLoading } = useQuery<BirthdayEmployee[]>({
    queryKey: ['birthdays'],
    queryFn: () => apiClient.get('/birthdays'),
  })

  return (
    <DashboardShell>
      <div className="space-y-6">
        <PageHeader
          title="Aniversariantes"
          description="Aniversários do mês"
        />

        {isLoading ? (
          <div className="flex items-center justify-center py-12">
            <p className="text-sm text-muted-foreground">Carregando...</p>
          </div>
        ) : birthdays && birthdays.length > 0 ? (
          <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {birthdays.map((employee) => (
              <Card key={employee.id}>
                <CardHeader>
                  <div className="flex items-center gap-2">
                    <Cake className="h-5 w-5 text-rose-500" />
                    <CardTitle>{employee.name}</CardTitle>
                  </div>
                </CardHeader>
                <CardContent className="space-y-2">
                  <div className="flex items-center justify-between text-sm">
                    <span className="text-muted-foreground">Departamento</span>
                    <span>{employee.department || '-'}</span>
                  </div>
                  <div className="flex items-center justify-between text-sm">
                    <span className="text-muted-foreground">Data de Nascimento</span>
                    <span>{formatDate(employee.birthDate)}</span>
                  </div>
                  <div className="flex items-center justify-between text-sm">
                    <span className="text-muted-foreground">Faltam</span>
                    {getDaysBadge(employee.daysUntilBirthday)}
                  </div>
                </CardContent>
              </Card>
            ))}
          </div>
        ) : (
          <Card>
            <CardContent className="flex flex-col items-center gap-2 py-12 text-center">
              <Cake className="h-8 w-8 text-muted-foreground" />
              <p className="text-sm text-muted-foreground">
                Nenhum aniversariante este mês.
              </p>
            </CardContent>
          </Card>
        )}
      </div>
    </DashboardShell>
  )
}
