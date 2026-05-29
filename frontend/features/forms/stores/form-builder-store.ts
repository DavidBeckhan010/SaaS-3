import { create } from 'zustand'

function generateId(): string {
  return crypto.randomUUID()
}

export interface Section {
  id: string
  title: string
  description: string | null
  fields: Field[]
  isExpanded: boolean
  order: number
}

export interface Field {
  id: string
  type: string
  label: string
  placeholder: string | null
  helpText: string | null
  required: boolean
  order: number
  options: string | null
  defaultValue: string | null
  internalName: string | null
}

interface FormBuilderState {
  formId: string
  formName: string
  sections: Section[]
  selectedFieldId: string | null
  selectedSectionId: string | null

  // Actions
  setForm: (id: string, name: string, sections: Section[]) => void
  setFormName: (name: string) => void
  setFormFromSchema: (id: string, name: string, schemaJson: string | null) => void

  addSection: () => void
  removeSection: (id: string) => void
  updateSection: (id: string, data: Partial<Section>) => void
  toggleSection: (id: string) => void
  reorderSections: (fromIndex: number, toIndex: number) => void

  addField: (sectionId: string, type: string, label: string) => void
  removeField: (fieldId: string) => void
  updateField: (fieldId: string, data: Partial<Field>) => void
  moveField: (fromSectionId: string, toSectionId: string, fieldId: string, toIndex: number) => void
  reorderFields: (sectionId: string, fromIndex: number, toIndex: number) => void
  duplicateField: (fieldId: string) => void

  selectField: (fieldId: string | null) => void
  selectSection: (sectionId: string | null) => void
  getSelectedField: () => Field | null
  getSection: (id: string) => Section | undefined
  toSchemaJson: () => string
}

export const useBuilderStore = create<FormBuilderState>((set, get) => ({
  formId: '',
  formName: '',
  sections: [],
  selectedFieldId: null,
  selectedSectionId: null,

  setForm: (id, name, sections) => set({ formId: id, formName: name, sections, selectedFieldId: null, selectedSectionId: null }),
  setFormName: (name) => set({ formName: name }),

  setFormFromSchema: (id, name, schemaJson) => {
    if (!schemaJson) {
      set({ formId: id, formName: name, sections: [], selectedFieldId: null, selectedSectionId: null })
      return
    }
    try {
      const parsed = JSON.parse(schemaJson)
      const sections: Section[] = (parsed.sections ?? []).map((s: any, i: number) => ({
        id: s.id || generateId(),
        title: s.title || 'Seção',
        description: s.description || null,
        isExpanded: true,
        order: s.order ?? i,
        fields: (s.fields ?? []).map((f: any, j: number) => ({
          id: f.id || generateId(),
          type: f.type || 'Text',
          label: f.label || 'Novo Campo',
          placeholder: f.placeholder || null,
          helpText: f.helpText || null,
          required: f.required || false,
          order: f.order ?? j,
          options: f.options || null,
          defaultValue: f.defaultValue || null,
          internalName: null,
        })),
      }))
      set({ formId: id, formName: name, sections, selectedFieldId: null, selectedSectionId: null })
    } catch {
      set({ formId: id, formName: name, sections: [], selectedFieldId: null, selectedSectionId: null })
    }
  },

  addSection: () => set((s) => ({
    sections: [...s.sections, {
      id: generateId(),
      title: `Seção ${s.sections.length + 1}`,
      description: null,
      fields: [],
      isExpanded: true,
      order: s.sections.length,
    }],
  })),

  removeSection: (id) => set((s) => ({
    sections: s.sections.filter((sec) => sec.id !== id).map((sec, i) => ({ ...sec, order: i })),
    selectedSectionId: s.selectedSectionId === id ? null : s.selectedSectionId,
  })),

  updateSection: (id, data) => set((s) => ({
    sections: s.sections.map((sec) => sec.id === id ? { ...sec, ...data } : sec),
  })),

  toggleSection: (id) => set((s) => ({
    sections: s.sections.map((sec) => sec.id === id ? { ...sec, isExpanded: !sec.isExpanded } : sec),
  })),

  reorderSections: (fromIndex, toIndex) => set((s) => {
    const items = [...s.sections]
    const [moved] = items.splice(fromIndex, 1)
    items.splice(toIndex, 0, moved)
    return { sections: items.map((item, i) => ({ ...item, order: i })) }
  }),

  addField: (sectionId, type, label) => set((s) => ({
    sections: s.sections.map((sec) => sec.id === sectionId
      ? { ...sec, fields: [...sec.fields, {
          id: generateId(),
          type,
          label,
          placeholder: null,
          helpText: null,
          required: false,
          order: sec.fields.length,
          options: null,
          defaultValue: null,
          internalName: null,
        }] }
      : sec),
  })),

  removeField: (fieldId) => set((s) => ({
    sections: s.sections.map((sec) => ({
      ...sec,
      fields: sec.fields.filter((f) => f.id !== fieldId).map((f, i) => ({ ...f, order: i })),
    })),
    selectedFieldId: s.selectedFieldId === fieldId ? null : s.selectedFieldId,
  })),

  updateField: (fieldId, data) => set((s) => ({
    sections: s.sections.map((sec) => ({
      ...sec,
      fields: sec.fields.map((f) => f.id === fieldId ? { ...f, ...data } : f),
    })),
  })),

  moveField: (fromSectionId, toSectionId, fieldId, toIndex) => set((s) => {
    const sections = s.sections.map((sec) => ({ ...sec, fields: [...sec.fields] }))
    const fromSection = sections.find((sec) => sec.id === fromSectionId)
    const toSection = sections.find((sec) => sec.id === toSectionId)
    if (!fromSection || !toSection) return s

    const fieldIndex = fromSection.fields.findIndex((f) => f.id === fieldId)
    if (fieldIndex === -1) return s

    const [field] = fromSection.fields.splice(fieldIndex, 1)
    toSection.fields.splice(toIndex, 0, field)

    fromSection.fields.forEach((f, i) => f.order = i)
    toSection.fields.forEach((f, i) => f.order = i)

    return { sections }
  }),

  reorderFields: (sectionId, fromIndex, toIndex) => set((s) => {
    const sections = s.sections.map((sec) => {
      if (sec.id !== sectionId) return sec
      const fields = [...sec.fields]
      const [moved] = fields.splice(fromIndex, 1)
      fields.splice(toIndex, 0, moved)
      return { ...sec, fields: fields.map((f, i) => ({ ...f, order: i })) }
    })
    return { sections }
  }),

  duplicateField: (fieldId) => set((s) => {
    const section = s.sections.find((sec) => sec.fields.some((f) => f.id === fieldId))
    if (!section) return s

    const field = section.fields.find((f) => f.id === fieldId)
    if (!field) return s

    const newField: Field = {
      ...field,
      id: crypto.randomUUID(),
      label: `${field.label} (cópia)`,
      order: section.fields.length,
    }

    return {
      sections: s.sections.map((sec) =>
        sec.id === section.id
          ? { ...sec, fields: [...sec.fields, newField] }
          : sec
      ),
    }
  }),

  selectField: (fieldId) => set({ selectedFieldId: fieldId, selectedSectionId: null }),
  selectSection: (sectionId) => set({ selectedSectionId: sectionId, selectedFieldId: null }),

  getSelectedField: () => {
    const { sections, selectedFieldId } = get()
    if (!selectedFieldId) return null
    for (const sec of sections) {
      const field = sec.fields.find((f) => f.id === selectedFieldId)
      if (field) return field
    }
    return null
  },

  getSection: (id) => get().sections.find((sec) => sec.id === id),

  toSchemaJson: () => {
    const { sections } = get()
    const data = {
      sections: sections.map((sec) => ({
        id: sec.id,
        title: sec.title,
        description: sec.description,
        order: sec.order,
        fields: sec.fields.map((f) => ({
          id: f.id,
          type: f.type,
          label: f.label,
          placeholder: f.placeholder,
          helpText: f.helpText,
          required: f.required,
          order: f.order,
          options: f.options,
          validation: null,
          config: null,
          defaultValue: f.defaultValue,
        })),
      })),
    }
    return JSON.stringify(data)
  },
}))
