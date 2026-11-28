import { Check, CircleAlert, Clock3, Search, Wrench, X } from 'lucide-react'
import { STATUS_META } from '../../constants/categories'

const statusIcons = {
  clock: Clock3,
  check: Check,
  search: Search,
  tools: Wrench,
  close: X,
} as const

export function StatusBadge({ status, color }: { status: string | null; color?: string | null }) {
  const meta = STATUS_META[status ?? ''] ?? { label: 'Sin estado', icon: 'clock', tone: 'pending' }
  const Icon = statusIcons[meta.icon as keyof typeof statusIcons] ?? CircleAlert
  return (
    <span className={`status-badge status-badge--${meta.tone}`} style={color ? { '--status-accent': color } as React.CSSProperties : undefined}>
      <Icon size={14} strokeWidth={2.4} aria-hidden="true" />
      <span>{meta.label}</span>
    </span>
  )
}
