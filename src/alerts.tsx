import { createContext, useCallback, useContext, useState, type ReactNode } from 'react'

type AlertKind = 'success' | 'error' | 'warning' | 'info' | 'confirm'

interface AlertOptions {
  title: string
  message: string
  kind: AlertKind
  onConfirm?: () => void
}

interface AlertContextValue {
  showAlert: (options: AlertOptions) => void
}

const AlertContext = createContext<AlertContextValue>({ showAlert: () => {} })

export function useAlert() {
  return useContext(AlertContext)
}

const kindStyles: Record<AlertKind, { icon: string; accent: string }> = {
  success: { icon: '✓', accent: 'bg-emerald-500' },
  error: { icon: '✕', accent: 'bg-red-500' },
  warning: { icon: '!', accent: 'bg-amber-500' },
  info: { icon: 'i', accent: 'bg-sky-500' },
  confirm: { icon: '?', accent: 'bg-brand-500' },
}

export function AlertProvider({ children }: { children: ReactNode }) {
  const [alert, setAlert] = useState<AlertOptions | null>(null)

  const showAlert = useCallback((options: AlertOptions) => setAlert(options), [])

  const close = () => setAlert(null)

  const confirm = () => {
    alert?.onConfirm?.()
    close()
  }

  const style = alert ? kindStyles[alert.kind] : null

  return (
    <AlertContext.Provider value={{ showAlert }}>
      {children}
      {alert && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center bg-slate-900/50 p-4 backdrop-blur-sm"
          role="dialog"
          aria-modal="true"
        >
          <div className="w-full max-w-sm rounded-2xl bg-white shadow-2xl animate-[alertIn_180ms_ease-out]">
            <div className="flex items-start gap-4 p-6">
              <div
                className={`flex h-10 w-10 flex-none items-center justify-center rounded-full text-lg font-bold text-white ${style?.accent}`}
              >
                {style?.icon}
              </div>
              <div className="min-w-0">
                <h3 className="text-base font-semibold text-slate-900">{alert.title}</h3>
                <p className="mt-1 text-sm leading-relaxed text-slate-600">{alert.message}</p>
              </div>
            </div>
            <div className="flex justify-end gap-3 border-t border-slate-100 px-6 py-4">
              {alert.kind === 'confirm' ? (
                <>
                  <button
                    onClick={close}
                    className="rounded-lg px-4 py-2 text-sm font-medium text-slate-600 transition hover:bg-slate-100"
                  >
                    No
                  </button>
                  <button
                    onClick={confirm}
                    className="rounded-lg bg-brand-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-brand-700"
                  >
                    Yes
                  </button>
                </>
              ) : (
                <button
                  onClick={close}
                  className="rounded-lg bg-brand-600 px-4 py-2 text-sm font-semibold text-white transition hover:bg-brand-700"
                >
                  OK
                </button>
              )}
            </div>
          </div>
        </div>
      )}
      <style>{`@keyframes alertIn { from { opacity: 0; transform: scale(0.96) } to { opacity: 1; transform: scale(1) } }`}</style>
    </AlertContext.Provider>
  )
}
