import { create } from 'zustand'
import type { NotificationItem } from './types'
import { notificationsService } from './services'

interface NotificationStore {
  items: NotificationItem[]
  unreadCount: number
  loading: boolean
  fetch: () => Promise<void>
  fetchUnreadCount: () => Promise<void>
  addNotification: (notification: NotificationItem) => void
  markAsRead: (id: string) => void
  markAllAsRead: () => void
}

export const useNotificationStore = create<NotificationStore>((set, get) => ({
  items: [],
  unreadCount: 0,
  loading: false,

  fetch: async () => {
    set({ loading: true })
    try {
      const res = await notificationsService.getAll()
      set({ items: res.value ?? [] })
    } finally {
      set({ loading: false })
    }
  },

  fetchUnreadCount: async () => {
    try {
      const res = await notificationsService.getUnreadCount()
      set({ unreadCount: res.value ?? 0 })
    } catch { /* ignore */ }
  },

  addNotification: (notification) => {
    set((state) => ({
      items: [notification, ...state.items],
      unreadCount: state.unreadCount + 1,
    }))
  },

  markAsRead: (id) => {
    set((state) => ({
      items: state.items.map((n) =>
        n.id === id ? { ...n, isRead: true } : n
      ),
      unreadCount: Math.max(0, state.unreadCount - 1),
    }))
    notificationsService.markAsRead(id).catch(() => {})
  },

  markAllAsRead: () => {
    set((state) => ({
      items: state.items.map((n) => ({ ...n, isRead: true })),
      unreadCount: 0,
    }))
    notificationsService.markAllAsRead().catch(() => {})
  },
}))
