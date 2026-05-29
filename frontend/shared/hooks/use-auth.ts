'use client'

import { useAuthStore } from '@/shared/stores/auth-store'
import { apiClient } from '@/shared/services/api-client'
import type { AuthResponse } from '@/shared/types/user'

export function useAuth() {
  const { user, isAuthenticated, token, setAuth, logout } = useAuthStore()

  const login = async (email: string, password: string) => {
    const response = await apiClient.post<AuthResponse>('/auth/login', { email, password })
    setAuth(response)
    return response
  }

  const register = async (name: string, email: string, password: string) => {
    const response = await apiClient.post<AuthResponse>('/auth/register', { name, email, password })
    setAuth(response)
    return response
  }

  return {
    user,
    isAuthenticated,
    token,
    login,
    register,
    logout,
  }
}
