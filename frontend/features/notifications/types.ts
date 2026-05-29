export interface NotificationItem {
  id: string
  title: string
  message: string
  type: 'Info' | 'Success' | 'Warning' | 'Error'
  module: string | null
  actionUrl: string | null
  isRead: boolean
  createdAt: string
  readAt: string | null
}

export const NOTIFICATION_TYPE_STYLES: Record<string, string> = {
  Info: 'bg-blue-100 text-blue-700 border-blue-200',
  Success: 'bg-emerald-100 text-emerald-700 border-emerald-200',
  Warning: 'bg-amber-100 text-amber-700 border-amber-200',
  Error: 'bg-red-100 text-red-700 border-red-200',
}

export const NOTIFICATION_ICONS: Record<string, string> = {
  Info: 'info',
  Success: 'check-circle',
  Warning: 'alert-triangle',
  Error: 'x-circle',
}
