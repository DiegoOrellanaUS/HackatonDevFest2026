import { CheckCircle2, CircleAlert, X } from 'lucide-react'

export function Toast({ message, tone = 'success', onClose }: {
  message: string
  tone?: 'success' | 'error'
  onClose: () => void
}) {
  const Icon = tone === 'success' ? CheckCircle2 : CircleAlert
  return (
    <div className={`toast toast--${tone}`} role={tone === 'error' ? 'alert' : 'status'}>
      <Icon size={20} aria-hidden="true" />
      <span>{message}</span>
      <button onClick={onClose} aria-label="Cerrar aviso"><X size={18} /></button>
    </div>
  )
}
