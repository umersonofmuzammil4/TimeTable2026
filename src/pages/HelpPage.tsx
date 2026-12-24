import { Link, useLocation } from 'react-router-dom'
import { ScreenShell } from '../components/ScreenShell'

interface HelpTopic {
  match: (path: string) => boolean
  intro: string
  fields: string[]
  extras?: string[]
}

const topics: HelpTopic[] = [
  {
    match: (p) => p.startsWith('/my-table') || p.startsWith('/targets'),
    intro:
      'This application enables you to design your daily timetable and organize personal tasks, goals, and routines.',
    fields: [
      'Time (08:30 AM): Enter the time slot for the row of your timetable.',
      'Monday - Sunday: Enter the activity, task, or subject for each day at that time.',
      'A day away from home: Note days when you will be away from home.',
      'Special Day: Mark holidays, birthdays, and other special days.',
      "Common Mistakes to Avoid / Do not do this: Remind yourself of habits to avoid.",
      'Target of The Day / Week / Month / Year: Write the goal for each period.',
    ],
    extras: ['My Table: plan daily routines. Targets: track goals for the day, week, month, and year.'],
  },
  {
    match: (p) => p.startsWith('/childrens'),
    intro:
      'This application helps you create a daily timetable for children, organize their activities, and manage their time effectively.',
    fields: [
      "Children's Name: Enter the name of the child whose timetable or activities are being planned.",
      'Goal / Purpose: Enter the goal, purpose, or main activity planned for the child.',
      'Time: Enter the time slot of the activity.',
      'Monday - Sunday: Enter what the child should do on each day at that time.',
    ],
  },
  {
    match: (p) => p.startsWith('/teacher-class') || p.startsWith('/principal') || p.startsWith('/owner') || p.startsWith('/students'),
    intro:
      'This application helps you manage educational routines, organize classes, subjects, teachers, and institution details.',
    fields: [
      'Start Time (08:30 AM): Enter the exact time when the class session begins.',
      'End Time (09:30 AM): Enter the exact time when the class session finishes.',
      'Period: Name or number the period (e.g. Period 1).',
      'Monday - Sunday: Enter the subject taught on each day in that period.',
      'Department Name (Science & Humanities): Name of the specific department under supervision.',
      'Academic Level (Higher Secondary / Undergraduate): Specify the educational level.',
      'Teacher Name and Available Times And Days: record when each teacher is available.',
    ],
    extras: [
      'As a Teacher: manage your own class schedule.',
      'As a Principal: department overview, teacher availability, class schedule, and notices.',
      'As an Owner: institution summary, upcoming events, and people records.',
      'For Students: timetables per school, class, and period.',
    ],
  },
  {
    match: (p) => p.startsWith('/pray'),
    intro: 'This application helps you create a monthly prayer schedule and organize prayer times.',
    fields: [
      'Prayer Time: Enter the time of the prayer.',
      'Time to go for Prayer: Enter the time to leave for the prayer.',
      'Name of the Prayer: Enter which prayer (e.g. Fajr, Dhuhr).',
      'Day / Month: Enter the day and month for the schedule row.',
      'Notes: Any reminders related to the prayer.',
    ],
  },
  {
    match: (p) => p.startsWith('/shop') || p.startsWith('/customers') || p.startsWith('/partners'),
    intro: 'This application helps you manage shop schedules, staff, working hours, customers, and partners.',
    fields: [
      'Your Name / Shop Name: Identify who owns the timetable and for which shop.',
      'Time: Enter the opening or shift time.',
      'Monday - Sunday: Enter staff, shift, or activity for each day.',
      'Customer Name / Type / Contact Number: record customer details.',
      'Partner ID / Name / Address / Contact / Days: record partner details.',
    ],
  },
  {
    match: (p) => p.startsWith('/business'),
    intro: 'This application helps you plan meetings, tasks, and business activities day by day.',
    fields: [
      'Date / Time / Day: When the business activity happens.',
      'Business Title: Name the meeting or task.',
      'Partners / Customers: Who is involved.',
      'Location: Where it happens.',
      "Today's Summary: Summarize what happened today.",
      'Upcoming Reminders: Note what is coming next.',
    ],
  },
  {
    match: (p) => p.startsWith('/relatives'),
    intro: 'This application helps you create a personalized timetable for a loved one.',
    fields: [
      'Name and Relationship (Best Friend / Friend / Brother-Sister-Relatives): who the timetable is for.',
      'Goal / Purpose: What this timetable should achieve.',
      'Time and Monday - Sunday: The planned activities per day.',
      'Message: A personal note for your loved one.',
    ],
  },
  {
    match: (p) => p.startsWith('/travel') || p.startsWith('/travel-notes'),
    intro: 'This application helps you plan trips with timetables, notes, and to-do lists.',
    fields: [
      'To / From: Destination and origin cities.',
      'Departure Date / Time and Arrival Date / Time: When you leave and arrive.',
      'Transport Type: Bus, train, flight, car, etc.',
      'Notes / To Do: Items to remember or tasks to finish before traveling.',
    ],
  },
]

const fallback: HelpTopic = {
  match: () => true,
  intro:
    'This application is a free and offline time table generator. Users use tables to manage their timetables with notes.',
  fields: [
    'Personal, Travel, Children, Corporate, Retail/Shops, Education, and more categories.',
    'Every screen follows the same simple pattern described below.',
  ],
}

const steps = [
  'Add Data: Enter the details in the input fields and click Add to insert them into the table.',
  'Update Data: Select a serial number, modify the text, and click Update to refresh the entry.',
  'Delete Data: Select a serial number and click Delete, then confirm, to remove the entry.',
  'New Table: Start over with an empty table (you will be asked to confirm).',
  'Save: Your data is saved automatically on this device as you type.',
  'Print: Use the Print control in the header of a table view to print your timetable.',
]

export default function HelpPage() {
  const { pathname } = useLocation()
  const topic = topics.find((t) => t.match(pathname)) ?? fallback

  return (
    <ScreenShell title="Help Page" subtitle="User Guide: How to Use This Page" backTo="/menu" backLabel="Main Page">
      <div className="mx-auto max-w-3xl space-y-6">
        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <p className="leading-relaxed text-slate-700">{topic.intro}</p>
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
            Table Headings and Examples
          </h2>
          <ul className="mt-4 list-disc space-y-2 pl-5 text-sm leading-relaxed text-slate-700">
            {topic.fields.map((f) => (
              <li key={f}>{f}</li>
            ))}
          </ul>
          {topic.extras && (
            <ul className="mt-4 list-disc space-y-1 pl-5 text-sm text-slate-600">
              {topic.extras.map((e) => (
                <li key={e}>{e}</li>
              ))}
            </ul>
          )}
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
            Action Instructions: How to Manage Your Timetable
          </h2>
          <ol className="mt-4 list-decimal space-y-2 pl-5 text-sm leading-relaxed text-slate-700">
            {steps.map((s, i) => (
              <li key={i}>{s}</li>
            ))}
          </ol>
        </section>

        <section className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm">
          <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-500">General Notes</h2>
          <p className="mt-3 text-sm leading-relaxed text-slate-700">
            Timetable categories you can create and manage: Personal, Travel, Children, Corporate,
            Retail/Shops, Education, Prayer, and Planning For Life.
          </p>
          <p className="mt-2 text-sm leading-relaxed text-slate-700">
            Note: You can also preview and print your completed timetable from any table screen using your
            browser&apos;s print dialog.
          </p>
          <div className="mt-4 flex flex-wrap gap-3 text-sm font-medium text-brand-600">
            <Link to="/menu" className="hover:underline">
              Go to Main Menu
            </Link>
            <Link to="/help" className="hover:underline">
              Application-wide guide
            </Link>
          </div>
        </section>
      </div>
    </ScreenShell>
  )
}
