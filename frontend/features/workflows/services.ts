import { apiClient } from '@/shared/services/api-client'
import type {
  WorkflowListItem, WorkflowDetail, WorkflowResponse, ExecutionItem,
  WorkflowAnalytics, WorkflowAnalyticsById,
} from './types'

export interface CreateWorkflowRequest {
  name: string
  description?: string | null
  module?: string | null
  slaExpectedMinutes?: number | null
  slaWarningMinutes?: number | null
}

export interface UpdateWorkflowRequest {
  name: string
  description?: string | null
  slaExpectedMinutes?: number | null
  slaWarningMinutes?: number | null
}

export interface DiagramNodeInput {
  id: string | null
  label: string
  type: string
  positionX: number
  positionY: number
  config: string | null
}

export interface DiagramEdgeInput {
  id: string | null
  sourceNodeId: string
  targetNodeId: string
  label: string | null
  condition: string | null
}

export const workflowsService = {
  getAll: (module?: string) =>
    apiClient.get<{ value: WorkflowListItem[] }>(`/workflows${module ? `?module=${module}` : ''}`),

  getById: (id: string) =>
    apiClient.get<{ value: WorkflowDetail }>(`/workflows/${id}`),

  create: (data: CreateWorkflowRequest) =>
    apiClient.post<{ value: WorkflowResponse }>('/workflows', {
      ...data,
      slaExpectedMinutes: data.slaExpectedMinutes ?? null,
      slaWarningMinutes: data.slaWarningMinutes ?? null,
    }),

  update: (id: string, data: UpdateWorkflowRequest) =>
    apiClient.put<{ value: WorkflowResponse }>(`/workflows/${id}`, {
      ...data,
      slaExpectedMinutes: data.slaExpectedMinutes ?? null,
      slaWarningMinutes: data.slaWarningMinutes ?? null,
    }),

  changeStatus: (id: string, status: string) =>
    apiClient.patch<{ value: boolean }>(`/workflows/${id}/status`, { status }),

  delete: (id: string) =>
    apiClient.delete<{ value: boolean }>(`/workflows/${id}`),

  saveDiagram: (id: string, nodes: DiagramNodeInput[], edges: DiagramEdgeInput[]) =>
    apiClient.put<{ value: boolean }>(`/workflows/${id}/diagram`, { nodes, edges }),

  trigger: (id: string, triggeredById?: string) =>
    apiClient.post<{ value: string }>(`/workflows/${id}/trigger`, { triggeredById }),

  getExecutions: (id: string) =>
    apiClient.get<{ value: ExecutionItem[] }>(`/workflows/${id}/executions`),

  getAnalytics: (module?: string) =>
    apiClient.get<{ value: WorkflowAnalytics }>(`/workflows/analytics${module ? `?module=${module}` : ''}`),

  getAnalyticsById: (id: string) =>
    apiClient.get<{ value: WorkflowAnalyticsById }>(`/workflows/${id}/analytics`),
}
