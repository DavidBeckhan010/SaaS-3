'use client'

import { useQuery } from '@tanstack/react-query'
import { ShoppingCart, Monitor, Package, GitBranch, ClipboardList, CheckSquare, Bell, UserPlus } from 'lucide-react'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Badge } from '@/components/ui/badge'
import { formatDateTime } from '@/shared/lib/utils'
import { apiClient } from '@/shared/services/api-client'
import { useAuthStore } from '@/shared/stores/auth-store'
import type { ActivityLogItem } from '../types'

const moduleConfig: Record<string, { icon: React.ReactNode; color: string; label: string }> = {
  compras: { icon: <ShoppingCart className="h-4 w-4" />, color: 'text-teal-600', label: 'Compras' },
  patrimonio: { icon: <Monitor className="h-4 w-4" />, color: 'text-orange-600', label: 'Patrimônio' },
  estoque: { icon: <Package className="h-4 w-4" />, color: 'text-amber-600', label: 'Estoque' },
  workflow: { icon: <GitBranch className="h-4 w-4" />, color: 'text-violet-600', label: 'Workflows' },
  forms: { icon: <ClipboardList className="h-4 w-4" />, color: 'text-cyan-600', label: 'Formulários' },
  tasks: { icon: <CheckSquare className="h-4 w-4" />, color: 'text-indigo-600', label: 'Tarefas' },
  notifications: { icon: <Bell className="h-4 w-4" />, color: 'text-blue-600', label: 'Notificações' },
  rh: { icon: <UserPlus className="h-4 w-4" />, color: 'text-pink-600', label: 'RH' },
}

interface ActivityFeedProps {
  limit?: number
  showTitle?: boolean
}

export function ActivityFeed({ limit = 10, showTitle = true }: ActivityFeedProps) {
  const isAuthenticated = useAuthStore(s => s.isAuthenticated)

  const { data, isLoading } = useQuery({
    queryKey: ['activity-logs', limit],
    queryFn: () => apiClient.get<{ items: ActivityLogItem[] }>(`/activity-logs?pageSize=${limit}`),
    enabled: isAuthenticated,
  })

  const activities = data?.items ?? []

  return (
    <Card>
      {showTitle && (
        <CardHeader>
          <CardTitle className="text-base">Atividades Recentes</CardTitle>
        </CardHeader>
      )}
      <CardContent>
        {isLoading && (
          <div className="flex items-center justify-center py-6 text-sm text-muted-foreground">
            Carregando...
          </div>
        )}
        {!isLoading && activities.length === 0 && (
          <p className="text-sm text-muted-foreground text-center py-6">
            Nenhuma atividade registrada.
          </p>
        )}
        {!isLoading && activities.length > 0 && (
          <div className="space-y-3">
            {activities.map((activity) => {
              const config = moduleConfig[activity.module] ?? { icon: <Bell className="h-4 w-4" />, color: 'text-gray-600', label: activity.module }
              return (
                <div key={activity.id} className="flex items-start gap-3 text-sm">
                  <div className={`mt-0.5 ${config.color}`}>
                    {config.icon}
                  </div>
                  <div className="flex-1">
                    <span className="font-medium">{activity.userName ?? 'Sistema'}</span>{' '}
                    <span className="text-muted-foreground">{activity.action}</span>
                  </div>
                  <span className="text-xs text-muted-foreground whitespace-nowrap">
                    {formatDateTime(activity.timestamp)}
                  </span>
                </div>
              )
            })}
          </div>
        )}
      </CardContent>
    </Card>
  )
}
