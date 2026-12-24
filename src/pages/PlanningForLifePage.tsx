import { useEffect, useRef, useState } from 'react'
import { ScreenShell } from '../components/ScreenShell'
import { useLocalDoc } from '../storage'
import { useAlert } from '../alerts'

const FONTS = [
  'Arial',
  'Georgia',
  'Times New Roman',
  'Courier New',
  'Verdana',
  'Tahoma',
  'Trebuchet MS',
  'Inter',
]
const SIZES = [8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 32, 36, 40, 48, 56, 72]

export default function PlanningForLifePage() {
  const { html, save, savedAt } = useLocalDoc('planningForLife')
  const editorRef = useRef<HTMLDivElement>(null)
  const [dirty, setDirty] = useState(false)
  const [font, setFont] = useState('Arial')
  const [size, setSize] = useState(12)
  const { showAlert } = useAlert()

  useEffect(() => {
    if (editorRef.current && editorRef.current.innerHTML !== html) {
      editorRef.current.innerHTML = html || '<p><br></p>'
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  const exec = (command: string, value?: string) => {
    document.execCommand(command, false, value)
    editorRef.current?.focus()
  }

  const applyFont = (name: string) => {
    setFont(name)
    exec('fontName', name)
  }

  const applySize = (s: number) => {
    setSize(s)
    exec('fontSize', '7')
    // fontSize 7 then override via CSS on selection is unreliable; use heading-free approach
    const sel = window.getSelection()
    if (sel && !sel.isCollapsed) {
      document.execCommand('fontSize', false, '7')
      const spans = editorRef.current?.querySelectorAll('font[size="7"]')
      spans?.forEach((el) => {
        const span = document.createElement('span')
        span.style.fontSize = `${s}px`
        span.innerHTML = el.innerHTML
        el.replaceWith(span)
      })
    }
  }

  const handleNew = () =>
    showAlert({
      title: 'New Document',
      message: 'Do you want to create a new Life Planning document? This clears the current content.',
      kind: 'confirm',
      onConfirm: () => {
        if (editorRef.current) editorRef.current.innerHTML = '<p><br></p>'
        save('<p><br></p>')
        setDirty(false)
        showAlert({ title: 'New', message: 'Life Planning document created successfully.', kind: 'success' })
      },
    })

  const handleSave = () => {
    if (editorRef.current) {
      save(editorRef.current.innerHTML)
      setDirty(false)
      showAlert({ title: 'Saved', message: 'Life Planning saved successfully.', kind: 'success' })
    }
  }

  const btnCls =
    'rounded-lg border border-slate-200 px-3 py-1.5 text-sm font-medium text-slate-600 transition hover:border-brand-300 hover:bg-brand-50 hover:text-brand-700 active:scale-95'
  const selectCls =
    'rounded-lg border border-slate-300 bg-white px-2 py-1.5 text-sm text-slate-700 focus:border-brand-500 focus:outline-none'

  return (
    <ScreenShell
      title="Planning For Life"
      subtitle="Write, format, and save your life planning document"
      backTo="/menu"
      backLabel="Main Page"
      actions={
        <div className="flex items-center gap-2">
          {savedAt && !dirty && <span className="text-xs text-slate-400">Saved</span>}
          <button onClick={handleNew} className={btnCls}>
            New
          </button>
          <button
            onClick={handleSave}
            className="rounded-lg bg-brand-600 px-4 py-1.5 text-sm font-semibold text-white transition hover:bg-brand-700 active:scale-95"
          >
            Save
          </button>
        </div>
      }
    >
      <div className="rounded-2xl border border-slate-200 bg-white shadow-sm">
        <div className="flex flex-wrap items-center gap-2 border-b border-slate-100 px-4 py-3">
          <select value={font} onChange={(e) => applyFont(e.target.value)} className={selectCls} title="Font">
            {FONTS.map((f) => (
              <option key={f} value={f}>
                {f}
              </option>
            ))}
          </select>
          <select value={size} onChange={(e) => applySize(Number(e.target.value))} className={selectCls} title="Font size">
            {SIZES.map((s) => (
              <option key={s} value={s}>
                {s}
              </option>
            ))}
          </select>
          <div className="h-6 w-px bg-slate-200" />
          <button onClick={() => exec('bold')} className={`${btnCls} font-bold`} title="Bold">
            B
          </button>
          <button onClick={() => exec('italic')} className={`${btnCls} italic`} title="Italic">
            I
          </button>
          <button onClick={() => exec('underline')} className={`${btnCls} underline`} title="Underline">
            U
          </button>
          <div className="h-6 w-px bg-slate-200" />
          <button onClick={() => exec('justifyLeft')} className={btnCls} title="Align left">
            Left
          </button>
          <button onClick={() => exec('justifyCenter')} className={btnCls} title="Align center">
            Center
          </button>
          <button onClick={() => exec('justifyRight')} className={btnCls} title="Align right">
            Right
          </button>
          <div className="h-6 w-px bg-slate-200" />
          <label className="flex items-center gap-2 text-sm text-slate-600">
            Color
            <input
              type="color"
              onChange={(e) => exec('foreColor', e.target.value)}
              className="h-8 w-10 cursor-pointer rounded border border-slate-300"
              title="Text color"
            />
          </label>
        </div>
        <div
          ref={editorRef}
          contentEditable
          suppressContentEditableWarning
          onInput={() => setDirty(true)}
          className="min-h-[28rem] p-6 text-base leading-relaxed text-slate-800 outline-none"
        />
      </div>
    </ScreenShell>
  )
}
