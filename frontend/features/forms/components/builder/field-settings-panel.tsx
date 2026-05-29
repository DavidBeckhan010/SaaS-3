'use client'

import { useBuilderStore } from '../../stores/form-builder-store'
import { FIELD_TYPES } from '../../types'

export function FieldSettingsPanel() {
  const { selectedFieldId, selectedSectionId, updateField, updateSection, sections } = useBuilderStore()

  // Se uma seção está selecionada
  if (selectedSectionId) {
    const section = sections.find((s) => s.id === selectedSectionId)
    if (!section) return null

    return (
      <div className="p-4">
        <h3 className="text-xs font-semibold text-muted-foreground uppercase tracking-wider mb-4">
          Configuração da Seção
        </h3>

        <div className="space-y-4">
          <div>
            <label className="text-xs font-medium">Título</label>
            <input
              type="text"
              value={section.title}
              onChange={(e) => updateSection(section.id, { title: e.target.value })}
              className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
            />
          </div>
          <div>
            <label className="text-xs font-medium">Descrição</label>
            <textarea
              value={section.description ?? ''}
              onChange={(e) => updateSection(section.id, { description: e.target.value || null })}
              className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
              rows={3}
              placeholder="Descrição opcional da seção..."
            />
          </div>
        </div>
      </div>
    )
  }

  // Se um campo está selecionado
  const selectedField = selectedFieldId
    ? sections.flatMap((s) => s.fields).find((f) => f.id === selectedFieldId)
    : null

  if (!selectedField) {
    return (
      <div className="flex items-center justify-center h-full text-sm text-muted-foreground px-4">
        Selecione um campo ou seção para configurar
      </div>
    )
  }

  return (
    <div className="p-4">
      <h3 className="text-xs font-semibold text-muted-foreground uppercase tracking-wider mb-4">
        Configuração do Campo
      </h3>

      <div className="space-y-4">
        {/* Geral */}
        <div>
          <h4 className="text-xs font-semibold mb-3">Geral</h4>
          <div className="space-y-3">
            <div>
              <label className="text-xs font-medium">Rótulo</label>
              <input
                type="text"
                value={selectedField.label}
                onChange={(e) => updateField(selectedField.id, { label: e.target.value })}
                className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
              />
            </div>
            <div>
              <label className="text-xs font-medium">Placeholder</label>
              <input
                type="text"
                value={selectedField.placeholder ?? ''}
                onChange={(e) => updateField(selectedField.id, { placeholder: e.target.value || null })}
                className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
                placeholder="Texto de exemplo..."
              />
            </div>
            <div>
              <label className="text-xs font-medium">Texto de Ajuda</label>
              <input
                type="text"
                value={selectedField.helpText ?? ''}
                onChange={(e) => updateField(selectedField.id, { helpText: e.target.value || null })}
                className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
                placeholder="Dica para o usuário..."
              />
            </div>
            <div className="flex items-center gap-2">
              <input
                type="checkbox"
                id="required"
                checked={selectedField.required}
                onChange={(e) => updateField(selectedField.id, { required: e.target.checked })}
                className="accent-primary"
              />
              <label htmlFor="required" className="text-xs font-medium">Obrigatório</label>
            </div>
            <div>
              <label className="text-xs font-medium">Valor Padrão</label>
              <input
                type="text"
                value={selectedField.defaultValue ?? ''}
                onChange={(e) => updateField(selectedField.id, { defaultValue: e.target.value || null })}
                className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
                placeholder="Valor padrão..."
              />
            </div>
            <div>
              <label className="text-xs font-medium">Nome Interno</label>
              <input
                type="text"
                value={selectedField.internalName ?? ''}
                onChange={(e) => updateField(selectedField.id, { internalName: e.target.value || null })}
                className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
                placeholder="internal_name"
              />
            </div>
          </div>
        </div>

        {/* Tipo */}
        <div>
          <h4 className="text-xs font-semibold mb-3">Tipo</h4>
          <select
            value={selectedField.type}
            onChange={(e) => updateField(selectedField.id, { type: e.target.value })}
            className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
          >
            {FIELD_TYPES.map((ft) => (
              <option key={ft.value} value={ft.value}>{ft.label}</option>
            ))}
          </select>
        </div>

        {/* Opções (para Select/MultiSelect/Radio) */}
        {['Select', 'MultiSelect', 'Radio'].includes(selectedField.type) && (
          <div>
            <h4 className="text-xs font-semibold mb-3">Opções</h4>
            <textarea
              value={selectedField.options ?? ''}
              onChange={(e) => updateField(selectedField.id, { options: e.target.value || null })}
              className="w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus:border-primary"
              rows={4}
              placeholder="Opção 1, Opção 2, Opção 3"
            />
          </div>
        )}

        {/* Lógica (interface apenas) */}
        <div>
          <h4 className="text-xs font-semibold mb-3">Lógica Condicional</h4>
          <p className="text-xs text-muted-foreground">
            Configuração de lógica condicional será disponível em breve.
          </p>
        </div>
      </div>
    </div>
  )
}
