export interface FormListItem {
  id: string
  name: string
  description: string | null
  module: string | null
  version: number
  status: string
  submissionCount: number
  createdAt: string
  publishedAt: string | null
}

export interface FormFieldItem {
  id: string
  label: string
  placeholder: string | null
  helpText: string | null
  type: string
  required: boolean
  order: number
  options: string | null
  validation: string | null
  config: string | null
  defaultValue: string | null
}

export interface FormSection {
  id: string
  title: string
  description: string | null
  order: number
  fields: FormFieldItem[]
}

export interface FormSchema {
  sections: FormSection[]
}

export function parseSchema(json: string | null | undefined): FormSchema {
  if (!json) return { sections: [] }
  try {
    return JSON.parse(json) as FormSchema
  } catch {
    return { sections: [] }
  }
}

export function flattenFields(schema: FormSchema): FormFieldItem[] {
  return schema.sections.flatMap((s) => s.fields)
}

export function getFieldLabel(schema: FormSchema, fieldId: string): string {
  for (const section of schema.sections) {
    const field = section.fields.find((f) => f.id === fieldId)
    if (field) return field.label
  }
  return fieldId
}

export function fieldLabelsMap(schema: FormSchema): Record<string, string> {
  const map: Record<string, string> = {}
  for (const section of schema.sections) {
    for (const field of section.fields) {
      map[field.id] = field.label
    }
  }
  return map
}

export interface FormDetail {
  id: string
  name: string
  description: string | null
  module: string | null
  version: number
  status: string
  publishedAt: string | null
  requiresAuth: boolean
  schemaJson: string | null
  createdAt: string
}

export interface FormResponse {
  id: string
  name: string
  description: string | null
  module: string | null
  version: number
  status: string
  createdAt: string
}

export const FIELD_TYPES = [
  { value: 'Text', label: 'Texto Curto' },
  { value: 'Textarea', label: 'Texto Longo' },
  { value: 'Number', label: 'Número' },
  { value: 'Email', label: 'E-mail' },
  { value: 'Cpf', label: 'CPF' },
  { value: 'Cnpj', label: 'CNPJ' },
  { value: 'Phone', label: 'Telefone' },
  { value: 'Date', label: 'Data' },
  { value: 'DateTime', label: 'Data e Hora' },
  { value: 'Select', label: 'Seleção Única' },
  { value: 'MultiSelect', label: 'Seleção Múltipla' },
  { value: 'Checkbox', label: 'Checkbox' },
  { value: 'Radio', label: 'Radio' },
  { value: 'File', label: 'Arquivo' },
  { value: 'Image', label: 'Imagem' },
  { value: 'Signature', label: 'Assinatura' },
  { value: 'Rating', label: 'Avaliação (Estrelas)' },
  { value: 'Currency', label: 'Moeda (R$)' },
  { value: 'Pix', label: 'Chave PIX' },
  { value: 'Url', label: 'URL' },
  { value: 'Cep', label: 'CEP' },
] as const

export const FIELD_TYPE_ICONS: Record<string, string> = {
  Text: 'Type',
  Textarea: 'AlignLeft',
  Number: 'Hash',
  Email: 'Mail',
  Cpf: 'FileText',
  Cnpj: 'FileText',
  Phone: 'Phone',
  Date: 'Calendar',
  DateTime: 'Clock',
  Select: 'ChevronDown',
  MultiSelect: 'List',
  Checkbox: 'CheckSquare',
  Radio: 'Circle',
  File: 'Upload',
  Image: 'Image',
  Signature: 'Pen',
  Rating: 'Star',
  Currency: 'DollarSign',
  Pix: 'CreditCard',
  Url: 'Link',
  Cep: 'MapPin',
}
