'use client'

import { useState } from 'react'
import {
  Type, AlignLeft, Mail, Phone, Calendar, Clock, MapPin, Link,
  ChevronDown, List, CheckSquare, Circle, Upload, Image,
  Hash, Star, DollarSign, CreditCard, Pen, Search, ChevronRight,
} from 'lucide-react'
import { useBuilderStore } from '../../stores/form-builder-store'

interface FieldOption {
  value: string
  label: string
  icon: React.ReactNode
  color: string
}

interface FieldCategory {
  label: string
  fields: FieldOption[]
}

const categories: FieldCategory[] = [
  {
    label: 'Texto',
    fields: [
      { value: 'Text', label: 'Texto Curto', icon: <Type className="h-4 w-4" />, color: 'text-blue-400' },
      { value: 'Textarea', label: 'Texto Longo', icon: <AlignLeft className="h-4 w-4" />, color: 'text-blue-400' },
    ],
  },
  {
    label: 'Dados',
    fields: [
      { value: 'Cpf', label: 'CPF', icon: <CreditCard className="h-4 w-4" />, color: 'text-emerald-400' },
      { value: 'Cnpj', label: 'CNPJ', icon: <CreditCard className="h-4 w-4" />, color: 'text-emerald-400' },
      { value: 'Email', label: 'E-mail', icon: <Mail className="h-4 w-4" />, color: 'text-emerald-400' },
      { value: 'Phone', label: 'Telefone', icon: <Phone className="h-4 w-4" />, color: 'text-emerald-400' },
      { value: 'Date', label: 'Data', icon: <Calendar className="h-4 w-4" />, color: 'text-emerald-400' },
      { value: 'DateTime', label: 'Data e Hora', icon: <Clock className="h-4 w-4" />, color: 'text-emerald-400' },
      { value: 'Cep', label: 'CEP', icon: <MapPin className="h-4 w-4" />, color: 'text-emerald-400' },
      { value: 'Url', label: 'URL', icon: <Link className="h-4 w-4" />, color: 'text-emerald-400' },
    ],
  },
  {
    label: 'Seleção',
    fields: [
      { value: 'Select', label: 'Seleção Única', icon: <ChevronDown className="h-4 w-4" />, color: 'text-violet-400' },
      { value: 'MultiSelect', label: 'Seleção Múltipla', icon: <List className="h-4 w-4" />, color: 'text-violet-400' },
      { value: 'Checkbox', label: 'Checkbox', icon: <CheckSquare className="h-4 w-4" />, color: 'text-violet-400' },
      { value: 'Radio', label: 'Radio', icon: <Circle className="h-4 w-4" />, color: 'text-violet-400' },
    ],
  },
  {
    label: 'Upload',
    fields: [
      { value: 'File', label: 'Arquivo', icon: <Upload className="h-4 w-4" />, color: 'text-amber-400' },
      { value: 'Image', label: 'Imagem', icon: <Image className="h-4 w-4" />, color: 'text-amber-400' },
    ],
  },
  {
    label: 'Numérico',
    fields: [
      { value: 'Number', label: 'Número', icon: <Hash className="h-4 w-4" />, color: 'text-rose-400' },
      { value: 'Currency', label: 'Moeda (R$)', icon: <DollarSign className="h-4 w-4" />, color: 'text-rose-400' },
      { value: 'Rating', label: 'Avaliação', icon: <Star className="h-4 w-4" />, color: 'text-rose-400' },
    ],
  },
  {
    label: 'Financeiro',
    fields: [
      { value: 'Pix', label: 'Chave PIX', icon: <CreditCard className="h-4 w-4" />, color: 'text-sky-400' },
    ],
  },
  {
    label: 'Outros',
    fields: [
      { value: 'Signature', label: 'Assinatura', icon: <Pen className="h-4 w-4" />, color: 'text-zinc-400' },
    ],
  },
]

export function AddFieldSidebar() {
  const { sections, addField } = useBuilderStore()
  const [search, setSearch] = useState('')
  const [expandedCategories, setExpandedCategories] = useState<string[]>(
    categories.map((c) => c.label)
  )

  const toggleCategory = (label: string) => {
    setExpandedCategories((prev) =>
      prev.includes(label) ? prev.filter((l) => l !== label) : [...prev, label]
    )
  }

  const filteredCategories = categories
    .map((cat) => ({
      ...cat,
      fields: cat.fields.filter((f) =>
        f.label.toLowerCase().includes(search.toLowerCase()) ||
        f.value.toLowerCase().includes(search.toLowerCase())
      ),
    }))
    .filter((cat) => cat.fields.length > 0)

  const addFieldToFirstSection = (type: string, label: string) => {
    if (sections.length === 0) return
    addField(sections[0].id, type, label)
  }

  return (
    <div className="flex flex-col h-full">
      <div className="p-4 border-b border-zinc-800">
        <h3 className="text-xs font-semibold text-zinc-400 uppercase tracking-wider mb-3">
          Adicionar Campo
        </h3>
        <div className="relative">
          <Search className="absolute left-2.5 top-1/2 -translate-y-1/2 h-3.5 w-3.5 text-zinc-500" />
          <input
            type="text"
            placeholder="Buscar campo..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            className="w-full rounded-lg border border-zinc-700 bg-zinc-800/50 pl-8 pr-3 py-2 text-sm text-zinc-100 placeholder-zinc-500 outline-none focus:border-violet-500 focus:ring-1 focus:ring-violet-500/30 transition-all"
          />
        </div>
      </div>

      <div className="flex-1 overflow-y-auto p-3 space-y-1 scrollbar-thin">
        {filteredCategories.map((category) => (
          <div key={category.label}>
            <button
              onClick={() => toggleCategory(category.label)}
              className="flex items-center gap-2 w-full px-2 py-1.5 text-xs font-semibold text-zinc-400 uppercase tracking-wider hover:text-zinc-200 transition-colors"
            >
              <ChevronRight
                className={cn(
                  'h-3 w-3 transition-transform',
                  expandedCategories.includes(category.label) && 'rotate-90'
                )}
              />
              {category.label}
            </button>

            {expandedCategories.includes(category.label) && (
              <div className="space-y-0.5 mt-0.5">
                {category.fields.map((field) => (
                  <button
                    key={field.value}
                    className="flex items-center gap-2.5 w-full rounded-lg px-3 py-2 text-sm text-zinc-100 hover:bg-zinc-800 hover:border-zinc-700 border border-transparent transition-all group"
                    onClick={() => addFieldToFirstSection(field.value, field.label)}
                  >
                    <span className={field.color}>{field.icon}</span>
                    <span className="flex-1 text-left">{field.label}</span>
                    <Plus className="h-3 w-3 text-zinc-600 group-hover:text-zinc-400 transition-colors" />
                  </button>
                ))}
              </div>
            )}
          </div>
        ))}

        {filteredCategories.length === 0 && search && (
          <div className="text-center py-6 text-xs text-zinc-500">
            Nenhum campo encontrado
          </div>
        )}
      </div>
    </div>
  )
}

function cn(...classes: (string | boolean | undefined)[]) {
  return classes.filter(Boolean).join(' ')
}

function Plus(props: React.SVGProps<SVGSVGElement>) {
  return (
    <svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" {...props}>
      <path d="M5 12h14" /><path d="M12 5v14" />
    </svg>
  )
}
