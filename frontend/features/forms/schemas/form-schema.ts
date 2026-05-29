import { z } from 'zod'

export const fieldSchema = z.object({
  id: z.string().uuid(),
  type: z.string(),
  label: z.string().min(1).max(200),
  placeholder: z.string().max(200).nullable(),
  helpText: z.string().max(500).nullable(),
  required: z.boolean(),
  order: z.number().int().min(0),
  options: z.string().nullable(),
  defaultValue: z.string().nullable(),
  internalName: z.string().max(100).nullable(),
})

export const sectionSchema = z.object({
  id: z.string().uuid(),
  title: z.string().min(1).max(200),
  description: z.string().max(500).nullable(),
  fields: z.array(fieldSchema),
  isExpanded: z.boolean(),
  order: z.number().int().min(0),
})

export const formBuilderSchema = z.object({
  formId: z.string().uuid(),
  sections: z.array(sectionSchema),
})

export type FieldData = z.infer<typeof fieldSchema>
export type SectionData = z.infer<typeof sectionSchema>
