'use client'

import {
  LayoutDashboard, Users, Bell, ShoppingCart, Monitor, Package,
  GitBranch, CheckSquare, Settings, UserPlus, Calendar,
} from 'lucide-react'
import type { NavGroup } from './types'

export const navigation: NavGroup[] = [
  {
    label: 'Painel',
    icon: <LayoutDashboard size={20} />,
    href: '/',
  },
  {
    label: 'Notificações',
    icon: <Bell size={20} />,
    href: '/notifications',
    module: 'notifications',
  },
  {
    label: 'RH',
    icon: <Users size={20} />,
    permission: 'rh.view',
    children: [
      { label: 'Colaboradores', href: '/rh/employees', icon: <UserPlus size={16} /> },
      { label: 'Onboarding', href: '/rh/onboarding', icon: <Calendar size={16} /> },
      { label: 'Pré-cadastro', href: '/rh/pre-registration' },
      { label: 'Aniversariantes', href: '/rh/birthdays' },
      { label: 'Formulários', href: '/forms' },
    ],
  },
  {
    label: 'Compras',
    icon: <ShoppingCart size={20} />,
    permission: 'purchasing.view',
    children: [
      { label: 'Solicitações', href: '/purchasing/requests' },
      { label: 'Aprovações', href: '/purchasing/approvals' },
    ],
  },
  {
    label: 'Patrimônio',
    icon: <Monitor size={20} />,
    permission: 'purchasing.assets.view',
    children: [
      { label: 'Ativos', href: '/purchasing/assets' },
      { label: 'Categorias', href: '/purchasing/asset-categories' },
    ],
  },
  {
    label: 'Estoque',
    icon: <Package size={20} />,
    permission: 'purchasing.inventory.view',
    children: [
      { label: 'Itens', href: '/purchasing/inventory' },
      { label: 'Movimentações', href: '/purchasing/inventory/movements' },
    ],
  },
  {
    label: 'Workflows',
    icon: <GitBranch size={20} />,
    permission: 'workflow.view',
    children: [
      { label: 'Fluxos', href: '/workflows' },
      { label: 'Relatórios', href: '/workflows/analytics' },
    ],
  },
  {
    label: 'Tarefas',
    icon: <CheckSquare size={20} />,
    permission: 'tasks.view',
    children: [
      { label: 'Tarefas', href: '/tasks' },
    ],
  },
  {
    label: 'Administração',
    icon: <Settings size={20} />,
    permission: 'admin.view',
    children: [
      { label: 'Usuários', href: '/admin/users' },
      { label: 'Funções', href: '/admin/roles' },
      { label: 'Departamentos', href: '/admin/departments' },
    ],
  },
]
