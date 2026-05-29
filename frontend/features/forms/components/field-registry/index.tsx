'use client'

import { Input } from '@/components/ui/input'
import type { FormFieldItem } from '../../types'

export interface FieldProps {
  field: FormFieldItem
  value: string
  onChange: (value: string) => void
  error: string | undefined
}

type FieldComponent = React.ComponentType<FieldProps>

function TextField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      value={value}
      onChange={(e) => onChange(e.target.value)}
      placeholder={field.placeholder ?? undefined}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function TextareaField({ field, value, onChange, error }: FieldProps) {
  return (
    <textarea
      value={value}
      onChange={(e) => onChange(e.target.value)}
      placeholder={field.placeholder ?? undefined}
      rows={4}
      className={`w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 ${error ? 'border-destructive' : ''}`}
    />
  )
}

function NumberField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      type="number"
      value={value}
      onChange={(e) => onChange(e.target.value)}
      placeholder={field.placeholder ?? undefined}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function EmailField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      type="email"
      value={value}
      onChange={(e) => onChange(e.target.value)}
      placeholder={field.placeholder ?? 'email@exemplo.com'}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function CpfField({ field, value, onChange, error }: FieldProps) {
  const formatCPF = (v: string) => {
    const digits = v.replace(/\D/g, '').slice(0, 11)
    return digits.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4')
  }
  return (
    <Input
      value={formatCPF(value)}
      onChange={(e) => onChange(e.target.value.replace(/\D/g, ''))}
      placeholder="000.000.000-00"
      maxLength={14}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function CnpjField({ field, value, onChange, error }: FieldProps) {
  const formatCNPJ = (v: string) => {
    const digits = v.replace(/\D/g, '').slice(0, 14)
    return digits.replace(/(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})/, '$1.$2.$3/$4-$5')
  }
  return (
    <Input
      value={formatCNPJ(value)}
      onChange={(e) => onChange(e.target.value.replace(/\D/g, ''))}
      placeholder="00.000.000/0000-00"
      maxLength={18}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function PhoneField({ field, value, onChange, error }: FieldProps) {
  const formatPhone = (v: string) => {
    const digits = v.replace(/\D/g, '').slice(0, 11)
    if (digits.length <= 10) {
      return digits.replace(/(\d{2})(\d{4})(\d{4})/, '($1) $2-$3')
    }
    return digits.replace(/(\d{2})(\d{5})(\d{4})/, '($1) $2-$3')
  }
  return (
    <Input
      type="tel"
      value={formatPhone(value)}
      onChange={(e) => onChange(e.target.value.replace(/\D/g, ''))}
      placeholder="(00) 00000-0000"
      maxLength={15}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function DateField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      type="date"
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function DateTimeField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      type="datetime-local"
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function SelectField({ field, value, onChange, error }: FieldProps) {
  const options = field.options?.split(',').map((o) => o.trim()) ?? []
  return (
    <select
      value={value}
      onChange={(e) => onChange(e.target.value)}
      className={`w-full rounded-lg border border-input bg-transparent px-3 py-2 text-sm outline-none focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 ${error ? 'border-destructive' : ''}`}
    >
      <option value="">Selecione...</option>
      {options.map((opt, i) => (
        <option key={i} value={opt}>{opt}</option>
      ))}
    </select>
  )
}

function MultiSelectField({ field, value, onChange, error }: FieldProps) {
  const options = field.options?.split(',').map((o) => o.trim()) ?? []
  const selected = value ? value.split(',') : []

  const toggle = (opt: string) => {
    const next = selected.includes(opt)
      ? selected.filter((v) => v !== opt)
      : [...selected, opt]
    onChange(next.join(','))
  }

  return (
    <div className="space-y-2">
      {options.map((opt, i) => (
        <label key={i} className="flex items-center gap-2 text-sm">
          <input
            type="checkbox"
            checked={selected.includes(opt)}
            onChange={() => toggle(opt)}
            className="accent-primary"
          />
          {opt}
        </label>
      ))}
    </div>
  )
}

function CheckboxField({ field, value, onChange, error }: FieldProps) {
  return (
    <label className="flex items-center gap-2 text-sm">
      <input
        type="checkbox"
        checked={value === 'true'}
        onChange={(e) => onChange(e.target.checked ? 'true' : 'false')}
        className="accent-primary"
      />
      {field.label}
    </label>
  )
}

function RadioField({ field, value, onChange, error }: FieldProps) {
  const options = field.options?.split(',').map((o) => o.trim()) ?? []
  return (
    <div className="space-y-2">
      {options.map((opt, i) => (
        <label key={i} className="flex items-center gap-2 text-sm">
          <input
            type="radio"
            name={field.id}
            value={opt}
            checked={value === opt}
            onChange={(e) => onChange(e.target.value)}
            className="accent-primary"
          />
          {opt}
        </label>
      ))}
    </div>
  )
}

function FileField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      type="file"
      onChange={(e) => onChange(e.target.files?.[0]?.name ?? '')}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function ImageField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      type="file"
      accept="image/*"
      onChange={(e) => onChange(e.target.files?.[0]?.name ?? '')}
      className={error ? 'border-destructive' : ''}
    />
  )
}

function SignatureField({ field, value, onChange, error }: FieldProps) {
  return (
    <div className="border border-input rounded-lg p-4 text-center text-sm text-muted-foreground">
      <canvas className="w-full h-32 border border-dashed rounded" />
      <button
        type="button"
        className="text-xs text-primary mt-2 hover:underline"
        onClick={() => onChange('assinado')}
      >
        {value ? 'Limpar assinatura' : 'Clique para assinar'}
      </button>
    </div>
  )
}

function RatingField({ field, value, onChange, error }: FieldProps) {
  const current = parseInt(value) || 0
  return (
    <div className="flex gap-1">
      {[1, 2, 3, 4, 5].map((star) => (
        <button
          key={star}
          type="button"
          onClick={() => onChange(star === current ? '0' : String(star))}
          className={`h-8 w-8 rounded-full text-lg transition-colors ${
            star <= current ? 'text-amber-400' : 'text-muted-foreground/30'
          } hover:text-amber-300`}
        >
          ★
        </button>
      ))}
    </div>
  )
}

function CurrencyField({ field, value, onChange, error }: FieldProps) {
  const formatCurrency = (v: string) => {
    const num = v.replace(/\D/g, '').padStart(3, '0')
    const intPart = num.slice(0, -2) || '0'
    const decPart = num.slice(-2)
    return `${parseInt(intPart).toLocaleString('pt-BR')},${decPart}`
  }
  return (
    <div className="relative">
      <span className="absolute left-3 top-1/2 -translate-y-1/2 text-sm text-muted-foreground">R$</span>
      <Input
        value={formatCurrency(value)}
        onChange={(e) => onChange(e.target.value.replace(/\D/g, ''))}
        placeholder="0,00"
        className={`pl-9 ${error ? 'border-destructive' : ''}`}
      />
    </div>
  )
}

function PixField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      value={value}
      onChange={(e) => onChange(e.target.value)}
      placeholder="CPF, CNPJ, e-mail, telefone ou chave aleatória"
      className={error ? 'border-destructive' : ''}
    />
  )
}

function UrlField({ field, value, onChange, error }: FieldProps) {
  return (
    <Input
      type="url"
      value={value}
      onChange={(e) => onChange(e.target.value)}
      placeholder="https://..."
      className={error ? 'border-destructive' : ''}
    />
  )
}

function CepField({ field, value, onChange, error }: FieldProps) {
  const formatCEP = (v: string) => {
    const digits = v.replace(/\D/g, '').slice(0, 8)
    return digits.replace(/(\d{5})(\d{3})/, '$1-$2')
  }
  return (
    <Input
      value={formatCEP(value)}
      onChange={(e) => onChange(e.target.value.replace(/\D/g, ''))}
      placeholder="00000-000"
      maxLength={9}
      className={error ? 'border-destructive' : ''}
    />
  )
}

export const fieldRegistry: Record<string, FieldComponent> = {
  Text: TextField,
  Textarea: TextareaField,
  Number: NumberField,
  Email: EmailField,
  Cpf: CpfField,
  Cnpj: CnpjField,
  Phone: PhoneField,
  Date: DateField,
  DateTime: DateTimeField,
  Select: SelectField,
  MultiSelect: MultiSelectField,
  Checkbox: CheckboxField,
  Radio: RadioField,
  File: FileField,
  Image: ImageField,
  Signature: SignatureField,
  Rating: RatingField,
  Currency: CurrencyField,
  Pix: PixField,
  Url: UrlField,
  Cep: CepField,
}

export function validateField(field: FormFieldItem, value: string): string | undefined {
  if (field.required && !value.trim()) {
    return `${field.label} é obrigatório`
  }
  if (!value) return undefined

  switch (field.type) {
    case 'Email':
      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value)) return 'Email inválido'
      break
    case 'Cpf': {
      const cpf = value.replace(/\D/g, '')
      if (cpf.length !== 11) return 'CPF inválido'
      break
    }
    case 'Cnpj': {
      const cnpj = value.replace(/\D/g, '')
      if (cnpj.length !== 14) return 'CNPJ inválido'
      break
    }
    case 'Phone': {
      const phone = value.replace(/\D/g, '')
      if (phone.length < 10 || phone.length > 11) return 'Telefone inválido'
      break
    }
    case 'Cep': {
      const cep = value.replace(/\D/g, '')
      if (cep.length !== 8) return 'CEP inválido'
      break
    }
    case 'Url':
      if (!/^https?:\/\/.+/.test(value)) return 'URL inválida'
      break
    case 'Currency': {
      const num = value.replace(/\D/g, '')
      if (num.length === 0 || parseInt(num) === 0) return 'Valor inválido'
      break
    }
  }
  return undefined
}
