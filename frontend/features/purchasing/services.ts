import { apiClient } from '@/shared/services/api-client'
import type {
  PurchaseRequestListItem, PurchaseRequestDetail,
  AssetListItem, AssetDetail, AssetCategoryListItem,
  InventoryItemListItem, InventoryItemDetail, InventoryMovementListItem,
  PurchasingReport, AssetReport, InventoryReport,
} from './types'

export interface CreatePurchaseRequestData {
  title: string
  description?: string | null
  priority: string
  departmentId: string
  requestedByUserId: string
  justification?: string | null
  neededByDate?: string | null
  items: {
    productName: string
    quantity: number
    unit: string
    estimatedPrice: number
    categoryId?: string | null
    notes?: string | null
  }[]
}

export const purchasingService = {
  getRequests: (params?: { status?: string; departmentId?: string; search?: string }) =>
    apiClient.get<{ value: PurchaseRequestListItem[] }>('/purchasing/requests', { params }),

  getRequestById: (id: string) =>
    apiClient.get<{ value: PurchaseRequestDetail }>(`/purchasing/requests/${id}`),

  createRequest: (data: CreatePurchaseRequestData) =>
    apiClient.post<{ value: { id: string; requestNumber: string } }>('/purchasing/requests', data),

  submitRequest: (id: string) =>
    apiClient.post<{ value: boolean }>(`/purchasing/requests/${id}/submit`),

  approveRequest: (id: string, approverUserId: string, comments?: string) =>
    apiClient.post<{ value: boolean }>(`/purchasing/requests/${id}/approve`, { approverUserId, comments }),

  rejectRequest: (id: string, approverUserId: string, reason: string) =>
    apiClient.post<{ value: boolean }>(`/purchasing/requests/${id}/reject`, { approverUserId, reason }),

  deleteRequest: (id: string) =>
    apiClient.delete<{ value: boolean }>(`/purchasing/requests/${id}`),

  getAssets: (params?: { status?: string; categoryId?: string; search?: string }) =>
    apiClient.get<{ value: AssetListItem[] }>('/purchasing/assets', { params }),

  getAssetById: (id: string) =>
    apiClient.get<{ value: AssetDetail }>(`/purchasing/assets/${id}`),

  createAsset: (data: { name: string; categoryId?: string | null; serialNumber?: string | null; purchaseDate?: string | null; purchaseValue?: number | null; departmentId?: string | null; location?: string | null }) =>
    apiClient.post<{ value: { id: string; assetTag: string } }>('/purchasing/assets', data),

  updateAsset: (id: string, data: { name: string; categoryId?: string | null; serialNumber?: string | null; purchaseDate?: string | null; purchaseValue?: number | null; departmentId?: string | null; location?: string | null }) =>
    apiClient.put<{ value: boolean }>(`/purchasing/assets/${id}`, data),

  assignAsset: (id: string, assignedToUserId: string, departmentId?: string | null) =>
    apiClient.post<{ value: boolean }>(`/purchasing/assets/${id}/assign`, { assignedToUserId, departmentId }),

  returnAsset: (id: string) =>
    apiClient.post<{ value: boolean }>(`/purchasing/assets/${id}/return`),

  deleteAsset: (id: string) =>
    apiClient.delete<{ value: boolean }>(`/purchasing/assets/${id}`),

  getAssetCategories: () =>
    apiClient.get<{ value: AssetCategoryListItem[] }>('/purchasing/asset-categories'),

  createAssetCategory: (data: { name: string; description?: string | null }) =>
    apiClient.post<{ value: { id: string; name: string } }>('/purchasing/asset-categories', data),

  deleteAssetCategory: (id: string) =>
    apiClient.delete<{ value: boolean }>(`/purchasing/asset-categories/${id}`),

  getInventoryItems: (params?: { search?: string }) =>
    apiClient.get<{ value: InventoryItemListItem[] }>('/purchasing/inventory', { params }),

  getInventoryItemById: (id: string) =>
    apiClient.get<{ value: InventoryItemDetail }>(`/purchasing/inventory/${id}`),

  createInventoryItem: (data: { name: string; categoryId?: string | null; minimumStock: number; location?: string | null; unit: string }) =>
    apiClient.post<{ value: { id: string; name: string } }>('/purchasing/inventory', data),

  updateInventoryItem: (id: string, data: { name: string; categoryId?: string | null; minimumStock: number; location?: string | null; unit: string }) =>
    apiClient.put<{ value: boolean }>(`/purchasing/inventory/${id}`, data),

  deleteInventoryItem: (id: string) =>
    apiClient.delete<{ value: boolean }>(`/purchasing/inventory/${id}`),

  getInventoryMovements: (inventoryItemId?: string) =>
    apiClient.get<{ value: InventoryMovementListItem[] }>('/purchasing/inventory/movements', { params: { inventoryItemId } }),

  createInventoryMovement: (data: { inventoryItemId: string; type: string; quantity: number; notes?: string | null }) =>
    apiClient.post<{ value: { id: string } }>('/purchasing/inventory/movements', data),

  getPurchasingReport: () =>
    apiClient.get<{ value: PurchasingReport }>('/purchasing/reports/purchasing'),

  getAssetReport: () =>
    apiClient.get<{ value: AssetReport }>('/purchasing/reports/assets'),

  getInventoryReport: () =>
    apiClient.get<{ value: InventoryReport }>('/purchasing/reports/inventory'),
}
