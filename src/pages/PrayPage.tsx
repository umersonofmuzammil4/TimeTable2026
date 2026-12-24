import { useLocalTable } from '../storage'
import type { PrayRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'

const fields: FieldDef<PrayRow>[] = [
  { key: 'time', label: 'Time' },
  { key: 'prayerTime', label: 'Prayer Time' },
  { key: 'timeToGoForPrayer', label: 'Time to go for Prayer' },
  { key: 'nameOfThePrayer', label: 'Name of the Prayer' },
  { key: 'nameOfTheDay', label: 'Day' },
  { key: 'nameOfTheMonth', label: 'Month' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

export default function PrayPage() {
  const table = useLocalTable<string, PrayRow>('pray', [])

  return (
    <ScreenShell
      title="Time Table for Prayer"
      subtitle="Pray on a time"
      backTo="/menu"
      backLabel="Main Page"
    >
      <TableEditor<PrayRow>
        storageKey="pray"
        itemName="Prayer"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No prayer rows yet. Add prayer name, time, and notes above."
      />
    </ScreenShell>
  )
}
