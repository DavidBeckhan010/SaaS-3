'use client'

import { type ReactNode } from 'react'
import { ThemeProvider } from '@/app/providers/theme-provider'
import { QueryProvider } from '@/app/providers/query-provider'
import { SignalRProvider } from '@/app/providers/signalr-provider'
import { Toaster } from '@/components/ui/sonner'

interface ProvidersProps {
  children: ReactNode
}

export function Providers({ children }: ProvidersProps) {
  return (
    <ThemeProvider>
      <QueryProvider>
        <SignalRProvider>
          {children}
          <Toaster richColors position="top-right" />
        </SignalRProvider>
      </QueryProvider>
    </ThemeProvider>
  )
}
