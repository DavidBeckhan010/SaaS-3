import { apiClient } from '@/shared/services/api-client'
import type { NotificationItem } from './types'

export const notificationsService = {
  getAll: (unreadOnly?: boolean, take = 20) =>
    apiClient.get<{ value: NotificationItem[] }>(
      `/notifications${unreadOnly ? '?unreadOnly=true' : `?take=${take}`}`
    ),

  getUnreadCount: () =>
    apiClient.get<{ value: number }>('/notifications/unread-count'),

  sendToSelf: (title: string, message: string, type = 'Info', module?: string, actionUrl?: string) =>
    apiClient.post<{ value: string }>('/notifications', { title, message, type, module, actionUrl }),

  markAsRead: (id: string) =>
    apiClient.post<{ value: boolean }>(`/notifications/${id}/read`),

  markAllAsRead: () =>
    apiClient.post<{ value: boolean }>('/notifications/read-all'),
}
