import type { ButtonHTMLAttributes, PropsWithChildren } from 'react'

type Props = PropsWithChildren<ButtonHTMLAttributes<HTMLButtonElement> & {
  variant?: 'primary' | 'secondary' | 'quiet' | 'danger'
  size?: 'normal' | 'large' | 'small'
  icon?: React.ReactNode
}>

export function Button({ children, variant = 'primary', size = 'normal', icon, className = '', ...props }: Props) {
  return (
    <button className={`button button--${variant} button--${size} ${className}`.trim()} {...props}>
      {icon}<span>{children}</span>
    </button>
  )
}
