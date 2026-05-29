import { create } from 'zustand'
import { persist } from 'zustand/middleware'

interface SidebarState {
  sidebarOpen: boolean
  expandedSections: string[]
  toggleSidebar: () => void
  setSidebarOpen: (open: boolean) => void
  toggleSection: (label: string) => void
  isSectionExpanded: (label: string) => boolean
}

export const useSidebarStore = create<SidebarState>()(
  persist(
    (set, get) => ({
      sidebarOpen: true,
      expandedSections: [],

      toggleSidebar: () => set((s) => ({ sidebarOpen: !s.sidebarOpen })),

      setSidebarOpen: (open) => set({ sidebarOpen: open }),

      toggleSection: (label) =>
        set((s) => ({
          expandedSections: s.expandedSections.includes(label)
            ? s.expandedSections.filter((l) => l !== label)
            : [...s.expandedSections, label],
        })),

      isSectionExpanded: (label) => get().expandedSections.includes(label),
    }),
    {
      name: 'saas3-sidebar',
      partialize: (state) => ({
        sidebarOpen: state.sidebarOpen,
        expandedSections: state.expandedSections,
      }),
    }
  )
)
