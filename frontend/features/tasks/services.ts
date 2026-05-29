import { apiClient } from '@/shared/services/api-client'
import type { TaskListItem, TaskDetail, TaskResponse, ChecklistItem, CommentItem } from './types'

export interface CreateTaskRequest {
  title: string
  description?: string | null
  priority: string
  assignedToId?: string | null
  dueDate?: string | null
  module?: string | null
}

export interface UpdateTaskRequest {
  title: string
  description?: string | null
  priority: string
  assignedToId?: string | null
  dueDate?: string | null
}

export interface ChecklistInput {
  id: string | null
  title: string
  isCompleted: boolean
  order: number
}

export const tasksService = {
  getAll: (params?: { status?: string; priority?: string; assignedTo?: string; module?: string; search?: string }) =>
    apiClient.get<{ value: TaskListItem[] }>('/tasks', { params }),

  getById: (id: string) =>
    apiClient.get<{ value: TaskDetail }>(`/tasks/${id}`),

  create: (data: CreateTaskRequest) =>
    apiClient.post<{ value: TaskResponse }>('/tasks', data),

  update: (id: string, data: UpdateTaskRequest) =>
    apiClient.put<{ value: TaskResponse }>(`/tasks/${id}`, data),

  changeStatus: (id: string, status: string) =>
    apiClient.patch<{ value: boolean }>(`/tasks/${id}/status`, { status }),

  delete: (id: string) =>
    apiClient.delete<{ value: boolean }>(`/tasks/${id}`),

  addComment: (taskId: string, content: string) =>
    apiClient.post<{ value: CommentItem }>(`/tasks/${taskId}/comments`, { content }),

  saveChecklist: (taskId: string, items: ChecklistInput[]) =>
    apiClient.put<{ value: boolean }>(`/tasks/${taskId}/checklist`, { items }),
}
