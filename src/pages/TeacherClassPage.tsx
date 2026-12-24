import { useLocalTable } from '../storage'
import type { ClassRow, ClassDnBRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const classFields: FieldDef<ClassRow>[] = [
  { key: 'startTime', label: 'Start Time (e.g. 08:30 AM)' },
  { key: 'endTime', label: 'End Time (e.g. 09:30 AM)' },
  { key: 'period', label: 'Period' },
  { key: 'monday', label: 'Monday' },
  { key: 'tuesday', label: 'Tuesday' },
  { key: 'wednesday', label: 'Wednesday' },
  { key: 'thursday', label: 'Thursday' },
  { key: 'friday', label: 'Friday' },
  { key: 'saturday', label: 'Saturday' },
  { key: 'sunday', label: 'Sunday' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

const dnbFields: FieldDef<ClassDnBRow>[] = [
  { key: 'departmentName', label: 'Department / Institution Name', span: true },
  { key: 'educationSystem', label: 'Education System (i.e. Primary, Secondary, etc.)' },
  { key: 'programOrCourse', label: 'Program / Course Name' },
  { key: 'semesterOrTerm', label: 'Semester / Term' },
  { key: 'availableTimesAndDays', label: 'Available Times & Days', type: 'textarea' },
]

function CourseDetailsEditor() {
  const table = useLocalTable<string, ClassDnBRow>('classDnB', [])

  return (
    <TableEditor<ClassDnBRow>
      storageKey="classDnB"
      itemName="Course Details"
      fields={dnbFields}
      rows={table.rows}
      add={table.add}
      update={table.update}
      remove={table.remove}
      clear={table.clear}
      markSaved={table.markSaved}
      emptyMessage="No course records yet. Add department, program, and course details above."
    />
  )
}

export default function TeacherClassPage() {
  const classTable = useLocalTable<string, ClassRow>('teacherClass', [])

  return (
    <ScreenShell
      title="Create Education Time Table"
      subtitle="Manage your class schedule as a Teacher"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <div className="flex gap-2">
          <Link
            to="/principal"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Principal
          </Link>
          <Link
            to="/students"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Students
          </Link>
          <Link
            to="/owner"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Owner
          </Link>
        </div>
      }
    >
      <div className="space-y-10">
        <TableEditor<ClassRow>
          storageKey="teacherClass"
          itemName="Class"
          fields={classFields}
          rows={classTable.rows}
          add={classTable.add}
          update={classTable.update}
          remove={classTable.remove}
          clear={classTable.clear}
          markSaved={classTable.markSaved}
          emptyMessage="No class schedule rows yet. Add start time, end time, period, and subjects per day above."
        />
        <section>
          <h2 className="mb-4 text-base font-bold text-slate-900">2. Course Details</h2>
          <CourseDetailsEditor />
        </section>
      </div>
    </ScreenShell>
  )
}
