export function Avatar({ initials, size = 'normal' }: { initials: string; size?: 'normal' | 'large' }) {
  return <span className={`avatar avatar--${size}`} aria-hidden="true">{initials}</span>
}
