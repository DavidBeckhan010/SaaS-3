export interface EmployeeListItem {
  id: string
  name: string
  email: string
  document?: string
  phone?: string
  type: string
  status: string
  department?: string
  manager?: string
  hireDate?: string
  createdAt: string
}

export interface EmployeeDetail {
  id: string
  name: string
  email: string
  document?: string
  phone?: string
  birthDate?: string
  type: string
  status: string
  departmentId?: string
  departmentName?: string
  managerId?: string
  managerName?: string
  hireDate?: string
  terminationDate?: string
  createdAt: string
  updatedAt?: string
}

export interface CreateEmployeeRequest {
  name: string
  email: string
  document?: string
  phone?: string
  birthDate?: string
  type: string
  departmentId?: string
  managerId?: string
  hireDate?: string
}

export interface PreRegistrationItem {
  id: string
  name: string
  email: string
  status: string
  source: string
  createdAt: string
}

export interface OnboardingTemplateItem {
  id: string
  name: string
  description?: string
  stepCount: number
  isActive: boolean
}

export interface BirthdayItem {
  id: string
  name: string
  department?: string
  birthDate: string
  daysUntilBirthday: number
}

export interface ActivityLogItem {
  id: string
  userId?: string
  userName?: string
  action: string
  module: string
  entityType: string
  entityId: string
  timestamp: string
}
