'use client'

import { usePathname } from 'next/navigation'
import { cn } from '@/shared/lib/utils'
import { Button } from '@/components/ui/button'
import { ChevronLeft, ChevronRight } from 'lucide-react'
import { useSidebarStore } from '@/shared/stores/sidebar-store'
import { useNotificationStore } from '@/features/notifications/store'
import { navigation } from '@/shared/navigation/sidebar-config'
import { SidebarSection } from '@/shared/navigation/sidebar-section'

export function Sidebar() {
  const pathname = usePathname()
  const { sidebarOpen, toggleSidebar } = useSidebarStore()
  const unreadCount = useNotificationStore((s) => s.unreadCount)

  return (
    <aside
      className={cn(
        'fixed left-0 top-0 z-40 flex h-screen flex-col border-r bg-background transition-all duration-300',
        sidebarOpen ? 'w-64' : 'w-16'
      )}
    >
      <div className="flex h-14 items-center border-b px-4">
        {sidebarOpen ? (
          <span className="text-lg font-bold">SaaS3</span>
        ) : (
          <span className="text-lg font-bold mx-auto">S</span>
        )}
      </div>

      <nav className="flex-1 overflow-y-auto p-2 space-y-1">
        {navigation.map((group) => (
          <SidebarSection key={group.label} group={group} collapsed={!sidebarOpen} />
        ))}
      </nav>

      <div className="border-t p-2">
        <Button
          variant="ghost"
          size="sm"
          className="w-full justify-center"
          onClick={toggleSidebar}
        >
          {sidebarOpen ? <ChevronLeft size={16} /> : <ChevronRight size={16} />}
        </Button>
      </div>
    </aside>
  )
}
