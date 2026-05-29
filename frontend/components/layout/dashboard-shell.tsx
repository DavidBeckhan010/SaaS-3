'use client'

import { ReactNode } from 'react'
import { Sidebar } from '@/components/layout/sidebar'
import { Header } from '@/components/layout/header'
import { AuthGuard } from '@/components/auth/auth-guard'
import { useSidebarStore } from '@/shared/stores/sidebar-store'
import { cn } from '@/shared/lib/utils'

interface DashboardShellProps {
  children: ReactNode
}

export function DashboardShell({ children }: DashboardShellProps) {
  const { sidebarOpen } = useSidebarStore()

  return (
    <AuthGuard>
      <div className="min-h-screen">
        <Sidebar />
        <div
          className={cn(
            'transition-all duration-300',
            sidebarOpen ? 'ml-64' : 'ml-16'
          )}
        >
          <Header />
          <main className="p-6">{children}</main>
        </div>
      </div>
    </AuthGuard>
  )
}
