import type { ReactNode } from 'react'
import { useLocalTable } from '../storage'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'
import type { PrincipleRow, PrincipleBIRow, TeacherRow, ClassDnBRow } from '../types'

const scheduleFields: FieldDef<PrincipleRow>[] = [
  { key: 'date', label: 'Date', type: 'date' },
  { key: 'period', label: 'Period' },
  { key: 'monday', label: 'Monday' },
  { key: 'tuesday', label: 'Tuesday' },
  { key: 'wednesday', label: 'Wednesday' },
  { key: 'thursday', label: 'Thursday' },
  { key: 'friday', label: 'Friday' },
  { key: 'saturday', label: 'Saturday' },
  { key: 'sunday', label: 'Sunday' },
]

const teacherFields: FieldDef<TeacherRow>[] = [
  { key: 'teacherName', label: 'Teacher Name' },
  { key: 'availableTimesAndDays', label: 'Available Times And Days', type: 'textarea' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

const dnbFields: FieldDef<ClassDnBRow>[] = [
  { key: 'departmentName', label: 'Department / Institution Name', span: true },
  { key: 'educationSystem', label: 'Education System (i.e. Primary, Secondary, etc.)' },
  { key: 'programOrCourse', label: 'Program / Course Name' },
  { key: 'semesterOrTerm', label: 'Semester / Term' },
  { key: 'availableTimesAndDays', label: 'Available Times & Days', type: 'textarea' },
]

const biFields: FieldDef<PrincipleBIRow>[] = [
  { key: 'departmentName', label: 'Department/Institution Name', span: true },
  { key: 'academicLevel', label: 'Academic Level' },
  { key: 'totalClasses', label: 'Total Classes / Sections' },
  { key: 'totalTeachers', label: 'Total Teachers / Instructors' },
  { key: 'upcomingEvent', label: 'Upcoming Events' },
  { key: 'notice', label: 'Notice', type: 'textarea' },
]

function Section({ heading, children }: { heading: string; children: ReactNode }) {
  return (
    <section className="space-y-4">
      <h2 className="text-base font-bold text-slate-900">{heading}</h2>
      {children}
    </section>
  )
}

export default function PrincipalPage() {
  const schedule = useLocalTable<string, PrincipleRow>('principalSchedule', [])
  const dnB = useLocalTable<string, ClassDnBRow>('classDnB', [])
  const teachers = useLocalTable<string, TeacherRow>('teachers', [])
  const info = useLocalTable<string, PrincipleBIRow>('principleInfo', [])

  return (
    <ScreenShell
      title="Create Class Time Table as a Principal / Vice-Chancellor"
      subtitle="Department overview, teacher availability, and class schedule"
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
            to="/owner"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Owner
          </Link>
          <Link
            to="/students"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Students
          </Link>
        </div>
      }
    >
      <div className="space-y-10">
        <Section heading="1. Class Schedule">
          <TableEditor<PrincipleRow>
            itemName="Schedule"
            fields={scheduleFields}
            rows={schedule.rows}
            add={schedule.add}
            update={schedule.update}
            remove={schedule.remove}
            clear={schedule.clear}
            markSaved={schedule.markSaved}
            emptyMessage="No schedule rows yet."
          />
        </Section>

        <Section heading="2. Teacher Availability">
          <TableEditor<TeacherRow>
            itemName="Teacher Availability"
            fields={teacherFields}
            rows={teachers.rows}
            add={teachers.add}
            update={teachers.update}
            remove={teachers.remove}
            clear={teachers.clear}
            markSaved={teachers.markSaved}
            emptyMessage="No teacher availability rows yet."
          />
        </Section>

        <Section heading="3. Course Details">
          <TableEditor<ClassDnBRow>
            itemName="Course Details"
            fields={dnbFields}
            rows={dnB.rows}
            add={dnB.add}
            update={dnB.update}
            remove={dnB.remove}
            clear={dnB.clear}
            markSaved={dnB.markSaved}
            emptyMessage="No course records yet."
          />
        </Section>

        <Section heading="4. Department Overview && Notices">
          <TableEditor<PrincipleBIRow>
            itemName="Department Information"
            fields={biFields}
            rows={info.rows}
            add={info.add}
            update={info.update}
            remove={info.remove}
            clear={info.clear}
            markSaved={info.markSaved}
            emptyMessage="No department information rows yet."
          />
        </Section>
      </div>
    </ScreenShell>
  )
}
