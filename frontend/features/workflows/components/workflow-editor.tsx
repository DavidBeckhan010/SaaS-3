import {
  ReactFlow,
  Background,
  Controls,
  MiniMap,
  type Node,
  type Edge,
  type NodeTypes,
  type Connection,
  addEdge,
  useNodesState,
  useEdgesState,
  MarkerType,
} from '@xyflow/react'
import '@xyflow/react/dist/style.css'
import { useCallback, useMemo } from 'react'
import { useMutation, useQueryClient } from '@tanstack/react-query'
import { Button } from '@/components/ui/button'
import { Badge } from '@/components/ui/badge'
import { workflowsService } from '../services'
import { NODE_TYPE_LABELS, NODE_TYPE_COLORS } from '../types'
import type { WorkflowDetail, NodeItem, EdgeItem } from '../types'

function WorkflowNode({ data }: { data: { label: string; type: string; config?: string } }) {
  const color = NODE_TYPE_COLORS[data.type] ?? '#6366f1'
  return (
    <div
      className="rounded-lg border-2 bg-white px-4 py-2 shadow-sm text-sm min-w-[120px]"
      style={{ borderColor: color }}
    >
      <Badge className="text-[10px] mb-1" style={{ backgroundColor: color, color: '#fff' }}>
        {NODE_TYPE_LABELS[data.type] ?? data.type}
      </Badge>
      <div className="font-medium text-xs">{data.label}</div>
    </div>
  )
}

const nodeTypes: NodeTypes = {
  trigger: WorkflowNode,
  action: WorkflowNode,
  condition: WorkflowNode,
  finish: WorkflowNode,
}

interface WorkflowEditorProps {
  workflow: WorkflowDetail
}

export function WorkflowEditor({ workflow }: WorkflowEditorProps) {
  const queryClient = useQueryClient()

  const initialNodes: Node[] = useMemo(
    () =>
      workflow.nodes.map((n) => ({
        id: n.id,
        type: n.type.toLowerCase(),
        position: { x: n.positionX, y: n.positionY },
        data: { label: n.label, type: n.type, config: n.config },
      })),
    [workflow.nodes]
  )

  const initialEdges: Edge[] = useMemo(
    () =>
      workflow.edges.map((e) => ({
        id: e.id,
        source: e.sourceNodeId,
        target: e.targetNodeId,
        label: e.label ?? undefined,
        type: 'smoothstep',
        animated: true,
        markerEnd: { type: MarkerType.ArrowClosed },
      })),
    [workflow.edges]
  )

  const [nodes, setNodes, onNodesChange] = useNodesState(initialNodes)
  const [edges, setEdges, onEdgesChange] = useEdgesState(initialEdges)

  const onConnect = useCallback(
    (connection: Connection) => {
      const newEdge: Edge = {
        id: `edge_${Date.now()}`,
        ...connection,
        type: 'smoothstep',
        animated: true,
        markerEnd: { type: MarkerType.ArrowClosed },
      }
      setEdges((eds) => addEdge(newEdge, eds))
    },
    [setEdges]
  )

  const saveMutation = useMutation({
    mutationFn: () => {
      const diagramNodes: DiagramNodeInput[] = nodes.map((n) => ({
        id: n.id.startsWith('new_') ? null : n.id,
        label: n.data.label as string,
        type: (n.data.type as string) ?? 'Action',
        positionX: n.position.x,
        positionY: n.position.y,
        config: (n.data.config as string) ?? null,
      }))

      const diagramEdges: DiagramEdgeInput[] = edges.map((e) => ({
        id: e.id.startsWith('edge_') ? null : e.id,
        sourceNodeId: e.source,
        targetNodeId: e.target,
        label: typeof e.label === 'string' ? e.label : null,
        condition: null,
      }))

      return workflowsService.saveDiagram(workflow.id, diagramNodes, diagramEdges)
    },
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['workflow', workflow.id] }),
  })

  const addNode = (type: string) => {
    const newId = `new_${Date.now()}`
    const newNode: Node = {
      id: newId,
      type: type.toLowerCase(),
      position: { x: 100 + nodes.length * 50, y: 100 + nodes.length * 30 },
      data: { label: `Novo ${NODE_TYPE_LABELS[type] ?? type}`, type },
    }
    setNodes((nds) => [...nds, newNode])
  }

  return (
    <div className="flex gap-4">
      <div className="w-48 shrink-0 space-y-2">
        <h3 className="text-sm font-semibold text-muted-foreground uppercase tracking-wider">
          Adicionar Nó
        </h3>
        {Object.entries(NODE_TYPE_LABELS).map(([type, label]) => (
          <Button
            key={type}
            variant="outline"
            size="sm"
            className="w-full justify-start text-xs"
            style={{ borderLeftColor: NODE_TYPE_COLORS[type], borderLeftWidth: 3 }}
            onClick={() => addNode(type)}
          >
            + {label}
          </Button>
        ))}
        <div className="pt-4">
          <Button
            size="sm"
            className="w-full"
            onClick={() => saveMutation.mutate()}
            disabled={saveMutation.isPending}
          >
            Salvar Diagrama
          </Button>
        </div>
      </div>

      <div className="flex-1 h-[600px] rounded-lg border">
        <ReactFlow
          nodes={nodes}
          edges={edges}
          onNodesChange={onNodesChange}
          onEdgesChange={onEdgesChange}
          onConnect={onConnect}
          nodeTypes={nodeTypes}
          fitView
        >
          <Background />
          <Controls />
          <MiniMap />
        </ReactFlow>
      </div>
    </div>
  )
}

// Local type for the diagram inputs
interface DiagramNodeInput {
  id: string | null
  label: string
  type: string
  positionX: number
  positionY: number
  config: string | null
}

interface DiagramEdgeInput {
  id: string | null
  sourceNodeId: string
  targetNodeId: string
  label: string | null
  condition: string | null
}
