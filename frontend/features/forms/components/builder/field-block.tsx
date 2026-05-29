'use client'

import { useSortable } from '@dnd-kit/sortable'
import { CSS } from '@dnd-kit/utilities'
import { GripVertical, Copy, Trash2 } from 'lucide-react'
import { cn } from '@/shared/lib/utils'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { useBuilderStore, type Field } from '../../stores/form-builder-store'
import { FIELD_TYPES } from '../../types'

interface FieldBlockProps {
  field: Field
  sectionId: string
}

export function FieldBlock({ field, sectionId }: FieldBlockProps) {
  const { selectedFieldId, selectField, removeField, duplicateField, selectedSectionId, selectSection } = useBuilderStore()
  const isSelected = selectedFieldId === field.id

  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ id: field.id, data: { type: 'field', sectionId } })

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
  }

  const typeLabel = FIELD_TYPES.find((f) => f.value === field.type)?.label ?? field.type

  const handleClick = (e: React.MouseEvent) => {
    e.stopPropagation()
    selectSection(null)
    selectField(field.id)
  }

  return (
    <div
      ref={setNodeRef}
      style={style}
      className={cn(
        'group relative rounded-lg border p-3 transition-all cursor-pointer',
        isSelected
          ? 'border-violet-500 ring-2 ring-violet-500/20 bg-violet-500/5'
          : 'border-zinc-700 hover:border-zinc-600 bg-zinc-900/50',
        isDragging && 'opacity-50 z-50'
      )}
      onClick={handleClick}
    >
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-2 min-w-0">
          <button
            className="cursor-grab opacity-0 group-hover:opacity-100 transition-opacity"
            {...attributes}
            {...listeners}
          >
            <GripVertical className="h-3.5 w-3.5 text-zinc-500" />
          </button>
          <span className="text-sm font-medium text-zinc-100 truncate">{field.label || 'Novo Campo'}</span>
          {field.required && <span className="text-red-400 text-xs">*</span>}
          <Badge variant="outline" className="text-[10px] shrink-0 border-zinc-700 text-zinc-400">
            {typeLabel}
          </Badge>
        </div>
        <div className="flex items-center gap-0.5 opacity-0 group-hover:opacity-100 transition-opacity shrink-0">
          <Button
            variant="ghost"
            size="icon-sm"
            className="h-6 w-6"
            onClick={(e) => { e.stopPropagation(); duplicateField(field.id) }}
          >
            <Copy className="h-3 w-3" />
          </Button>
          <Button
            variant="ghost"
            size="icon-sm"
            className="h-6 w-6 text-destructive hover:text-destructive"
            onClick={(e) => { e.stopPropagation(); removeField(field.id) }}
          >
            <Trash2 className="h-3 w-3" />
          </Button>
        </div>
      </div>
      <div className="mt-2 ml-6 rounded border border-dashed border-zinc-700 bg-zinc-800/50 px-3 py-1.5 text-xs text-zinc-500">
        {field.placeholder || `Preview do campo ${field.label}`}
      </div>
    </div>
  )
}
