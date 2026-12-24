import { useLocalTable } from '../storage'
import type { PartnerRow } from '../types'
import { TableEditor, type FieldDef } from '../components/TableEditor'
import { ScreenShell } from '../components/ScreenShell'
import { Link } from 'react-router-dom'

const fields: FieldDef<PartnerRow>[] = [
  { key: 'partnerId', label: 'Partner ID' },
  { key: 'partnerName', label: 'Partner Name' },
  { key: 'partnerAddress', label: 'Partner Address' },
  { key: 'partnerContactNumber', label: 'Partner Contact Number' },
  { key: 'days', label: 'Days' },
  { key: 'notes', label: 'Notes', type: 'textarea' },
]

export default function PartnersPage() {
  const table = useLocalTable<string, PartnerRow>('partners', [])

  return (
    <ScreenShell
      title="Create Partner Time Table"
      subtitle="Manage Your Complete Partner Schedule Easily"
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
            to="/customers"
            className="rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700"
          >
            Customers
          </Link>
        </div>
      }
    >
      <TableEditor<PartnerRow>
        storageKey="partners"
        itemName="Partners"
        fields={fields}
        rows={table.rows}
        add={table.add}
        update={table.update}
        remove={table.remove}
        clear={table.clear}
        markSaved={table.markSaved}
        emptyMessage="No partners yet. Add partner ID, name, address, contact, and days above."
      />
    </ScreenShell>
  )
}
