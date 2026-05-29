'use client'

import { useEffect, useCallback, useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useRouter } from 'next/navigation'
import { formsService } from '../../services'
import { useBuilderStore } from '../../stores/form-builder-store'
import { useAutosave } from '../../hooks/use-autosave'
import { BuilderHeader } from './builder-header'
import { AddFieldSidebar } from './add-field-sidebar'
import { FormCanvas } from './form-canvas'
import { FieldSettingsPanel } from './field-settings-panel'

interface FormBuilderContainerProps {
  formId: string
}

export function FormBuilderContainer({ formId }: FormBuilderContainerProps) {
  const router = useRouter()
  const queryClient = useQueryClient()
  const { sections, setFormFromSchema, toSchemaJson } = useBuilderStore()
  const [initialized, setInitialized] = useState(false)

  const { data } = useQuery({
    queryKey: ['form', formId],
    queryFn: () => formsService.getById(formId),
  })

  useEffect(() => {
    if (data?.value && !initialized) {
      const form = data.value
      if (form.schemaJson) {
        setFormFromSchema(form.id, form.name, form.schemaJson)
      } else {
        setFormFromSchema(form.id, form.name, null)
      }
      setInitialized(true)
    }
  }, [data, initialized, setFormFromSchema])

  const saveSchema = useCallback(async () => {
    const schemaJson = toSchemaJson()
    await formsService.saveSchema(formId, schemaJson)
    queryClient.invalidateQueries({ queryKey: ['form', formId] })
  }, [formId, toSchemaJson, queryClient])

  const { trigger, saveNow, isSaving, lastSaved, isDirty } = useAutosave(saveSchema)

  useEffect(() => {
    if (initialized && sections.length > 0) {
      trigger()
    }
  }, [sections, initialized, trigger])

  const publishMutation = useMutation({
    mutationFn: () => formsService.publish(formId),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['form', formId] })
      queryClient.invalidateQueries({ queryKey: ['forms'] })
    },
  })

  if (!initialized) {
    return (
      <div className="flex items-center justify-center py-12 text-muted-foreground">
        Carregando editor...
      </div>
    )
  }

  return (
    <div className="flex flex-col h-[calc(100vh-8rem)] -m-6">
      <BuilderHeader
        onSave={saveNow}
        onPublish={() => publishMutation.mutate()}
        isSaving={isSaving}
        lastSaved={lastSaved}
        isDirty={isDirty}
      />
      <div className="flex flex-1 overflow-hidden">
        <aside className="w-60 shrink-0 border-r border-zinc-800 bg-zinc-900/50 overflow-y-auto">
          <AddFieldSidebar />
        </aside>
        <main className="flex-1 overflow-y-auto bg-zinc-900/30">
          <FormCanvas />
        </main>
        <aside className="w-80 shrink-0 border-l border-zinc-800 bg-zinc-900/50 overflow-y-auto">
          <FieldSettingsPanel />
        </aside>
      </div>
    </div>
  )
}
