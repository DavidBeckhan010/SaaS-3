import { apiClient } from '@/shared/services/api-client'
import type { DepartmentHierarchy, DepartmentDetail, CreateDepartmentRequest } from '@/features/admin/types'

export const departmentsService = {
  getAll: async () => {
    return apiClient.get<DepartmentHierarchy[]>('/departments')
  },

  getById: async (id: string) => {
    return apiClient.get<DepartmentDetail>(`/departments/${id}`)
  },

  create: async (data: CreateDepartmentRequest) => {
    return apiClient.post<DepartmentDetail>('/departments', data)
  },

  update: async (id: string, data: CreateDepartmentRequest & { id: string }) => {
    return apiClient.put<DepartmentDetail>(`/departments/${id}`, data)
  },

  delete: async (id: string) => {
    return apiClient.delete(`/departments/${id}`)
  },
}
