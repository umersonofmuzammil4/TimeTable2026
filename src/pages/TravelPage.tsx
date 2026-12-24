import { useLocalTable } from '../storage'
import type { TravelRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const fields: FieldDef<TravelRow>[] = [
  { key: 'toCity', label: 'To' },
  { key: 'fromCity', label: 'From' },
  { key: 'departureTime', label: 'Departure Time', type: 'time' },
  { key: 'departureDate', label: 'Departure Date', type: 'date' },
  { key: 'arrivalTime', label: 'Arrival Time', type: 'time' },
  { key: 'arrivalDate', label: 'Arrival Date', type: 'date' },
  { key: 'transportType', label: 'Transport Type' },
]

export default function TravelPage() {
  const table = useLocalTable<string, TravelRow>('travel', [])

  return (
    <ScreenShell
      title="Create Travel Time Table"
      subtitle="Create Time Table For All Your Travel"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <Link
          to="/travel-notes"
          className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
        >
          Travel Notes
        </Link>
      }
    >
      <TableEditor<TravelRow>
        storageKey="travel"
        itemName="Travel"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No trips yet. Add destination, origin, departure, arrival, and transport type above."
      />
    </ScreenShell>
  )
}
