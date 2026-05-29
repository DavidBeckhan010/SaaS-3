'use client'

import { HubConnectionBuilder, type HubConnection, LogLevel } from '@microsoft/signalr'
import { useAuthStore } from '@/shared/stores/auth-store'

const BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5000'

let connection: HubConnection | null = null

export function getSignalRConnection(): HubConnection {
  if (connection) return connection

  connection = new HubConnectionBuilder()
    .withUrl(`${BASE_URL}/hubs/notifications`, {
      accessTokenFactory: () => useAuthStore.getState().token ?? '',
    })
    .withAutomaticReconnect()
    .configureLogging(LogLevel.None)
    .build()

  return connection
}

export async function startSignalRConnection(): Promise<void> {
  const conn = getSignalRConnection()
  if (conn.state === 'Disconnected') {
    await conn.start()
  }
}

export async function stopSignalRConnection(): Promise<void> {
  if (connection) {
    await connection.stop()
    connection = null
  }
}
