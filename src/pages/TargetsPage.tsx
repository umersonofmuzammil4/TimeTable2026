import { useLocalTable } from '../storage'
import type { MyTargetRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'

const fields: FieldDef<MyTargetRow>[] = [
  { key: 'targetOfTheDay', label: 'Target of The Day' },
  { key: 'targetOfTheWeek', label: 'Target of The Week' },
  { key: 'targetOfTheMonth', label: 'Target of The Month' },
  { key: 'targetOfTheYear', label: 'Target of The Year' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

export default function TargetsPage() {
  const table = useLocalTable<string, MyTargetRow>('myTargets', [])

  return (
    <ScreenShell
      title="My Targets"
      subtitle="Track daily, weekly, monthly, and yearly targets"
      backTo="/menu"
      backLabel="Main Page"
    >
      <TableEditor<MyTargetRow>
        storageKey="myTargets"
        itemName="Targets"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No targets yet. Add your target for the day, week, month, or year above."
      />
    </ScreenShell>
  )
}
