'use client'

import { useBuilderStore } from '../stores/form-builder-store'

export function useFieldSelection() {
  const { selectedFieldId, selectField, getSelectedField, sections } = useBuilderStore()

  const selectedField = selectedFieldId ? getSelectedField() : null
  const selectedSection = selectedField
    ? sections.find(s => s.fields.some(f => f.id === selectedFieldId))
    : null

  return {
    selectedFieldId,
    selectedField,
    selectedSectionId: selectedSection?.id ?? null,
    selectedSection,
    selectField,
  }
}
