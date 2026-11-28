import { BriefcaseBusiness, Bus, Construction, Droplets, Leaf, Lightbulb, Shield, Trash2 } from 'lucide-react'
import type { LucideIcon } from 'lucide-react'

const icons: Record<string, LucideIcon> = {
  construction: Construction,
  trash: Trash2,
  light: Lightbulb,
  water: Droplets,
  park: Leaf,
  shield: Shield,
  other: BriefcaseBusiness,
  road: Bus,
}

export function CategoryIcon({ name, size = 21 }: { name: string; size?: number }) {
  const Icon = icons[name] ?? BriefcaseBusiness
  return <Icon size={size} strokeWidth={1.9} aria-hidden="true" />
}
