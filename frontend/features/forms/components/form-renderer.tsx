'use client'

import { useState, useCallback, useMemo } from 'react'
import { useMutation } from '@tanstack/react-query'
import { Button } from '@/components/ui/button'
import { formsService } from '../services'
import { fieldRegistry, validateField } from './field-registry'
import { parseSchema, flattenFields } from '../types'
import type { FormDetail, FormFieldItem } from '../types'

interface FormRendererProps {
  form: FormDetail
  onSuccess?: () => void
}

export function FormRenderer({ form, onSuccess }: FormRendererProps) {
  const schema = useMemo(() => parseSchema(form.schemaJson), [form.schemaJson])
  const fields = useMemo(() => flattenFields(schema), [schema])

  const [values, setValues] = useState<Record<string, string>>({})
  const [errors, setErrors] = useState<Record<string, string>>({})

  const submitMutation = useMutation({
    mutationFn: () => formsService.submit(form.id, values),
    onSuccess: () => {
      setValues({})
      setErrors({})
      onSuccess?.()
    },
  })

  const setValue = useCallback((fieldId: string, value: string) => {
    setValues((prev) => ({ ...prev, [fieldId]: value }))
    setErrors((prev) => {
      const next = { ...prev }
      delete next[fieldId]
      return next
    })
  }, [])

  const handleSubmit = useCallback(
    (e: React.FormEvent) => {
      e.preventDefault()
      const newErrors: Record<string, string> = {}
      for (const field of fields) {
        const error = validateField(field, values[field.id] ?? '')
        if (error) newErrors[field.id] = error
      }
      setErrors(newErrors)
      if (Object.keys(newErrors).length === 0) {
        submitMutation.mutate()
      }
    },
    [fields, values, submitMutation]
  )

  const renderField = (field: FormFieldItem) => {
    const Component = fieldRegistry[field.type]
    const error = errors[field.id]

    if (!Component) {
      return (
        <div className="text-sm text-muted-foreground italic">
          Tipo de campo não suportado: {field.type}
        </div>
      )
    }

    return (
      <Component
        field={field}
        value={values[field.id] ?? ''}
        onChange={(v) => setValue(field.id, v)}
        error={error}
      />
    )
  }

  return (
    <form onSubmit={handleSubmit} className="space-y-6">
      {schema.sections.map((section) => (
        <div key={section.id} className="space-y-4">
          {schema.sections.length > 1 && (
            <div>
              <h3 className="text-base font-semibold">{section.title}</h3>
              {section.description && (
                <p className="text-xs text-muted-foreground">{section.description}</p>
              )}
            </div>
          )}
          {section.fields.map((field) => (
            <div key={field.id}>
              <label htmlFor={field.id} className="block text-sm font-medium mb-1">
                {field.label}
                {field.required && <span className="text-destructive ml-1">*</span>}
              </label>
              {field.helpText && (
                <p className="text-xs text-muted-foreground mb-2">{field.helpText}</p>
              )}
              {renderField(field)}
              {errors[field.id] && (
                <p className="text-xs text-destructive mt-1">{errors[field.id]}</p>
              )}
            </div>
          ))}
        </div>
      ))}

      {fields.length === 0 && (
        <div className="text-sm text-muted-foreground italic text-center py-8">
          Este formulário não possui campos configurados.
        </div>
      )}

      {submitMutation.isSuccess && (
        <div className="rounded-lg bg-emerald-50 text-emerald-700 p-4 text-sm">
          Formulário enviado com sucesso!
        </div>
      )}

      {submitMutation.isError && (
        <div className="rounded-lg bg-red-50 text-red-700 p-4 text-sm">
          Erro ao enviar formulário. Tente novamente.
        </div>
      )}

      {fields.length > 0 && (
        <Button type="submit" disabled={submitMutation.isPending} className="w-full">
          {submitMutation.isPending ? 'Enviando...' : 'Enviar'}
        </Button>
      )}
    </form>
  )
}
