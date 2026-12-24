import { useCallback, useEffect, useState } from 'react'
import type { BaseRow } from './types'

const PREFIX = 'timetable-app:'

function read<T>(key: string, fallback: T): T {
  try {
    const raw = localStorage.getItem(PREFIX + key)
    return raw ? (JSON.parse(raw) as T) : fallback
  } catch {
    return fallback
  }
}

function write<T>(key: string, value: T) {
  localStorage.setItem(PREFIX + key, JSON.stringify(value))
}

export function useLocalTable<K extends string, T extends BaseRow>(key: K, initial: T[]) {
  const [rows, setRows] = useState<T[]>(() => read(key, initial))
  const [savedAt, setSavedAt] = useState<number | null>(null)

  useEffect(() => {
    write(key, rows)
  }, [key, rows])

  const add = useCallback((row: T) => setRows((r) => [...r, row]), [])
  const update = useCallback(
    (id: string, patch: Partial<T>) =>
      setRows((r) => r.map((row) => (row.id === id ? { ...row, ...patch } : row))),
    [],
  )
  const remove = useCallback(
    (id: string) => setRows((r) => r.filter((row) => row.id !== id)),
    [],
  )
  const clear = useCallback(() => setRows([]), [])
  const markSaved = useCallback(() => setSavedAt(Date.now()), [])

  return { rows, add, update, remove, clear, savedAt, markSaved }
}

export function useLocalDoc(key: string, initialHtml = '') {
  const [html, setHtml] = useState(() => read(key, initialHtml))
  const [savedAt, setSavedAt] = useState<number | null>(null)

  const save = useCallback(
    (value: string) => {
      setHtml(value)
      write(key, value)
      setSavedAt(Date.now())
    },
    [key],
  )

  return { html, save, savedAt }
}
