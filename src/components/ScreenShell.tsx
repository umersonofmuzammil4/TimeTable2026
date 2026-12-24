import type { ReactNode } from 'react'
import { Link } from 'react-router-dom'
import {
  ArrowLeft,
  Home,
  LayoutGrid,
  Printer,
  Table2,
} from 'lucide-react'

interface ScreenShellProps {
  title: string
  subtitle?: string
  backTo?: string
  backLabel?: string
  children: ReactNode
  actions?: ReactNode
}

export function ScreenShell({ title, subtitle, backTo, backLabel, children, actions }: ScreenShellProps) {
  return (
    <div className="min-h-screen bg-slate-50">
      <header className="sticky top-0 z-20 border-b border-slate-200 bg-white/90 backdrop-blur">
        <div className="mx-auto flex max-w-7xl flex-wrap items-center gap-4 px-4 py-4 sm:px-6">
          {backTo && (
            <Link
              to={backTo}
              className="flex items-center gap-1.5 rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
            >
              <ArrowLeft className="h-4 w-4" />
              {backLabel ?? 'Back'}
            </Link>
          )}
          <div className="min-w-0 flex-1">
            <h1 className="truncate text-lg font-bold text-slate-900 sm:text-xl">{title}</h1>
            {subtitle && <p className="truncate text-sm text-slate-500">{subtitle}</p>}
          </div>
          <div className="flex items-center gap-2">
            {actions}
            <Link
              to="/"
              title="Home"
              className="flex items-center gap-1.5 rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
            >
              <Home className="h-4 w-4" />
              Home
            </Link>
            <Link
              to="/menu"
              title="Main Menu"
              className="flex items-center gap-1.5 rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
            >
              <LayoutGrid className="h-4 w-4" />
              Main Menu
            </Link>
          </div>
        </div>
      </header>
      <main className="mx-auto max-w-7xl px-4 py-8 sm:px-6">{children}</main>
    </div>
  )
}

export function SectionCard({
  heading,
  children,
}: {
  heading: string
  children: ReactNode
}) {
  return (
    <section className="rounded-2xl border border-slate-200 bg-white shadow-sm">
      <h2 className="border-b border-slate-100 px-6 py-4 text-sm font-semibold uppercase tracking-wide text-slate-500">
        {heading}
      </h2>
      <div className="p-6">{children}</div>
    </section>
  )
}

export function PrintButton({ onClick }: { onClick: () => void }) {
  return (
    <button
      onClick={onClick}
      className="flex items-center gap-1.5 rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
    >
      <Printer className="h-4 w-4" />
      Print
    </button>
  )
}

export function ViewButton({ onClick, label = 'View Table' }: { onClick: () => void; label?: string }) {
  return (
    <button
      onClick={onClick}
      className="flex items-center gap-1.5 rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
    >
      <Table2 className="h-4 w-4" />
      {label}
    </button>
  )
}
