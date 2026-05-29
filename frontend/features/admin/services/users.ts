import { apiClient } from '@/shared/services/api-client'
import type { PaginatedResponse } from '@/shared/types/api'
import type {
  UserListItem,
  UserDetail,
  CreateUserRequest,
  UpdateUserRequest,
} from '@/features/admin/types'

export const usersService = {
  getAll: async (params?: {
    search?: string
    departmentId?: string
    isActive?: boolean
    page?: number
    pageSize?: number
  }) => {
    return apiClient.get<PaginatedResponse<UserListItem>>('/users', { params })
  },

  getById: async (id: string) => {
    return apiClient.get<UserDetail>(`/users/${id}`)
  },

  create: async (data: CreateUserRequest) => {
    return apiClient.post<UserDetail>('/users', data)
  },

  update: async (id: string, data: UpdateUserRequest) => {
    return apiClient.put<UserDetail>(`/users/${id}`, data)
  },

  delete: async (id: string) => {
    return apiClient.delete(`/users/${id}`)
  },
}
