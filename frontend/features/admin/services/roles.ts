import { apiClient } from '@/shared/services/api-client'
import type { RoleListItem, RoleDetail, CreateRoleRequest } from '@/features/admin/types'

export const rolesService = {
  getAll: async () => {
    return apiClient.get<RoleListItem[]>('/roles')
  },

  getById: async (id: string) => {
    return apiClient.get<RoleDetail>(`/roles/${id}`)
  },

  create: async (data: CreateRoleRequest) => {
    return apiClient.post<RoleDetail>('/roles', data)
  },

  update: async (id: string, data: CreateRoleRequest & { id: string }) => {
    return apiClient.put<RoleDetail>(`/roles/${id}`, data)
  },

  delete: async (id: string) => {
    return apiClient.delete(`/roles/${id}`)
  },
}
