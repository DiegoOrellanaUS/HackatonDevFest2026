import { MapPin } from 'lucide-react'

export function BrandMark() {
  return (
    <a className="brand-mark" href="#inicio" aria-label="Reporta Tarija, ir al inicio">
      <span className="brand-mark__icon"><MapPin size={19} fill="currentColor" strokeWidth={2.4} /></span>
      <span className="brand-mark__text">reporta<span>tarija</span></span>
    </a>
  )
}
