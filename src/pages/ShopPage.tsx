import { useLocalTable } from '../storage'
import type { ShopRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const fields: FieldDef<ShopRow>[] = [
  { key: 'yourName', label: 'Your Name' },
  { key: 'shopName', label: 'Shop Name' },
  { key: 'time', label: 'Time' },
  { key: 'monday', label: 'Monday' },
  { key: 'tuesday', label: 'Tuesday' },
  { key: 'wednesday', label: 'Wednesday' },
  { key: 'thursday', label: 'Thursday' },
  { key: 'friday', label: 'Friday' },
  { key: 'saturday', label: 'Saturday' },
  { key: 'sunday', label: 'Sunday' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

export default function ShopPage() {
  const table = useLocalTable<string, ShopRow>('shop', [])

  return (
    <ScreenShell
      title="Create Your Shop Time Table"
      subtitle="Plan your shop schedule"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <div className="flex gap-2">
          <Link
            to="/customers"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Customers
          </Link>
          <Link
            to="/partners"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Partners
          </Link>
        </div>
      }
    >
      <TableEditor<ShopRow>
        storageKey="shop"
        itemName="Shop"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No shop rows yet. Add your name, shop name, timings, and daily schedule above."
      />
    </ScreenShell>
  )
}
