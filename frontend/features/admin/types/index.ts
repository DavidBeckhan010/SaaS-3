export interface UserListItem {
  id: string
  name: string
  email: string
  phone?: string
  department?: string
  role?: string
  isActive: boolean
  createdAt: string
}

export interface UserDetail {
  id: string
  name: string
  email: string
  phone?: string
  avatarUrl?: string
  departmentId?: string
  departmentName?: string
  roleId?: string
  roleName?: string
  isActive: boolean
  createdAt: string
  updatedAt?: string
}

export interface CreateUserRequest {
  name: string
  email: string
  password: string
  phone?: string
  departmentId?: string
  roleId?: string
}

export interface UpdateUserRequest {
  id: string
  name: string
  phone?: string
  departmentId?: string
  roleId?: string
  isActive: boolean
}

export interface RoleListItem {
  id: string
  name: string
  slug: string
  description?: string
  userCount: number
}

export interface RoleDetail {
  id: string
  name: string
  slug: string
  description?: string
  isSystem: boolean
  userCount: number
  permissions: string[]
}

export interface CreateRoleRequest {
  name: string
  description?: string
}

export interface DepartmentHierarchy {
  id: string
  name: string
  slug: string
  description?: string
  parentId?: string
  managerName?: string
  userCount: number
  children: DepartmentHierarchy[]
}

export interface DepartmentDetail {
  id: string
  name: string
  slug: string
  description?: string
  parentId?: string
  parentName?: string
  managerId?: string
  managerName?: string
  userCount: number
  childrenCount: number
}

export interface CreateDepartmentRequest {
  name: string
  description?: string
  parentId?: string
  managerId?: string
}

export interface PermissionItem {
  module: string
  name: string
  slug: string
  description: string
}
