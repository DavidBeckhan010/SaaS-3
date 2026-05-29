'use client'

import { useEffect } from 'react'
import { useQuery } from '@tanstack/react-query'
import { DashboardShell } from '@/components/layout/dashboard-shell'
import { PageHeader } from '@/shared/components/page-header'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { notificationsService } from '@/features/notifications/services'
import { useNotificationStore } from '@/features/notifications/store'
import { formatDateTime } from '@/shared/lib/utils'
import { CheckCheck, Info, AlertTriangle, CheckCircle, XCircle } from 'lucide-react'

const typeIcon: Record<string, React.ReactNode> = {
  Info: <Info className="h-4 w-4 text-blue-600" />,
  Success: <CheckCircle className="h-4 w-4 text-emerald-600" />,
  Warning: <AlertTriangle className="h-4 w-4 text-amber-600" />,
  Error: <XCircle className="h-4 w-4 text-red-600" />,
}

const typeLabel: Record<string, string> = {
  Info: 'Informação',
  Success: 'Sucesso',
  Warning: 'Aviso',
  Error: 'Erro',
}

const typeBadge: Record<string, string> = {
  Info: 'bg-blue-100 text-blue-700',
  Success: 'bg-emerald-100 text-emerald-700',
  Warning: 'bg-amber-100 text-amber-700',
  Error: 'bg-red-100 text-red-700',
}

export default function NotificationsPage() {
  const { items, fetch, markAsRead, markAllAsRead } = useNotificationStore()

  useEffect(() => {
    fetch()
  }, [fetch])

  return (
    <DashboardShell>
      <PageHeader
        title="Notificações"
        description="Central de notificações"
        actions={
          <Button variant="outline" size="sm" onClick={markAllAsRead}>
            <CheckCheck className="h-4 w-4 mr-1" />
            Marcar todas como lidas
          </Button>
        }
      />

      <div className="mt-6 space-y-2">
        {items.length === 0 && (
          <div className="flex items-center justify-center py-12 text-sm text-muted-foreground">
            Nenhuma notificação
          </div>
        )}

        {items.map((n) => (
          <div
            key={n.id}
            className={`rounded-lg border p-4 transition-colors ${
              !n.isRead ? 'bg-muted/30 border-primary/20' : ''
            }`}
            onClick={() => !n.isRead && markAsRead(n.id)}
          >
            <div className="flex items-start gap-3">
              <div className="mt-0.5 shrink-0">{typeIcon[n.type] ?? typeIcon.Info}</div>
              <div className="flex-1 min-w-0">
                <div className="flex items-center gap-2">
                  <span className="font-medium text-sm">{n.title}</span>
                  <Badge variant="secondary" className={`text-[10px] ${typeBadge[n.type] ?? ''}`}>
                    {typeLabel[n.type] ?? n.type}
                  </Badge>
                  {!n.isRead && <span className="h-2 w-2 rounded-full bg-primary shrink-0" />}
                </div>
                <p className="text-sm text-muted-foreground mt-1">{n.message}</p>
                <div className="flex items-center gap-2 mt-2">
                  <span className="text-xs text-muted-foreground">{formatDateTime(n.createdAt)}</span>
                  {n.module && <Badge variant="outline" className="text-[10px]">{n.module}</Badge>}
                  {n.isRead && <span className="text-[10px] text-muted-foreground">Lida</span>}
                </div>
              </div>
            </div>
          </div>
        ))}
      </div>
    </DashboardShell>
  )
}
