import type { ReactNode } from 'react'

export interface NavItem {
  label: string
  href: string
  icon?: ReactNode
  permission?: string
  module?: string
}

export interface NavGroup {
  label: string
  icon?: ReactNode
  href?: string
  permission?: string
  module?: string
  children?: NavItem[]
}
