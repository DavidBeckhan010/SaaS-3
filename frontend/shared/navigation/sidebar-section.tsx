'use client'

import { usePathname } from 'next/navigation'
import { ChevronDown } from 'lucide-react'
import { cn } from '@/shared/lib/utils'
import { useSidebarStore } from '@/shared/stores/sidebar-store'
import { SidebarItem } from './sidebar-item'
import type { NavGroup } from './types'

interface SidebarSectionProps {
  group: NavGroup
  collapsed?: boolean
}

export function SidebarSection({ group, collapsed }: SidebarSectionProps) {
  const pathname = usePathname()
  const { expandedSections, toggleSection } = useSidebarStore()
  const isExpanded = expandedSections.includes(group.label)

  const hasChildren = group.children && group.children.length > 0
  const isGroupActive = group.children?.some(
    (child) => pathname === child.href || pathname.startsWith(child.href + '/')
  )

  if (!hasChildren) {
    return (
      <SidebarItem
        item={{ label: group.label, href: group.href!, icon: group.icon, permission: group.permission }}
        collapsed={collapsed}
      />
    )
  }

  return (
    <div>
      <button
        onClick={() => toggleSection(group.label)}
        className={cn(
          'flex w-full items-center gap-2 rounded-md px-3 py-2 text-sm font-medium transition-colors',
          isGroupActive
            ? 'text-primary bg-primary/5'
            : 'text-muted-foreground hover:bg-accent hover:text-accent-foreground',
          collapsed && 'justify-center px-2'
        )}
        title={collapsed ? group.label : undefined}
      >
        {group.icon && <span className="shrink-0">{group.icon}</span>}
        {!collapsed && (
          <>
            <span className="flex-1 text-left">{group.label}</span>
            <ChevronDown
              className={cn(
                'h-4 w-4 shrink-0 transition-transform duration-200',
                isExpanded && 'rotate-180'
              )}
            />
          </>
        )}
      </button>

      {isExpanded && !collapsed && (
        <div className="ml-4 mt-0.5 space-y-0.5 border-l pl-3">
          {group.children!.map((child) => (
            <SidebarItem key={child.href} item={child} />
          ))}
        </div>
      )}
    </div>
  )
}
