'use client'

import { useSortable } from '@dnd-kit/sortable'
import { CSS } from '@dnd-kit/utilities'
import {
  SortableContext,
  verticalListSortingStrategy,
} from '@dnd-kit/sortable'
import { GripVertical, ChevronDown, Trash2, Plus, Pencil } from 'lucide-react'
import { cn } from '@/shared/lib/utils'
import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'
import { useBuilderStore, type Section } from '../../stores/form-builder-store'
import { FieldBlock } from './field-block'

interface SectionBlockProps {
  section: Section
}

export function SectionBlock({ section }: SectionBlockProps) {
  const { selectedSectionId, selectSection, toggleSection, removeSection, addField } = useBuilderStore()
  const isSelected = selectedSectionId === section.id

  const {
    attributes,
    listeners,
    setNodeRef,
    transform,
    transition,
    isDragging,
  } = useSortable({ id: section.id, data: { type: 'section' } })

  const style = {
    transform: CSS.Transform.toString(transform),
    transition,
  }

  const fieldIds = section.fields.map((f) => f.id)

  const handleSectionClick = (e: React.MouseEvent) => {
    e.stopPropagation()
    selectSection(section.id)
  }

  return (
    <div
      ref={setNodeRef}
      style={style}
      className={cn(
        'rounded-xl border transition-all',
        isSelected ? 'border-violet-500 ring-2 ring-violet-500/20' : 'border-zinc-700',
        isDragging && 'opacity-50 z-50'
      )}
    >
      <div
        className="flex items-center gap-3 p-3 cursor-pointer hover:bg-zinc-800/50 transition-colors rounded-t-xl"
        onClick={() => toggleSection(section.id)}
      >
        <button
          className="cursor-grab"
          {...attributes}
          {...listeners}
        >
          <GripVertical className="h-4 w-4 text-zinc-500" />
        </button>
        <ChevronDown
          className={cn(
            'h-4 w-4 text-zinc-500 transition-transform shrink-0',
            section.isExpanded && 'rotate-180'
          )}
        />
        <div className="flex-1 min-w-0" onClick={handleSectionClick}>
          <span className="text-sm font-medium text-zinc-100">{section.title}</span>
          {section.description && (
            <p className="text-xs text-zinc-500 truncate">{section.description}</p>
          )}
        </div>
        <Badge variant="secondary" className="text-xs shrink-0 border-zinc-700 text-zinc-400">
          {section.fields.length} campo(s)
        </Badge>
        <Button
          variant="ghost"
          size="icon-sm"
          className="h-6 w-6 shrink-0"
          onClick={(e) => { e.stopPropagation(); selectSection(section.id) }}
        >
          <Pencil className="h-3 w-3 text-zinc-500" />
        </Button>
        <Button
          variant="ghost"
          size="icon-sm"
          className="h-6 w-6 shrink-0"
          onClick={(e) => { e.stopPropagation(); removeSection(section.id) }}
        >
          <Trash2 className="h-3 w-3 text-destructive" />
        </Button>
      </div>

      {section.isExpanded && (
        <div className="border-t border-zinc-700 p-3 space-y-2">
          <SortableContext items={fieldIds} strategy={verticalListSortingStrategy}>
            {section.fields.map((field) => (
              <FieldBlock key={field.id} field={field} sectionId={section.id} />
            ))}
          </SortableContext>

          {section.fields.length === 0 && (
            <div className="text-center py-6 text-xs text-zinc-500 border border-dashed border-zinc-700 rounded-lg">
              Nenhum campo nesta seção
            </div>
          )}

          <Button
            variant="ghost"
            size="sm"
            className="w-full text-xs text-zinc-400 hover:text-zinc-200"
            onClick={() => addField(section.id, 'Text', 'Novo Campo')}
          >
            <Plus className="h-3 w-3 mr-1" />
            Adicionar Campo
          </Button>
        </div>
      )}
    </div>
  )
}
