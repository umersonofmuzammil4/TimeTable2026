import { useLocalTable } from '../storage'
import type { TravelNoteRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const fields: FieldDef<TravelNoteRow>[] = [
  { key: 'time', label: 'Time', type: 'time' },
  { key: 'day', label: 'Day', type: 'date' },
  { key: 'notesToDo', label: 'Notes / To Do', type: 'textarea' },
]

export default function TravelNotesPage() {
  const table = useLocalTable<string, TravelNoteRow>('travelNotes', [])

  return (
    <ScreenShell
      title="Create Travel Notes"
      subtitle="Notes and to-do lists for all your travel"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <Link
          to="/travel"
          className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
        >
          Travel Table
        </Link>
      }
    >
      <TableEditor<TravelNoteRow>
        storageKey="travelNotes"
        itemName="Travel Notes"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No notes yet. Add a time, day, and your notes or to-do items above."
      />
    </ScreenShell>
  )
}
