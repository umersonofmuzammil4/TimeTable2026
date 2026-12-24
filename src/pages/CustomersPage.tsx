import { useLocalTable } from '../storage'
import type { CustomerRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const fields: FieldDef<CustomerRow>[] = [
  { key: 'customerName', label: 'Customer Name' },
  { key: 'customerType', label: 'Customer Type' },
  { key: 'customerContactNumber', label: 'Customer Contact Number' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

export default function CustomersPage() {
  const table = useLocalTable<string, CustomerRow>('customers', [])

  return (
    <ScreenShell
      title="Create Daily Record of Your Customer"
      subtitle="Manage Your Complete Customer Schedule Easily"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <div className="flex gap-2">
          <Link
            to="/shop"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Shop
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
      <TableEditor<CustomerRow>
        storageKey="customers"
        itemName="Customers"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No customers yet. Add customer name, type, contact number, and notes above."
      />
    </ScreenShell>
  )
}
