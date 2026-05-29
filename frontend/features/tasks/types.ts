export interface TaskListItem {
  id: string
  title: string
  status: string
  priority: string
  dueDate: string | null
  assignedToId: string | null
  assignedToName: string | null
  checklistCount: number
  completedChecklistCount: number
  commentCount: number
  createdAt: string
}

export interface ChecklistItem {
  id: string
  title: string
  isCompleted: boolean
  order: number
}

export interface CommentItem {
  id: string
  content: string
  userId: string
  createdAt: string
}

export interface TaskDetail {
  id: string
  title: string
  description: string | null
  status: string
  priority: string
  dueDate: string | null
  completedAt: string | null
  assignedToId: string | null
  assignedToName: string | null
  createdById: string
  module: string | null
  checklists: ChecklistItem[]
  comments: CommentItem[]
  createdAt: string
  updatedAt: string | null
}

export interface TaskResponse {
  id: string
  title: string
  description: string | null
  status: string
  priority: string
  dueDate: string | null
  assignedToId: string | null
  assignedToName: string | null
  module: string | null
  checklistCount: number
  completedChecklistCount: number
  commentCount: number
  createdAt: string
}

export const STATUS_OPTIONS = [
  { value: 'Pending', label: 'Pendente' },
  { value: 'InProgress', label: 'Em Andamento' },
  { value: 'Completed', label: 'Concluída' },
  { value: 'Cancelled', label: 'Cancelada' },
]

export const PRIORITY_OPTIONS = [
  { value: 'Low', label: 'Baixa' },
  { value: 'Medium', label: 'Média' },
  { value: 'High', label: 'Alta' },
  { value: 'Urgent', label: 'Urgente' },
]

export const STATUS_VARIANT: Record<string, string> = {
  Pending: 'bg-amber-100 text-amber-700',
  InProgress: 'bg-blue-100 text-blue-700',
  Completed: 'bg-emerald-100 text-emerald-700',
  Cancelled: 'bg-gray-100 text-gray-600',
}

export const PRIORITY_VARIANT: Record<string, string> = {
  Low: 'bg-slate-100 text-slate-600',
  Medium: 'bg-blue-100 text-blue-700',
  High: 'bg-orange-100 text-orange-700',
  Urgent: 'bg-red-100 text-red-700',
}
