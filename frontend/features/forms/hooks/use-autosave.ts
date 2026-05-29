'use client'

import { useCallback, useEffect, useRef, useState } from 'react'

export function useAutosave(callback: () => void, delay = 3000) {
  const timeoutRef = useRef<ReturnType<typeof setTimeout> | null>(null)
  const [isSaving, setIsSaving] = useState(false)
  const [lastSaved, setLastSaved] = useState<Date | null>(null)
  const [isDirty, setIsDirty] = useState(false)

  useEffect(() => {
    return () => { if (timeoutRef.current) clearTimeout(timeoutRef.current) }
  }, [])

  const trigger = useCallback(() => {
    setIsDirty(true)
    if (timeoutRef.current) clearTimeout(timeoutRef.current)
    timeoutRef.current = setTimeout(async () => {
      setIsSaving(true)
      try {
        await callback()
        setLastSaved(new Date())
        setIsDirty(false)
      } finally {
        setIsSaving(false)
      }
    }, delay)
  }, [callback, delay])

  const saveNow = useCallback(async () => {
    if (timeoutRef.current) clearTimeout(timeoutRef.current)
    setIsSaving(true)
    try {
      await callback()
      setLastSaved(new Date())
      setIsDirty(false)
    } finally {
      setIsSaving(false)
    }
  }, [callback])

  return { trigger, saveNow, isSaving, lastSaved, isDirty }
}
