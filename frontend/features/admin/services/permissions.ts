import { apiClient } from '@/shared/services/api-client'
import type { PermissionItem } from '@/features/admin/types'

export const permissionsService = {
  getAll: async (module?: string) => {
    return apiClient.get<PermissionItem[]>('/permissions', { params: { module } })
  },
}
