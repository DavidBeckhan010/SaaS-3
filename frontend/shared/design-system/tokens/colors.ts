export const colors = {
  primary: {
    50: '#eff6ff',
    100: '#dbeafe',
    200: '#bfdbfe',
    300: '#93c5fd',
    400: '#60a5fa',
    500: '#3b82f6',
    600: '#2563eb',
    700: '#1d4ed8',
    800: '#1e40af',
    900: '#1e3a8a',
  },
} as const

export const statusColors = {
  active: {
    bg: 'bg-emerald-50',
    text: 'text-emerald-700',
    dot: 'bg-emerald-500',
    border: 'border-emerald-200',
  },
  pending: {
    bg: 'bg-amber-50',
    text: 'text-amber-700',
    dot: 'bg-amber-500',
    border: 'border-amber-200',
  },
  inactive: {
    bg: 'bg-gray-50',
    text: 'text-gray-600',
    dot: 'bg-gray-400',
    border: 'border-gray-200',
  },
  blocked: {
    bg: 'bg-red-50',
    text: 'text-red-700',
    dot: 'bg-red-500',
    border: 'border-red-200',
  },
} as const

export const priorityColors = {
  low: {
    bg: 'bg-gray-100',
    text: 'text-gray-600',
  },
  medium: {
    bg: 'bg-blue-100',
    text: 'text-blue-700',
  },
  high: {
    bg: 'bg-amber-100',
    text: 'text-amber-700',
  },
  urgent: {
    bg: 'bg-red-100',
    text: 'text-red-700',
  },
} as const

export const moduleColors: Record<string, { bg: string; text: string }> = {
  rh: { bg: 'bg-pink-100', text: 'text-pink-700' },
  workflow: { bg: 'bg-violet-100', text: 'text-violet-700' },
  forms: { bg: 'bg-violet-100', text: 'text-violet-700' },
  assets: { bg: 'bg-orange-100', text: 'text-orange-700' },
  tasks: { bg: 'bg-indigo-100', text: 'text-indigo-700' },
  admin: { bg: 'bg-gray-100', text: 'text-gray-700' },
  purchasing: { bg: 'bg-teal-100', text: 'text-teal-700' },
  inventory: { bg: 'bg-amber-100', text: 'text-amber-700' },
}
