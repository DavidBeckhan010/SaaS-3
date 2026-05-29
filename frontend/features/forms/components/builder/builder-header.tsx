'use client'

import Link from 'next/link'
import { ChevronRight, Eye, Save, Send } from 'lucide-react'
import { Button } from '@/components/ui/button'
import { useBuilderStore } from '../../stores/form-builder-store'

interface BuilderHeaderProps {
  onSave: () => void
  onPublish: () => void
  isSaving: boolean
  lastSaved: Date | null
  isDirty: boolean
}

export function BuilderHeader({ onSave, onPublish, isSaving, lastSaved, isDirty }: BuilderHeaderProps) {
  const { formName } = useBuilderStore()

  const formatTime = (date: Date) => {
    return date.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' })
  }

  return (
    <div className="flex items-center justify-between border-b bg-background px-6 py-3">
      <div className="flex items-center gap-2 text-sm text-muted-foreground">
        <Link href="/forms" className="hover:text-foreground transition-colors">Formulários</Link>
        <ChevronRight className="h-3 w-3" />
        <span className="text-foreground font-medium">{formName}</span>
        <ChevronRight className="h-3 w-3" />
        <span>Editor</span>
      </div>

      <div className="flex items-center gap-3">
        <div className="flex items-center gap-2">
          {isSaving && (
            <span className="text-xs text-muted-foreground flex items-center gap-1">
              <span className="h-1.5 w-1.5 rounded-full bg-amber-500 animate-pulse" />
              Salvando...
            </span>
          )}
          {!isSaving && lastSaved && (
            <span className="text-xs text-muted-foreground">
              Salvo às {formatTime(lastSaved)}
            </span>
          )}
          {!isSaving && isDirty && !lastSaved && (
            <span className="text-xs text-amber-600">Alterações não salvas</span>
          )}
        </div>

        <Button variant="outline" size="sm" onClick={onSave}>
          <Save className="h-4 w-4 mr-1" />
          Salvar
        </Button>
        <Button size="sm" onClick={onPublish}>
          <Send className="h-4 w-4 mr-1" />
          Publicar
        </Button>
      </div>
    </div>
  )
}
