export interface PurchaseRequestListItem {
  id: string
  requestNumber: string
  title: string
  status: string
  priority: string
  totalEstimatedValue: number
  itemCount: number
  currentApprovalLevel: number
  createdAt: string
}

export interface PurchaseRequestDetail {
  id: string
  requestNumber: string
  title: string
  description: string | null
  requestedByUserId: string
  departmentId: string
  status: string
  priority: string
  totalEstimatedValue: number
  justification: string | null
  neededByDate: string | null
  currentApprovalLevel: number
  rejectedReason: string | null
  completedAt: string | null
  items: PurchaseRequestItem[]
  approvalSteps: PurchaseApprovalStep[]
  createdAt: string
}

export interface PurchaseRequestItem {
  id: string
  productName: string
  quantity: number
  unit: string
  estimatedPrice: number
  categoryId: string | null
  notes: string | null
}

export interface PurchaseApprovalStep {
  id: string
  level: number
  order: number
  approverUserId: string
  status: string
  comments: string | null
  approvedAt: string | null
}

export const REQUEST_STATUS_OPTIONS = [
  { value: 'Draft', label: 'Rascunho' },
  { value: 'PendingApproval', label: 'Pendente Aprovação' },
  { value: 'Approved', label: 'Aprovado' },
  { value: 'Rejected', label: 'Rejeitado' },
  { value: 'InProgress', label: 'Em Andamento' },
  { value: 'Purchased', label: 'Comprado' },
  { value: 'Delivered', label: 'Entregue' },
  { value: 'Cancelled', label: 'Cancelado' },
]

export const REQUEST_STATUS_VARIANT: Record<string, string> = {
  Draft: 'bg-gray-100 text-gray-600',
  PendingApproval: 'bg-amber-100 text-amber-700',
  Approved: 'bg-emerald-100 text-emerald-700',
  Rejected: 'bg-red-100 text-red-700',
  InProgress: 'bg-blue-100 text-blue-700',
  Purchased: 'bg-violet-100 text-violet-700',
  Delivered: 'bg-emerald-100 text-emerald-700',
  Cancelled: 'bg-gray-100 text-gray-600',
}

export const PRIORITY_OPTIONS = [
  { value: 'Low', label: 'Baixa' },
  { value: 'Medium', label: 'Média' },
  { value: 'High', label: 'Alta' },
  { value: 'Urgent', label: 'Urgente' },
]

export const PRIORITY_VARIANT: Record<string, string> = {
  Low: 'bg-gray-100 text-gray-600',
  Medium: 'bg-blue-100 text-blue-700',
  High: 'bg-amber-100 text-amber-700',
  Urgent: 'bg-red-100 text-red-700',
}

export const APPROVAL_STEP_STATUS_VARIANT: Record<string, string> = {
  Pending: 'bg-gray-100 text-gray-600',
  Approved: 'bg-emerald-100 text-emerald-700',
  Rejected: 'bg-red-100 text-red-700',
  Skipped: 'bg-gray-100 text-gray-600',
}

export function formatCurrency(value: number | null | undefined): string {
  if (value == null) return '-'
  return new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' }).format(value)
}

export interface AssetListItem {
  id: string
  assetTag: string
  name: string
  status: string
  categoryName: string | null
  assignedToName: string | null
  location: string | null
  createdAt: string
}

export interface AssetDetail {
  id: string
  assetTag: string
  name: string
  categoryId: string | null
  categoryName: string | null
  serialNumber: string | null
  purchaseDate: string | null
  purchaseValue: number | null
  status: string
  assignedToUserId: string | null
  departmentId: string | null
  location: string | null
  assignedAt: string | null
  returnedAt: string | null
  createdAt: string
}

export interface AssetCategoryListItem {
  id: string
  name: string
  slug: string
  description: string | null
  assetCount: number
  createdAt: string
}

export const ASSET_STATUS_OPTIONS = [
  { value: 'Available', label: 'Disponível' },
  { value: 'Assigned', label: 'Atribuído' },
  { value: 'Maintenance', label: 'Manutenção' },
  { value: 'Retired', label: 'Aposentado' },
]

export const ASSET_STATUS_VARIANT: Record<string, string> = {
  Available: 'bg-emerald-100 text-emerald-700',
  Assigned: 'bg-blue-100 text-blue-700',
  Maintenance: 'bg-amber-100 text-amber-700',
  Retired: 'bg-gray-100 text-gray-600',
}

export interface InventoryItemListItem {
  id: string
  name: string
  quantity: number
  minimumStock: number
  unit: string
  location: string | null
  categoryName: string | null
  isLowStock: boolean
  createdAt: string
}

export interface InventoryItemDetail {
  id: string
  name: string
  categoryId: string | null
  categoryName: string | null
  quantity: number
  minimumStock: number
  unit: string
  location: string | null
  isLowStock: boolean
  createdAt: string
}

export interface InventoryMovementListItem {
  id: string
  inventoryItemId: string
  itemName: string
  type: string
  quantity: number
  previousQuantity: number
  newQuantity: number
  notes: string | null
  createdAt: string
}

export const INVENTORY_MOVEMENT_TYPE_OPTIONS = [
  { value: 'Entry', label: 'Entrada' },
  { value: 'Output', label: 'Saída' },
  { value: 'Transfer', label: 'Transferência' },
  { value: 'Adjustment', label: 'Ajuste' },
]

export const INVENTORY_MOVEMENT_TYPE_VARIANT: Record<string, string> = {
  Entry: 'bg-emerald-100 text-emerald-700',
  Output: 'bg-amber-100 text-amber-700',
  Transfer: 'bg-blue-100 text-blue-700',
  Adjustment: 'bg-violet-100 text-violet-700',
}

export interface PurchasingReport {
  totalRequests: number
  pendingApproval: number
  approved: number
  rejected: number
  inProgress: number
  totalApprovedValue: number
  averageRequestValue: number
  monthlyTrend: { month: string; count: number; value: number }[]
  priorityDistribution: { priority: string; count: number }[]
}

export interface AssetReport {
  totalAssets: number
  available: number
  assigned: number
  inMaintenance: number
  retired: number
  totalValue: number
  averageValue: number
  categoryDistribution: { category: string; count: number; value: number }[]
}

export interface InventoryReport {
  totalItems: number
  lowStockItems: number
  totalQuantity: number
  totalMovements: number
  lowStockItemsList: { name: string; quantity: number; minimumStock: number; unit: string }[]
  movementTypeDistribution: { type: string; count: number; totalQuantity: number }[]
}

export interface ActivityLogItem {
  id: string
  userId: string | null
  userName: string | null
  action: string
  module: string
  entityType: string
  entityId: string
  timestamp: string
}
