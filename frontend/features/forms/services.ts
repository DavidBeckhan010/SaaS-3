import { apiClient } from '@/shared/services/api-client'
import type { FormListItem, FormDetail, FormResponse } from './types'

export interface CreateFormRequest {
  name: string
  description?: string | null
  module?: string | null
  requiresAuth?: boolean
}

export interface UpdateFormRequest {
  name: string
  description?: string | null
}

export interface SubmissionItem {
  id: string
  submittedBy: string
  status: string
  createdAt: string
  values: Record<string, string>
}

export const formsService = {
  getAll: (module?: string) =>
    apiClient.get<{ value: FormListItem[] }>(`/forms${module ? `?module=${module}` : ''}`),

  getById: (id: string) =>
    apiClient.get<{ value: FormDetail }>(`/forms/${id}`),

  create: (data: CreateFormRequest) =>
    apiClient.post<{ value: FormResponse }>('/forms', data),

  update: (id: string, data: UpdateFormRequest) =>
    apiClient.put<{ value: FormResponse }>(`/forms/${id}`, data),

  delete: (id: string) =>
    apiClient.delete<{ value: boolean }>(`/forms/${id}`),

  publish: (id: string) =>
    apiClient.post<{ value: FormResponse }>(`/forms/${id}/publish`),

  saveSchema: (id: string, schemaJson: string) =>
    apiClient.put<{ value: boolean }>(`/forms/${id}/schema`, { schemaJson }),

  getSubmissions: (formId: string) =>
    apiClient.get<{ value: SubmissionItem[] }>(`/forms/${formId}/submissions`),

  submit: (formId: string, values: Record<string, string>) =>
    apiClient.post<{ value: string }>(`/forms/${formId}/submissions`, { values }),
}
