'use client'

import { useState, useCallback, useRef } from 'react'
import { DayPicker, UI, DayFlag, SelectionState } from 'react-day-picker'
import { ptBR } from 'react-day-picker/locale'
import 'react-day-picker/src/style.css'
import { Popover } from '@base-ui/react/popover'
import { CalendarIcon, XIcon } from 'lucide-react'
import { format } from 'date-fns'
import { cn } from '@/shared/lib/utils'

interface EnterpriseDatePickerProps {
  value: string | undefined
  onChange: (value: string | undefined) => void
  placeholder?: string
  label?: string
  error?: string
  disabled?: boolean
}

const dayPickerClassNames = {
  [UI.Root]: '!m-0',
  [UI.Nav]: 'flex items-center gap-1',
  [UI.PreviousMonthButton]: 'inline-flex items-center justify-center rounded-md p-1 text-sm hover:bg-muted transition-colors',
  [UI.NextMonthButton]: 'inline-flex items-center justify-center rounded-md p-1 text-sm hover:bg-muted transition-colors',
  [UI.MonthCaption]: 'text-sm font-medium py-1',
  [UI.Weekdays]: 'flex',
  [UI.Weekday]: 'w-9 text-xs font-medium text-muted-foreground text-center',
  [UI.Weeks]: 'mt-1',
  [UI.Week]: 'flex w-full',
  [UI.Day]: 'flex items-center justify-center p-0',
  [UI.DayButton]: 'h-9 w-9 rounded-md text-sm transition-colors hover:bg-muted focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring',
  [SelectionState.selected]: 'bg-violet-600 text-white hover:bg-violet-700 focus-visible:bg-violet-700',
  [DayFlag.today]: 'font-semibold',
  [DayFlag.outside]: 'text-muted-foreground opacity-50',
  [DayFlag.disabled]: 'opacity-30 cursor-not-allowed',
}

function toDateValue(raw: string | undefined): string {
  if (!raw) return ''
  return raw.split('T')[0].split(' ')[0]
}

function parseSafe(raw: string | undefined): Date | undefined {
  const dateOnly = toDateValue(raw)
  if (!dateOnly) return undefined
  const d = new Date(dateOnly + 'T12:00:00')
  return isNaN(d.getTime()) ? undefined : d
}

export function EnterpriseDatePicker({
  value,
  onChange,
  placeholder = 'Selecione uma data',
  label,
  error,
  disabled,
}: EnterpriseDatePickerProps) {
  const [open, setOpen] = useState(false)
  const selectedDate = parseSafe(value)
  const triggerRef = useRef<HTMLButtonElement>(null)

  const handleSelect = useCallback((date: Date | undefined) => {
    if (date) {
      const y = date.getFullYear()
      const m = String(date.getMonth() + 1).padStart(2, '0')
      const d = String(date.getDate()).padStart(2, '0')
      onChange(`${y}-${m}-${d}`)
    } else {
      onChange(undefined)
    }
    setOpen(false)
  }, [onChange])

  const handleClear = useCallback(() => {
    onChange(undefined)
    setOpen(false)
  }, [onChange])

  const today = new Date()

  return (
    <div className="space-y-2">
      {label && (
        <label className="text-sm font-medium">{label}</label>
      )}
      <Popover.Root open={open} onOpenChange={setOpen}>
        <Popover.Trigger
          ref={triggerRef}
          disabled={disabled}
          className={cn(
            'flex h-8 w-full items-center justify-between rounded-lg border border-input bg-background px-2.5 py-1 text-sm outline-none transition-colors',
            'focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50',
            'disabled:cursor-not-allowed disabled:opacity-50',
            'hover:border-ring/50',
            error && 'border-destructive',
            !value && 'text-muted-foreground'
          )}
        >
          <span className="flex items-center gap-2">
            <CalendarIcon className="h-4 w-4 text-muted-foreground shrink-0" />
            {parseSafe(value) ? format(parseSafe(value)!, 'dd/MM/yyyy') : placeholder}
          </span>
          {value && (
            <span
              role="button"
              tabIndex={-1}
              onClick={(e) => { e.stopPropagation(); handleClear() }}
              onKeyDown={(e) => { if (e.key === 'Enter' || e.key === ' ') { e.stopPropagation(); handleClear() } }}
              className="flex items-center justify-center rounded-sm p-0.5 hover:bg-muted cursor-pointer"
            >
              <XIcon className="h-3.5 w-3.5 text-muted-foreground" />
            </span>
          )}
        </Popover.Trigger>
        <Popover.Portal container={typeof document !== 'undefined' ? document.body : undefined}>
          <Popover.Positioner sideOffset={4} align="start">
            <Popover.Popup className="z-[60] rounded-lg border bg-popover p-3 shadow-lg outline-none data-open:animate-in data-open:fade-in-0 data-open:zoom-in-95">
              <div className="flex items-center justify-between mb-2">
                <button
                  type="button"
                  onClick={() => handleSelect(today)}
                  className="text-xs font-medium text-violet-600 hover:text-violet-500 transition-colors"
                >
                  Hoje
                </button>
                <button
                  type="button"
                  onClick={handleClear}
                  className="text-xs text-muted-foreground hover:text-foreground transition-colors"
                >
                  Limpar
                </button>
              </div>
              <DayPicker
                mode="single"
                selected={selectedDate}
                onSelect={handleSelect}
                locale={ptBR}
                classNames={dayPickerClassNames}
              />
            </Popover.Popup>
          </Popover.Positioner>
        </Popover.Portal>
      </Popover.Root>
      {error && <p className="text-xs text-destructive">{error}</p>}
    </div>
  )
}
