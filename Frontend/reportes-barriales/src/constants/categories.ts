import type { Category } from '../types/api'

export const CATEGORY_PRESETS: Omit<Category, 'id'>[] = [
  { name: 'Bacheo y Vialidad', icon: 'construction', tone: 'amber' },
  { name: 'Recojo de Basura y Limpieza', icon: 'trash', tone: 'green' },
  { name: 'Alumbrado Público', icon: 'light', tone: 'yellow' },
  { name: 'Agua Potable y Alcantarillado', icon: 'water', tone: 'blue' },
  { name: 'Áreas Verdes y Parques', icon: 'park', tone: 'mint' },
  { name: 'Seguridad Ciudadana', icon: 'shield', tone: 'rose' },
]

export const STATUS_META: Record<string, { label: string; icon: string; tone: string }> = {
  PENDIENTE: { label: 'Pendiente', icon: 'clock', tone: 'pending' },
  AVALADO_BARRIO: { label: 'Avalado por el barrio', icon: 'check', tone: 'review' },
  EN_REVISION_POA: { label: 'En revisión', icon: 'search', tone: 'progress' },
  PROYECTO_APROBADO: { label: 'En ejecución', icon: 'tools', tone: 'progress' },
  RESUELTO: { label: 'Resuelto', icon: 'check', tone: 'resolved' },
  RECHAZADO: { label: 'Rechazado', icon: 'close', tone: 'rejected' },
}

export const TARIJA_CENTER: [number, number] = [-21.5355, -64.7296]
