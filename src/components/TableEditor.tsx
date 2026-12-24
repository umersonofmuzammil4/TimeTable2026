import { useState, type ReactNode } from 'react'
import { useAlert } from '../alerts'
import type { BaseRow } from '../types'

export interface FieldDef<T> {
  key: keyof T & string
  label: string
  type?: 'text' | 'time' | 'date' | 'textarea'
  placeholder?: string
  span?: boolean
}

export interface ColumnDef {
  key: string
  label: string
}

function toColumns<T extends BaseRow>(fields: FieldDef<T>[], withSerial: boolean): ColumnDef[] {
  const cols: ColumnDef[] = []
  if (withSerial) cols.push({ key: 'serialNumber', label: 'S.No.' })
  for (const f of fields) cols.push({ key: f.key, label: f.label })
  return cols
}

interface TableEditorProps<T extends BaseRow> {
  storageKey: string
  title: string
  fields: FieldDef<T>[]
  rows: T[]
  add: (row: T) => void
  update: (id: string, patch: Partial<T>) => void
  remove: (id: string) => void
  clear: () => void
  markSaved: () => void
  emptyMessage: string
  itemName: string
  children?: ReactNode
}

export function TableEditor<T extends BaseRow>({
  fields,
  rows,
  add,
  update,
  remove,
  clear,
  markSaved,
  emptyMessage,
  itemName,
  children,
}: TableEditorProps<T>) {
  const [form, setForm] = useState<Record<string, string>>({})
  const [editingId, setEditingId] = useState<string | null>(null)
  const [selectedSerial, setSelectedSerial] = useState('')
  const { showAlert } = useAlert()

  const columns = toColumns(fields, true)

  const setField = (key: string, value: string) =>
    setForm((f) => ({ ...f, [key]: value }))

  const buildRow = (id: string, serialNumber: number): T => {
    const row: Record<string, unknown> = { id, serialNumber }
    for (const f of fields) row[f.key] = (form[f.key] ?? '').trim()
    return row as T
  }

  const handleAdd = () => {
    const filled = fields.some((f) => (form[f.key] ?? '').trim() !== '')
    if (!filled) {
      showAlert({
        title: 'Information',
        message: `Please fill in at least one field before adding a ${itemName} record.`,
        kind: 'info',
      })
      return
    }
    const nextSerial = rows.length + 1
    add(buildRow(crypto.randomUUID(), nextSerial))
    setForm({})
    markSaved()
    showAlert({
      title: 'Success',
      message: `${itemName} record added successfully.`,
      kind: 'success',
    })
  }

  const pickSerial = (value: string) => {
    setSelectedSerial(value)
    const row = rows.find((r) => String(r.serialNumber) === value)
    if (!row) return
    setEditingId(row.id)
    const next: Record<string, string> = {}
    for (const f of fields) {
      const v = (row as unknown as Record<string, unknown>)[f.key]
      next[f.key] = v == null ? '' : String(v)
    }
    setForm(next)
  }

  const handleUpdate = () => {
    if (!selectedSerial) {
      showAlert({ title: 'Information', message: 'Please select the Serial Number.', kind: 'info' })
      return
    }
    if (!editingId) {
      showAlert({ title: 'Error', message: 'Invalid Serial Number.', kind: 'error' })
      return
    }
    update(editingId, buildRow(editingId, Number(selectedSerial)))
    markSaved()
    showAlert({ title: 'Update', message: 'Record updated successfully.', kind: 'success' })
  }

  const handleDelete = () => {
    if (!selectedSerial) {
      showAlert({ title: 'Information', message: 'Please select the Serial Number.', kind: 'info' })
      return
    }
    if (!editingId) {
      showAlert({ title: 'Error', message: 'Invalid Serial Number.', kind: 'error' })
      return
    }
    showAlert({
      title: 'Confirm Deletion',
      message: 'Are you sure you want to delete this record?',
      kind: 'confirm',
      onConfirm: () => {
        remove(editingId)
        setEditingId(null)
        setSelectedSerial('')
        setForm({})
        markSaved()
        showAlert({ title: 'Success', message: 'Record deleted successfully!', kind: 'success' })
      },
    })
  }

  const handleNew = () => {
    showAlert({
      title: `New ${itemName} Table`,
      message: `Are you sure you want to create a new ${itemName} Table? This clears all current rows.`,
      kind: 'confirm',
      onConfirm: () => {
        clear()
        setEditingId(null)
        setSelectedSerial('')
        setForm({})
        markSaved()
        showAlert({
          title: 'New',
          message: `${itemName} Table created successfully.`,
          kind: 'success',
        })
      },
    })
  }

  const inputCls =
    'w-full rounded-lg border border-slate-300 bg-white px-3 py-2 text-sm text-slate-900 placeholder:text-slate-400 transition focus:border-brand-500 focus:outline-none focus:ring-2 focus:ring-brand-500/20'

  return (
    <div className="space-y-6">
      {children}
      <section className="rounded-2xl border border-slate-200 bg-white shadow-sm">
        <h2 className="border-b border-slate-100 px-6 py-4 text-sm font-semibold uppercase tracking-wide text-slate-500">
          Add Activities
        </h2>
        <div className="p-6">
          <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
            {fields.map((f) => (
              <div key={f.key} className={f.span ? 'sm:col-span-2 lg:col-span-3' : ''}>
                <label className="mb-1.5 block text-sm font-medium text-slate-700">{f.label}</label>
                {f.type === 'textarea' ? (
                  <textarea
                    rows={2}
                    value={form[f.key] ?? ''}
                    onChange={(e) => setField(f.key, e.target.value)}
                    placeholder={f.placeholder}
                    className={inputCls}
                  />
                ) : (
                  <input
                    type={f.type ?? 'text'}
                    value={form[f.key] ?? ''}
                    onChange={(e) => setField(f.key, e.target.value)}
                    placeholder={f.placeholder}
                    className={inputCls}
                  />
                )}
              </div>
            ))}
          </div>

          <div className="mt-6 flex flex-wrap items-end gap-3 border-t border-slate-100 pt-6">
            <div className="w-40">
              <label className="mb-1.5 block text-sm font-medium text-slate-700">Serial Number</label>
              <select value={selectedSerial} onChange={(e) => pickSerial(e.target.value)} className={inputCls}>
                <option value="">Select…</option>
                {rows.map((r) => (
                  <option key={r.id} value={r.serialNumber}>
                    {r.serialNumber}
                  </option>
                ))}
              </select>
            </div>
            <button
              onClick={handleAdd}
              className="rounded-lg bg-brand-600 px-5 py-2 text-sm font-semibold text-white shadow-sm transition hover:bg-brand-700 active:scale-95"
            >
              Add
            </button>
            <button
              onClick={handleUpdate}
              className="rounded-lg border border-brand-300 bg-brand-50 px-5 py-2 text-sm font-semibold text-brand-700 transition hover:bg-brand-100 active:scale-95"
            >
              Update
            </button>
            <button
              onClick={handleDelete}
              className="rounded-lg border border-red-200 bg-red-50 px-5 py-2 text-sm font-semibold text-red-600 transition hover:bg-red-100 active:scale-95"
            >
              Delete
            </button>
            <button
              onClick={() => {
                setForm({})
                setEditingId(null)
                setSelectedSerial('')
              }}
              className="rounded-lg border border-slate-200 px-5 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-50 active:scale-95"
            >
              Clear Form
            </button>
            <button
              onClick={handleNew}
              className="rounded-lg border border-slate-200 px-5 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-50 active:scale-95"
            >
              New Table
            </button>
            <button
              onClick={() => {
                markSaved()
                showAlert({ title: 'Saved', message: `${itemName} Table data saved successfully.`, kind: 'success' })
              }}
              className="rounded-lg border border-slate-200 px-5 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-50 active:scale-95"
            >
              Save
            </button>
          </div>
        </div>
      </section>

      <section className="rounded-2xl border border-slate-200 bg-white shadow-sm">
        <h2 className="border-b border-slate-100 px-6 py-4 text-sm font-semibold uppercase tracking-wide text-slate-500">
          {itemName} Table
        </h2>
        {rows.length === 0 ? (
          <p className="px-6 py-10 text-center text-sm text-slate-500">{emptyMessage}</p>
        ) : (
          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead>
                <tr className="border-b border-slate-200 bg-slate-50 text-xs uppercase tracking-wide text-slate-500">
                  {columns.map((c) => (
                    <th key={c.key} className="whitespace-nowrap px-4 py-3 font-semibold">
                      {c.label}
                    </th>
                  ))}
                </tr>
              </thead>
              <tbody>
                {rows.map((row) => (
                  <tr
                    key={row.id}
                    className={`border-b border-slate-100 transition hover:bg-brand-50/40 ${
                      row.id === editingId ? 'bg-brand-50/60' : ''
                    }`}
                  >
                    {columns.map((c) => (
                      <td key={c.key} className="px-4 py-3 align-top text-slate-700">
                        {(row as unknown as Record<string, unknown>)[c.key] as string | number}
                      </td>
                    ))}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  )
}
