'use client'

import { createContext, useContext, useEffect, useRef, type ReactNode } from 'react'
import { useAuthStore } from '@/shared/stores/auth-store'
import { startSignalRConnection, stopSignalRConnection, getSignalRConnection } from '@/shared/services/signalr-client'
import { useNotificationStore } from '@/features/notifications/store'

interface SignalRContextType {
  isConnected: boolean
}

const SignalRContext = createContext<SignalRContextType>({ isConnected: false })

export function useSignalR() {
  return useContext(SignalRContext)
}

export function SignalRProvider({ children }: { children: ReactNode }) {
  const isAuthenticated = useAuthStore((state) => state.isAuthenticated)
  const fetchUnreadCount = useNotificationStore((s) => s.fetchUnreadCount)
  const initialised = useRef(false)

  useEffect(() => {
    if (!isAuthenticated) return

    const init = async () => {
      try {
        await startSignalRConnection()
        const conn = getSignalRConnection()

        conn.onreconnected(() => {
          fetchUnreadCount()
        })

        if (!initialised.current) {
          initialised.current = true
          fetchUnreadCount()
        }
      } catch {
        // API offline — silently ignore, connection will retry on reconnect
      }
    }

    init()

    return () => {
      stopSignalRConnection().catch(console.error)
      initialised.current = false
    }
  }, [isAuthenticated, fetchUnreadCount])

  return (
    <SignalRContext.Provider value={{ isConnected: false }}>
      {children}
    </SignalRContext.Provider>
  )
}
