import type { Node, Edge } from '@xyflow/react'

export interface WorkflowListItem {
  id: string
  name: string
  description: string | null
  module: string | null
  status: string
  version: number
  nodeCount: number
  executionCount: number
  slaExpectedMinutes: number | null
  slaWarningMinutes: number | null
  createdAt: string
}

export interface NodeItem {
  id: string
  label: string
  type: string
  positionX: number
  positionY: number
  config: string | null
}

export interface EdgeItem {
  id: string
  sourceNodeId: string
  targetNodeId: string
  label: string | null
  condition: string | null
}

export interface WorkflowDetail {
  id: string
  name: string
  description: string | null
  module: string | null
  status: string
  version: number
  nodes: NodeItem[]
  edges: EdgeItem[]
  slaExpectedMinutes: number | null
  slaWarningMinutes: number | null
  createdAt: string
}

export interface WorkflowResponse {
  id: string
  name: string
  description: string | null
  module: string | null
  status: string
  version: number
  nodeCount: number
  slaExpectedMinutes: number | null
  slaWarningMinutes: number | null
  createdAt: string
}

export interface ExecutionItem {
  id: string
  status: string
  startedAt: string | null
  completedAt: string | null
  durationSeconds: number | null
  slaStatus: string | null
  triggeredById: string | null
  triggeredByType: string | null
  logCount: number
  createdAt: string
}

export interface WorkflowAnalytics {
  totalWorkflows: number
  activeWorkflows: number
  totalExecutions: number
  completedExecutions: number
  failedExecutions: number
  avgDurationSeconds: number
  avgSlaCompliancePercent: number | null
  slaBreachedCount: number
  executionTrend: { period: string; count: number }[]
  topWorkflows: {
    id: string
    name: string
    executionCount: number
    avgDurationSeconds: number
    completedCount: number
  }[]
}

export interface WorkflowAnalyticsById {
  totalExecutions: number
  completedExecutions: number
  failedExecutions: number
  pendingExecutions: number
  runningExecutions: number
  avgDurationSeconds: number
  avgSlaCompliancePercent: number | null
  slaBreachedCount: number
  slaExpectedMinutes: number | null
  slaWarningMinutes: number | null
  bestDurationSeconds: number | null
  worstDurationSeconds: number | null
  avgNodeExecutionSeconds: number
  executionTrend: { period: string; count: number }[]
}

export const WORKFLOW_STATUS_OPTIONS = [
  { value: 'Draft', label: 'Rascunho' },
  { value: 'Active', label: 'Ativo' },
  { value: 'Paused', label: 'Pausado' },
  { value: 'Archived', label: 'Arquivado' },
]

export const WORKFLOW_STATUS_VARIANT: Record<string, string> = {
  Draft: 'bg-amber-100 text-amber-700',
  Active: 'bg-emerald-100 text-emerald-700',
  Paused: 'bg-blue-100 text-blue-700',
  Archived: 'bg-gray-100 text-gray-600',
}

export const NODE_TYPE_LABELS: Record<string, string> = {
  Trigger: 'Gatilho',
  Action: 'Ação',
  Condition: 'Condição',
  Finish: 'Fim',
}

export const NODE_TYPE_COLORS: Record<string, string> = {
  Trigger: '#22c55e',
  Action: '#3b82f6',
  Condition: '#f59e0b',
  Finish: '#ef4444',
}

export const EXECUTION_STATUS_VARIANT: Record<string, string> = {
  Pending: 'bg-gray-100 text-gray-600',
  Running: 'bg-blue-100 text-blue-700',
  Completed: 'bg-emerald-100 text-emerald-700',
  Failed: 'bg-red-100 text-red-700',
  Cancelled: 'bg-gray-100 text-gray-600',
}

export const SLA_STATUS_VARIANT: Record<string, string> = {
  Compliant: 'bg-emerald-100 text-emerald-700',
  Warning: 'bg-amber-100 text-amber-700',
  Breached: 'bg-red-100 text-red-700',
}

export function nodeTypeToFlowType(nodeType: string): string {
  const map: Record<string, string> = {
    Trigger: 'trigger',
    Action: 'action',
    Condition: 'condition',
    Finish: 'finish',
  }
  return map[nodeType] ?? 'default'
}

export function createFlowNodes(nodes: NodeItem[]): Node[] {
  return nodes.map((n) => ({
    id: n.id,
    type: nodeTypeToFlowType(n.type),
    position: { x: n.positionX, y: n.positionY },
    data: { label: n.label, type: n.type, config: n.config },
  }))
}

export function createFlowEdges(edges: EdgeItem[]): Edge[] {
  return edges.map((e) => ({
    id: e.id,
    source: e.sourceNodeId,
    target: e.targetNodeId,
    label: e.label ?? undefined,
    type: 'smoothstep',
    animated: true,
  }))
}

export function formatDuration(seconds: number | null | undefined): string {
  if (seconds == null) return '-'
  if (seconds < 60) return `${Math.round(seconds)}s`
  if (seconds < 3600) return `${(seconds / 60).toFixed(1)}min`
  return `${(seconds / 3600).toFixed(2)}h`
}

export function formatPercent(value: number | null | undefined): string {
  if (value == null) return '-'
  return `${value.toFixed(1)}%`
}

