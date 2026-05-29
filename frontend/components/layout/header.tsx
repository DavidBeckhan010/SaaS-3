'use client'

import { useCallback, useEffect, useRef, useState } from 'react'
import Link from 'next/link'
import { Avatar, AvatarFallback } from '@/components/ui/avatar'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { Bell, LogOut, User, CheckCheck, Info, AlertTriangle, CheckCircle, XCircle } from 'lucide-react'
import { useAuthStore } from '@/shared/stores/auth-store'
import { useNotificationStore } from '@/features/notifications/store'
import { getSignalRConnection } from '@/shared/services/signalr-client'
import { formatDateTime } from '@/shared/lib/utils'
import type { NotificationItem } from '@/features/notifications/types'

const typeIcon: Record<string, React.ReactNode> = {
  Info: <Info className="h-3.5 w-3.5 text-blue-600" />,
  Success: <CheckCircle className="h-3.5 w-3.5 text-emerald-600" />,
  Warning: <AlertTriangle className="h-3.5 w-3.5 text-amber-600" />,
  Error: <XCircle className="h-3.5 w-3.5 text-red-600" />,
}

export function Header() {
  const { user, tenant, logout } = useAuthStore()
  const { items, unreadCount, fetch, fetchUnreadCount, markAsRead, markAllAsRead, addNotification } = useNotificationStore()
  const [open, setOpen] = useState(false)
  const initialised = useRef(false)

  const initials = user?.name
    ?.split(' ')
    .map((n) => n[0])
    .join('')
    .toUpperCase()
    .slice(0, 2)

  useEffect(() => {
    if (initialised.current) return
    initialised.current = true
    fetch()
    fetchUnreadCount()
  }, [fetch, fetchUnreadCount])

  useEffect(() => {
    const conn = getSignalRConnection()
    const handler = (notification: NotificationItem) => addNotification(notification)
    conn.on('ReceiveNotification', handler)
    return () => conn.off('ReceiveNotification', handler)
  }, [addNotification])

  const handleMarkAllRead = useCallback(() => {
    markAllAsRead()
  }, [markAllAsRead])

  return (
    <header className="sticky top-0 z-30 flex h-14 items-center gap-4 border-b bg-background px-6">
      <div className="flex-1" />

      {tenant && (
        <span className="text-xs text-muted-foreground mr-2 hidden md:inline">
          {tenant.name}
        </span>
      )}

      <DropdownMenu open={open} onOpenChange={setOpen}>
        <DropdownMenuTrigger className="relative rounded-full p-2 hover:bg-accent outline-none">
          <Bell size={20} />
          {unreadCount > 0 && (
            <span className="absolute right-1 top-1 flex h-4 w-4 items-center justify-center rounded-full bg-destructive text-[10px] text-destructive-foreground">
              {unreadCount > 9 ? '9+' : unreadCount}
            </span>
          )}
        </DropdownMenuTrigger>
        <DropdownMenuContent align="end" className="w-80">
          <div className="flex items-center justify-between px-2 py-1.5">
            <span className="text-sm font-semibold">Notificações</span>
            {unreadCount > 0 && (
              <button
                onClick={handleMarkAllRead}
                className="text-xs text-primary hover:underline"
              >
                <CheckCheck className="h-3 w-3 inline mr-0.5" />
                Marcar todas como lidas
              </button>
            )}
          </div>
          <DropdownMenuSeparator />
          <div className="max-h-72 overflow-y-auto">
            {items.length === 0 && (
              <p className="text-xs text-muted-foreground text-center py-6">
                Nenhuma notificação
              </p>
            )}
            {items.slice(0, 5).map((n) => (
              <DropdownMenuItem
                key={n.id}
                className={`flex flex-col items-start gap-1 px-3 py-2 cursor-pointer ${!n.isRead ? 'bg-muted/50' : ''}`}
                onClick={() => !n.isRead && markAsRead(n.id)}
              >
                <div className="flex items-center gap-2 w-full">
                  <div className="shrink-0">{typeIcon[n.type] ?? typeIcon.Info}</div>
                  <span className="text-sm font-medium flex-1">{n.title}</span>
                  {!n.isRead && <span className="h-2 w-2 rounded-full bg-primary shrink-0" />}
                </div>
                <p className="text-xs text-muted-foreground pl-6 line-clamp-2">{n.message}</p>
                <span className="text-[10px] text-muted-foreground pl-6">{formatDateTime(n.createdAt)}</span>
              </DropdownMenuItem>
            ))}
          </div>
          <DropdownMenuSeparator />
          <Link
            href="/notifications"
            className="block text-center text-xs text-primary py-2 hover:underline"
            onClick={() => setOpen(false)}
          >
            Ver todas as notificações
          </Link>
        </DropdownMenuContent>
      </DropdownMenu>

      <DropdownMenu>
        <DropdownMenuTrigger className="flex items-center gap-2 rounded-lg px-2 py-1 hover:bg-accent outline-none">
          <Avatar className="h-8 w-8">
            <AvatarFallback className="text-xs">{initials ?? 'U'}</AvatarFallback>
          </Avatar>
          <span className="hidden text-sm font-medium md:inline">
            {user?.name ?? 'Usuário'}
          </span>
        </DropdownMenuTrigger>
        <DropdownMenuContent align="end" className="w-56">
          <div className="flex items-center gap-2 px-2 py-1.5">
            <div className="flex flex-col">
              <span className="text-sm font-medium">{user?.name}</span>
              <span className="text-xs text-muted-foreground">{user?.email}</span>
              {tenant && <span className="text-[10px] text-muted-foreground mt-0.5">{tenant.name}</span>}
            </div>
          </div>
          <DropdownMenuSeparator />
          <DropdownMenuItem>
            <User size={16} />
            Perfil
          </DropdownMenuItem>
          <DropdownMenuSeparator />
          <DropdownMenuItem onClick={logout} data-variant="destructive">
            <LogOut size={16} />
            Sair
          </DropdownMenuItem>
        </DropdownMenuContent>
      </DropdownMenu>
    </header>
  )
}
