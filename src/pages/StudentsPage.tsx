import { useLocalTable } from '../storage'
import type { StudentRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const fields: FieldDef<StudentRow>[] = [
  { key: 'schoolName', label: 'School Name' },
  { key: 'className', label: 'Class' },
  { key: 'period', label: 'Period' },
  { key: 'monday', label: 'Monday' },
  { key: 'tuesday', label: 'Tuesday' },
  { key: 'wednesday', label: 'Wednesday' },
  { key: 'thursday', label: 'Thursday' },
  { key: 'friday', label: 'Friday' },
  { key: 'saturday', label: 'Saturday' },
  { key: 'sunday', label: 'Sunday' },
]

export default function StudentsPage() {
  const table = useLocalTable<string, StudentRow>('students', [])

  return (
    <ScreenShell
      title="Create Education Time Table"
      subtitle="Create education time table for each class"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <Link
          to="/teacher-class"
          className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
        >
          As a Teacher
        </Link>
      }
    >
      <TableEditor<StudentRow>
        storageKey="students"
        itemName="Students"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No rows yet. Add school name, class, period, and subjects per day above."
      />
    </ScreenShell>
  )
}
