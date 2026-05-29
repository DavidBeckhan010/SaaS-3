export interface User {
  id: string
  name: string
  email: string
  phone?: string
  avatarUrl?: string
  role?: string
  department?: string
  isActive: boolean
  createdAt: string
}

export interface AuthResponse {
  accessToken: string
  refreshToken: string
  expiresAt: string
  user: UserInfo
  tenant: TenantInfo | null
}

export interface UserInfo {
  id: string
  name: string
  email: string
  role: string
}

export interface TenantInfo {
  id: string
  name: string
  slug: string
}

export interface Role {
  id: string
  name: string
  slug: string
  description?: string
  userCount: number
}

export interface Department {
  id: string
  name: string
  slug: string
  description?: string
  parentId?: string
  managerName?: string
  userCount: number
  children: Department[]
}
