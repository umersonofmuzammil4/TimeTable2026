import { useLocalTable } from '../storage'
import type { MyTableRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'

const fields: FieldDef<MyTableRow>[] = [
  { key: 'time', label: 'Time' },
  { key: 'monday', label: 'Monday' },
  { key: 'tuesday', label: 'Tuesday' },
  { key: 'wednesday', label: 'Wednesday' },
  { key: 'thursday', label: 'Thursday' },
  { key: 'friday', label: 'Friday' },
  { key: 'saturday', label: 'Saturday' },
  { key: 'sunday', label: 'Sunday' },
  { key: 'dayAwayFromHome', label: 'A day away from home' },
  { key: 'specialDay', label: 'Special Day' },
  { key: 'dontDoThis', label: 'Common Mistakes to Avoid / Do not do this' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

export default function MyTablePage() {
  const table = useLocalTable<string, MyTableRow>('myTable', [])

  return (
    <ScreenShell
      title="Create My Time Table"
      subtitle="Plan Your Day"
      backTo="/menu"
      backLabel="Main Page"
    >
      <TableEditor<MyTableRow>
        storageKey="myTable"
        itemName="My Table"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No rows yet. Fill in the fields above and click Add to start your personal time table."
      />
    </ScreenShell>
  )
}
