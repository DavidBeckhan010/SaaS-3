import { create } from 'zustand'
import { persist } from 'zustand/middleware'
import type { AuthResponse, UserInfo, TenantInfo } from '@/shared/types/user'

interface AuthState {
  token: string | null
  refreshToken: string | null
  user: UserInfo | null
  tenant: TenantInfo | null
  isAuthenticated: boolean
  setAuth: (response: AuthResponse) => void
  setUser: (user: UserInfo) => void
  logout: () => void
}

export const useAuthStore = create<AuthState>()(
  persist(
    (set) => ({
      token: null,
      refreshToken: null,
      user: null,
      tenant: null,
      isAuthenticated: false,

      setAuth: (response) =>
        set({
          token: response.accessToken,
          refreshToken: response.refreshToken,
          user: response.user,
          tenant: response.tenant,
          isAuthenticated: true,
        }),

      setUser: (user) => set({ user }),

      logout: () =>
        set({
          token: null,
          refreshToken: null,
          user: null,
          tenant: null,
          isAuthenticated: false,
        }),
    }),
    {
      name: 'saas3-auth',
    }
  )
)
