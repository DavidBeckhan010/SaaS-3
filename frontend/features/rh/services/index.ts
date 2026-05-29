import { apiClient } from '@/shared/services/api-client'
import type { PaginatedResponse } from '@/shared/types/api'
import type {
  EmployeeListItem,
  EmployeeDetail,
  CreateEmployeeRequest,
  PreRegistrationItem,
  OnboardingTemplateItem,
  BirthdayItem,
  ActivityLogItem,
} from '@/features/rh/types'

export const employeesService = {
  getAll: async (params?: {
    search?: string
    status?: string
    type?: string
    departmentId?: string
    page?: number
    pageSize?: number
  }) => {
    return apiClient.get<PaginatedResponse<EmployeeListItem>>('/employees', { params })
  },

  getById: async (id: string) => {
    return apiClient.get<EmployeeDetail>(`/employees/${id}`)
  },

  create: async (data: CreateEmployeeRequest) => {
    return apiClient.post<EmployeeDetail>('/employees', data)
  },

  update: async (id: string, data: Partial<CreateEmployeeRequest> & { status: string }) => {
    return apiClient.put<EmployeeDetail>(`/employees/${id}`, { ...data, id })
  },

  delete: async (id: string) => {
    return apiClient.delete(`/employees/${id}`)
  },
}

export const preRegistrationService = {
  getAll: async (params?: { status?: string; page?: number; pageSize?: number }) => {
    return apiClient.get<PaginatedResponse<PreRegistrationItem>>('/pre-registration', { params })
  },

  createPublic: async (data: { name: string; email: string; document?: string; phone?: string; data?: string }) => {
    return apiClient.post<PreRegistrationItem>('/pre-registration/public', { ...data, source: 'public' })
  },

  approve: async (id: string, data: { approvedBy: string; employeeType?: string; departmentId?: string; hireDate?: string }) => {
    return apiClient.post<PreRegistrationItem>(`/pre-registration/${id}/approve`, { ...data, id })
  },
}

export const onboardingService = {
  getTemplates: async () => {
    return apiClient.get<OnboardingTemplateItem[]>('/onboarding/templates')
  },

  createTemplate: async (data: { name: string; description?: string; departmentId?: string }) => {
    return apiClient.post<OnboardingTemplateItem>('/onboarding/templates', data)
  },
}

export const birthdaysService = {
  getAll: async (month?: number) => {
    return apiClient.get<BirthdayItem[]>('/birthdays', { params: { month } })
  },
}

export const activityService = {
  getAll: async (params?: { module?: string; page?: number; pageSize?: number }) => {
    return apiClient.get<PaginatedResponse<ActivityLogItem>>('/activity-logs', { params })
  },
}
