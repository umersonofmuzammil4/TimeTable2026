import { Link } from 'react-router-dom'
import {
  ArrowRight,
  Baby,
  Briefcase,
  CalendarClock,
  HandCoins,
  Heart,
  Plane,
  Plus,
  School,
  ShoppingBag,
  Sparkles,
  UserRound,
} from 'lucide-react'
import { useAlert } from '../alerts'

const categories = [
  {
    to: '/my-table',
    icon: UserRound,
    title: 'For My Self',
    desc: 'Plan your personal tasks, goals, and daily routines.',
  },
  {
    to: '/pray',
    icon: Sparkles,
    title: 'For Prayer',
    desc: 'Create your monthly prayer schedule and try to pray better.',
  },
  {
    to: '/travel',
    icon: Plane,
    title: 'For Travel',
    desc: 'Plan your next big adventure around the world with notes and to-do lists.',
  },
  {
    to: '/childrens',
    icon: Baby,
    title: 'For Childrens',
    desc: 'Make study and activity plans for children.',
  },
  {
    to: '/shop',
    icon: ShoppingBag,
    title: 'For Shop',
    desc: 'Manage shop schedules, staff and working hours.',
  },
  {
    to: '/business',
    icon: Briefcase,
    title: 'For Business',
    desc: 'Plan meetings, tasks, and business activities.',
  },
  {
    to: '/planning-for-life',
    icon: CalendarClock,
    title: 'Planning For Life',
    desc: 'Write and format your life planning documents.',
  },
  {
    to: '/teacher-class',
    icon: School,
    title: 'For Class',
    desc: 'Create class timetables as a Teacher, Principal, Owner, or for a Student.',
  },
]

export default function Home() {
  const { showAlert } = useAlert()

  return (
    <div className="relative min-h-screen overflow-hidden bg-gradient-to-b from-brand-900 via-brand-800 to-brand-700">
      <div
        aria-hidden
        className="pointer-events-none absolute -top-40 right-0 h-[32rem] w-[32rem] rounded-full bg-brand-400/20 blur-3xl"
      />
      <div
        aria-hidden
        className="pointer-events-none absolute bottom-0 left-0 h-80 w-80 rounded-full bg-emerald-400/10 blur-3xl"
      />

      <header className="relative mx-auto flex max-w-6xl items-center justify-between px-4 py-6 sm:px-6">
        <div className="flex items-center gap-2 text-white">
          <CalendarClock className="h-6 w-6" />
          <span className="text-lg font-bold tracking-tight">Time Table App 2026</span>
        </div>
        <nav className="flex items-center gap-2 text-sm font-medium text-brand-100">
          <Link to="/help" className="rounded-lg px-3 py-2 transition hover:bg-white/10 hover:text-white">
            Help
          </Link>
          <Link to="/about" className="rounded-lg px-3 py-2 transition hover:bg-white/10 hover:text-white">
            About
          </Link>
        </nav>
      </header>

      <section className="relative mx-auto max-w-6xl px-4 pb-10 pt-10 text-center sm:px-6 sm:pt-16">
        <p className="text-sm font-medium tracking-wide text-brand-200">Time Table App 2026</p>
        <h1 className="mx-auto mt-3 max-w-2xl text-4xl font-extrabold leading-tight tracking-tight text-white sm:text-5xl">
          Organize your daily routine — simply and efficiently
        </h1>
        <p className="mx-auto mt-4 max-w-xl text-base leading-relaxed text-brand-100">
          Plan daily, weekly, monthly, and yearly tasks in just a few steps.
        </p>
        <Link
          to="/menu"
          className="mt-8 inline-flex items-center gap-2 rounded-xl bg-white px-6 py-3 text-sm font-semibold text-brand-800 shadow-lg transition hover:bg-brand-50 active:scale-95"
        >
          <Plus className="h-4 w-4" />
          Create your time table
          <ArrowRight className="h-4 w-4" />
        </Link>
        <p className="mt-6 text-xs text-brand-200">Presented by Sabha Technology Company</p>
      </section>

      <section className="relative mx-auto max-w-6xl px-4 pb-16 sm:px-6">
        <div className="rounded-3xl bg-white/95 p-6 shadow-2xl backdrop-blur sm:p-10">
          <div className="text-center">
            <h2 className="text-2xl font-bold text-slate-900">Create your time table</h2>
            <p className="mt-2 text-sm text-slate-500">
              Choose an option below to create and manage your time table efficiently
            </p>
          </div>
          <div className="mt-8 grid gap-4 sm:grid-cols-2 lg:grid-cols-4">
            {categories.map(({ to, icon: Icon, title, desc }) => (
              <Link
                key={to}
                to={to}
                className="group rounded-2xl border border-slate-200 p-5 transition hover:-translate-y-0.5 hover:border-brand-300 hover:shadow-lg"
              >
                <div className="flex h-11 w-11 items-center justify-center rounded-xl bg-brand-50 text-brand-600 transition group-hover:bg-brand-600 group-hover:text-white">
                  <Icon className="h-5 w-5" />
                </div>
                <h3 className="mt-4 text-sm font-semibold text-slate-900">{title}</h3>
                <p className="mt-1 text-xs leading-relaxed text-slate-500">{desc}</p>
                <span className="mt-4 inline-flex items-center gap-1 text-xs font-semibold text-brand-600">
                  Create / Manage
                  <ArrowRight className="h-3 w-3 transition group-hover:translate-x-0.5" />
                </span>
              </Link>
            ))}
          </div>
        </div>
      </section>

      <footer className="relative border-t border-white/10 py-6 text-center text-xs text-brand-200">
        Time Table App 2026 — free and offline time table generator. All data stays on your device.
        <button
          onClick={() =>
            showAlert({
              title: 'Tip',
              message: 'Pick a category above to start planning. Everything saves automatically on this device.',
              kind: 'info',
            })
          }
          className="ml-2 underline decoration-dotted hover:text-white"
        >
          How it works
        </button>
      </footer>
    </div>
  )
}
