import { Link } from 'react-router-dom'
import {
  ArrowLeft,
  Baby,
  Briefcase,
  CalendarClock,
  GraduationCap,
  Heart,
  Plane,
  Sparkles,
  ShoppingBag,
  UserRound,
} from 'lucide-react'

const groups: { heading: string; links: { to: string; label: string; icon: typeof Baby }[] }[] = [
  {
    heading: 'Education',
    links: [
      { to: '/teacher-class', label: 'As a Teacher', icon: GraduationCap },
      { to: '/principal', label: 'As a Principal', icon: GraduationCap },
      { to: '/owner', label: 'As an Owner', icon: GraduationCap },
      { to: '/students', label: 'For Students', icon: GraduationCap },
    ],
  },
  {
    heading: 'Time Tables',
    links: [
      { to: '/pray', label: 'Pray', icon: Sparkles },
      { to: '/my-table', label: 'My Self', icon: UserRound },
      { to: '/travel', label: 'Travel', icon: Plane },
      { to: '/childrens', label: 'Children', icon: Baby },
      { to: '/shop', label: 'Shops', icon: ShoppingBag },
      { to: '/business', label: 'Business', icon: Briefcase },
      { to: '/relatives', label: 'Relatives', icon: Heart },
    ],
  },
  {
    heading: 'Planning & Notes',
    links: [
      { to: '/planning-for-life', label: 'Planning For Life', icon: CalendarClock },
      { to: '/travel-notes', label: 'Travel Notes', icon: Plane },
      { to: '/targets', label: 'My Targets', icon: CalendarClock },
    ],
  },
]

export default function MainMenu() {
  return (
    <div className="min-h-screen bg-slate-50">
      <header className="border-b border-slate-200 bg-white">
        <div className="mx-auto flex max-w-7xl items-center gap-4 px-4 py-4 sm:px-6">
          <Link
            to="/"
            className="flex items-center gap-1.5 rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            <ArrowLeft className="h-4 w-4" />
            Home
          </Link>
          <div>
            <h1 className="text-lg font-bold text-slate-900 sm:text-xl">Time Table</h1>
            <p className="text-sm text-slate-500">
              Choose an option below to create and manage your time table efficiently
            </p>
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-7xl space-y-8 px-4 py-8 sm:px-6">
        {groups.map((group) => (
          <section key={group.heading}>
            <h2 className="mb-3 text-sm font-semibold uppercase tracking-wide text-slate-500">
              {group.heading}
            </h2>
            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
              {group.links.map(({ to, label, icon: Icon }) => (
                <Link
                  key={to + label}
                  to={to}
                  className="group flex items-center gap-4 rounded-2xl border border-slate-200 bg-white p-5 shadow-sm transition hover:-translate-y-0.5 hover:border-brand-300 hover:shadow-lg"
                >
                  <div className="flex h-11 w-11 flex-none items-center justify-center rounded-xl bg-brand-50 text-brand-600 transition group-hover:bg-brand-600 group-hover:text-white">
                    <Icon className="h-5 w-5" />
                  </div>
                  <span className="text-sm font-semibold text-slate-900">{label}</span>
                </Link>
              ))}
            </div>
          </section>
        ))}
      </main>
    </div>
  )
}
