import { useLocalTable } from '../storage'
import type { BusinessRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'

const fields: FieldDef<BusinessRow>[] = [
  { key: 'date', label: 'Date', type: 'date' },
  { key: 'time', label: 'Time', type: 'time' },
  { key: 'day', label: 'Day' },
  { key: 'businessTitle', label: 'Business Title' },
  { key: 'partnerOrCustomer', label: 'Partners / Customers' },
  { key: 'location', label: 'Location' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
  { key: 'todaySummary', label: "Today's Summary", type: 'textarea' },
  { key: 'upcomingReminders', label: 'Upcoming Reminders', type: 'textarea' },
]

export default function BusinessPage() {
  const table = useLocalTable<string, BusinessRow>('business', [])

  return (
    <ScreenShell
      title="Create Your Business Time Table"
      subtitle="Plan Your Business Day"
      backTo="/menu"
      backLabel="Main Page"
    >
      <TableEditor<BusinessRow>
        storageKey="business"
        itemName="Business"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No business rows yet. Add date, time, title, partners, and location above."
      />
    </ScreenShell>
  )
}
