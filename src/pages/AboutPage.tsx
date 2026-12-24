import { ScreenShell } from '../components/ScreenShell'

export default function AboutPage() {
  return (
    <ScreenShell title="About Time Table" subtitle="Time Table App 2026" backTo="/" backLabel="Home">
      <div className="mx-auto max-w-2xl space-y-4 rounded-2xl border border-slate-200 bg-white p-8 text-center shadow-sm">
        <h2 className="text-2xl font-extrabold text-slate-900">Time Table</h2>
        <p className="text-sm font-medium text-brand-600">Version 1.0 — 2026</p>
        <p className="text-sm leading-relaxed text-slate-600">
          Time Table 2026 Application is a free and offline time table generator. In this application users
          use tables to manage their time table with notes.
        </p>
        <p className="text-xs text-slate-400">Presented by Sabha Technology Company</p>
        <p className="text-xs text-slate-400">
          Web edition: all data is stored locally in your browser. Nothing leaves your device.
        </p>
      </div>
    </ScreenShell>
  )
}
