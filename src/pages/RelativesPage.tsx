import { useLocalTable } from '../storage'
import type { RelativeRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'

const fields: FieldDef<RelativeRow>[] = [
  { key: 'name', label: 'Name' },
  { key: 'relationship', label: 'Relationship (Friend / Brother / Sister / Relative)' },
  { key: 'goalOrPurpose', label: 'Goal / Purpose' },
  { key: 'time', label: 'Time' },
  { key: 'monday', label: 'Monday' },
  { key: 'tuesday', label: 'Tuesday' },
  { key: 'wednesday', label: 'Wednesday' },
  { key: 'thursday', label: 'Thursday' },
  { key: 'friday', label: 'Friday' },
  { key: 'saturday', label: 'Saturday' },
  { key: 'sunday', label: 'Sunday' },
  { key: 'message', label: 'Message', type: 'textarea' },
]

export default function RelativesPage() {
  const table = useLocalTable<string, RelativeRow>('relatives', [])

  return (
    <ScreenShell
      title="Create Time Table For Relatives"
      subtitle="Create a personalized timetable for your loved one"
      backTo="/menu"
      backLabel="Main Page"
    >
      <TableEditor<RelativeRow>
        storageKey="relatives"
        itemName="Relatives"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No rows yet. Add a name, relationship, goal, and daily activities above."
      />
    </ScreenShell>
  )
}
