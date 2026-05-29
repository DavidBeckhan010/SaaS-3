'use client'

import { DashboardShell } from '@/components/layout/dashboard-shell'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Users, UserPlus, Clock, Activity } from 'lucide-react'
import { ActivityFeed } from '@/features/purchasing/components/activity-feed'

const stats = [
  { title: 'Total Colaboradores', value: '0', icon: Users },
  { title: 'Pré-cadastros', value: '0', icon: UserPlus },
  { title: 'Onboarding Pendente', value: '0', icon: Clock },
  { title: 'Ativos Hoje', value: '0', icon: Activity },
]

export default function DashboardPage() {
  return (
    <DashboardShell>
      <div className="space-y-6">
        <div>
          <h1 className="text-2xl font-semibold tracking-tight">Painel</h1>
          <p className="text-sm text-muted-foreground">
            Bem-vindo ao SaaS3 — Plataforma Corporativa Modular
          </p>
        </div>

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-4">
          {stats.map((stat) => (
            <Card key={stat.title}>
              <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
                <CardTitle className="text-sm font-medium">
                  {stat.title}
                </CardTitle>
                <stat.icon className="h-4 w-4 text-muted-foreground" />
              </CardHeader>
              <CardContent>
                <div className="text-2xl font-bold">{stat.value}</div>
              </CardContent>
            </Card>
          ))}
        </div>

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          <div className="col-span-2">
            <ActivityFeed limit={15} />
          </div>
          <Card>
            <CardHeader>
              <CardTitle className="text-base">Aniversariantes</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">
                Nenhum aniversariante este mês.
              </p>
            </CardContent>
          </Card>
        </div>
      </div>
    </DashboardShell>
  )
}
