'use client'

import {
  DndContext,
  closestCenter,
  PointerSensor,
  KeyboardSensor,
  useSensor,
  useSensors,
  type DragEndEvent,
} from '@dnd-kit/core'
import {
  SortableContext,
  verticalListSortingStrategy,
} from '@dnd-kit/sortable'
import { Plus } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { useBuilderStore } from '../../stores/form-builder-store'
import { SectionBlock } from './section-block'

export function FormCanvas() {
  const { sections, addSection, reorderSections, reorderFields, moveField, selectField } = useBuilderStore()

  const sensors = useSensors(
    useSensor(PointerSensor, { activationConstraint: { distance: 5 } }),
    useSensor(KeyboardSensor)
  )

  const sectionIds = sections.map((s) => s.id)

  const handleDragEnd = (event: DragEndEvent) => {
    const { active, over } = event
    if (!over || active.id === over.id) return

    const activeData = active.data.current
    const overData = over.data.current

    if (activeData?.type === 'section' && overData?.type === 'section') {
      const oldIndex = sections.findIndex((s) => s.id === active.id)
      const newIndex = sections.findIndex((s) => s.id === over.id)
      reorderSections(oldIndex, newIndex)
      return
    }

    if (activeData?.type === 'field') {
      const fromSectionId = activeData.sectionId as string
      const toSectionId = overData?.sectionId as string || fromSectionId
      const activeIndex = sections.find((s) => s.id === fromSectionId)?.fields.findIndex((f) => f.id === active.id) ?? 0

      if (fromSectionId === toSectionId) {
        const toIndex = sections.find((s) => s.id === toSectionId)?.fields.findIndex((f) => f.id === over.id) ?? 0
        if (activeIndex !== toIndex) {
          reorderFields(fromSectionId, activeIndex, toIndex)
        }
      } else {
        const toIndex = sections.find((s) => s.id === toSectionId)?.fields.findIndex((f) => f.id === over.id) ?? 0
        moveField(fromSectionId, toSectionId, active.id as string, toIndex)
      }
    }
  }

  return (
    <div className="p-6">
      {sections.length === 0 ? (
        <div className="flex flex-col items-center justify-center py-24 border-2 border-dashed rounded-xl text-muted-foreground">
          <p className="text-sm mb-4">Nenhuma seção criada</p>
          <Button variant="outline" size="sm" onClick={addSection}>
            <Plus className="h-4 w-4 mr-1" />
            Criar Primeira Seção
          </Button>
        </div>
      ) : (
        <DndContext sensors={sensors} collisionDetection={closestCenter} onDragEnd={handleDragEnd}>
          <SortableContext items={sectionIds} strategy={verticalListSortingStrategy}>
            <div className="space-y-4">
              {sections.map((section) => (
                <SectionBlock key={section.id} section={section} />
              ))}
            </div>
          </SortableContext>
          <Button
            variant="outline"
            size="sm"
            className="w-full mt-4"
            onClick={addSection}
          >
            <Plus className="h-4 w-4 mr-1" />
            Adicionar Seção
          </Button>
        </DndContext>
      )}
    </div>
  )
}
