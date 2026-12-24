import { useLocalTable } from '../storage'
import type { OwnerBIRow, OwnerUCRow, OwnerDRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const biFields: FieldDef<OwnerBIRow>[] = [
  { key: 'institutionName', label: 'Department / Institution Name', span: true },
  { key: 'location', label: 'Location' },
  { key: 'totalTeachers', label: 'Total Teachers' },
  { key: 'totalStudents', label: 'Total Students' },
  { key: 'totalWorkers', label: 'Total Workers' },
  { key: 'totalDepartments', label: 'Total Department' },
  { key: 'totalClasses', label: 'Total Classes' },
  { key: 'totalCourses', label: 'Total Courses' },
  { key: 'totalRevenue', label: 'Total Revenue' },
]

const eventsFields: FieldDef<OwnerUCRow>[] = [
  { key: 'date', label: 'Date', type: 'date' },
  { key: 'day', label: 'Day' },
  { key: 'upcomingEvents', label: 'Upcoming Events', type: 'textarea' },
  { key: 'notice', label: 'Notice', type: 'textarea' },
]

const peopleFields: FieldDef<OwnerDRow>[] = [
  { key: 'institutionName', label: 'Institution Name', span: true },
  { key: 'teacherName', label: 'Teacher Name' },
  { key: 'studentName', label: 'Student Name' },
  { key: 'teacherDetails', label: 'Teacher Details', type: 'textarea' },
  { key: 'workerName', label: 'Worker Name' },
  { key: 'workerDetails', label: 'Worker Details', type: 'textarea' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

export default function OwnerPage() {
  const bi = useLocalTable<string, OwnerBIRow>('ownerBI', [])
  const events = useLocalTable<string, OwnerUCRow>('ownerEvents', [])
  const people = useLocalTable<string, OwnerDRow>('ownerPeople', [])

  return (
    <ScreenShell
      title="Create Time Table as an Owner"
      subtitle="Institution summary, notices and events, people and notes"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <div className="flex gap-2">
          <Link
            to="/teacher-class"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Teacher
          </Link>
          <Link
            to="/principal"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Principal
          </Link>
        </div>
      }
    >
      <div className="space-y-10">
        <section className="space-y-4">
          <h2 className="text-base font-bold text-slate-900">1. Institution Summary</h2>
          <TableEditor<OwnerBIRow>
            storageKey="ownerBI"
            itemName="Institution Summary"
            fields={biFields}
            rows={bi.rows}
            add={bi.add}
            update={bi.update}
            remove={bi.remove}
            clear={bi.clear}
            markSaved={bi.markSaved}
            emptyMessage="No institution summary rows yet."
          />
        </section>

        <section className="space-y-4">
          <h2 className="text-base font-bold text-slate-900">2. Notices && Upcoming Events</h2>
          <TableEditor<OwnerUCRow>
            storageKey="ownerEvents"
            itemName="Events"
            fields={eventsFields}
            rows={events.rows}
            add={events.add}
            update={events.update}
            remove={events.remove}
            clear={events.clear}
            markSaved={events.markSaved}
            emptyMessage="No events rows yet."
          />
        </section>

        <section className="space-y-4">
          <h2 className="text-base font-bold text-slate-900">3. Institution People && Notes</h2>
          <TableEditor<OwnerDRow>
            storageKey="ownerPeople"
            itemName="People Record"
            fields={peopleFields}
            rows={people.rows}
            add={people.add}
            update={people.update}
            remove={people.remove}
            clear={people.clear}
            markSaved={people.markSaved}
            emptyMessage="No people records yet."
          />
        </section>
      </div>
    </ScreenShell>
  )
}
