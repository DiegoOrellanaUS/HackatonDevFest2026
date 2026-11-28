import type {
  Account,
  ApiHealth,
  Category,
  CreateReportInput,
  District,
  Neighborhood,
  Membership,
  RegisterNeighborInput,
  RegisterPresidentInput,
  RegisterMunicipalInput,
  Report,
  ReportHistoryItem,
  ReportStatus,
  Bid,
} from '../types/api'
import { CATEGORY_PRESETS } from '../constants/categories'

const API_BASE = (import.meta.env.VITE_API_BASE_URL || '/api').replace(/\/$/, '')

export class ApiError extends Error {
  readonly status: number

  constructor(message: string, status: number) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

async function request<T>(path: string, init?: RequestInit): Promise<T> {
  let response: Response
  try {
    response = await fetch(`${API_BASE}${path}`, {
      ...init,
      headers: { Accept: 'application/json', ...init?.headers },
    })
  } catch {
    throw new ApiError('No pudimos conectar con el servidor. Revisa que el backend esté encendido.', 0)
  }

  if (!response.ok) {
    const body = await response.text()
    let message = body
    try {
      const parsed = JSON.parse(body) as { detail?: string; title?: string; message?: string }
      message = parsed.detail || parsed.message || parsed.title || body
    } catch {
      // ASP.NET may return a plain text validation message.
    }
    throw new ApiError(message || `Error del servidor (${response.status}).`, response.status)
  }

  if (response.status === 204) return undefined as T
  return (await response.json()) as T
}

export const api = {
  health: () => request<ApiHealth>('/health'),
  categories: () => request<{ id: number; nombre: string }[]>('/catalogos/categorias-reportes'),
  statuses: () => request<{ id: number; nombre: string; color?: string }[]>('/catalogos/estados-reportes'),
  districts: () => request<District[]>('/catalogos/distritos'),
  neighborhoods: () => request<Neighborhood[]>('/barrios'),
  reports: (filters: { barrioId?: number; categoriaId?: number; estadoReporteId?: number; usuarioId?: number; autorId?: number; search?: string } = {}) => {
    const query = new URLSearchParams()
    if (filters.barrioId) query.set('barrioId', String(filters.barrioId))
    if (filters.categoriaId) query.set('categoriaId', String(filters.categoriaId))
    if (filters.estadoReporteId) query.set('estadoReporteId', String(filters.estadoReporteId))
    if (filters.usuarioId) query.set('usuarioId', String(filters.usuarioId))
    if (filters.autorId) query.set('autorId', String(filters.autorId))
    return request<Report[]>(`/reportes${query.size ? `?${query}` : ''}`)
  },
  createReport: (input: CreateReportInput) => request<Report>('/reportes', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  }),
  uploadEvidence: async (file: File) => {
    const form = new FormData()
    form.append('archivo', file)
    return request<{ archivoUrl: string; tipoMime: string }>('/evidencias', { method: 'POST', body: form })
  },
  vote: (reportId: number, userId: number, active: boolean) => request<void>(`/reportes/${reportId}/votos${active ? '' : `/${userId}`}`, {
    method: active ? 'PUT' : 'DELETE',
    ...(active ? { headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ usuarioId: userId }) } : {}),
  }),
  reportHistory: (reportId: number) => request<ReportHistoryItem[]>(`/reportes/${reportId}/historial`),
  changeReportStatus: (reportId: number, estadoReporteId: number, usuarioResponsableId: number) => request<Report>(`/reportes/${reportId}/estado`, {
    method: 'POST', headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ estadoReporteId, usuarioResponsableId }),
  }),
  registerNeighbor: (input: RegisterNeighborInput) => request<Account>('/cuentas/vecinos', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(input),
  }),
  registerPresident: (input: RegisterPresidentInput) => request<Account>('/cuentas/presidentes', {
    method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(input),
  }),
  registerMunicipal: (input: RegisterMunicipalInput) => request<Account>('/cuentas/alcaldia', {
    method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(input),
  }),
  createPresidentCode: (barrioId: number) => request<{ codigoId: number; codigo: string; fechaExpiracion: string }>(`/barrios/${barrioId}/codigos-presidente`, { method: 'POST' }),
  memberships: (barrioId: number, state = 'PENDIENTE') => request<Membership[]>(`/membresias/barrios/${barrioId}?estado=${encodeURIComponent(state)}`),
  resolveMembership: (barrioId: number, userId: number, state: 'APROBADO' | 'RECHAZADO', approverId: number) => request<Membership>(`/membresias/${barrioId}/${userId}/resolver`, {
    method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ estado: state, aprobadoPorUsuarioId: approverId }),
  }),
  account: (userId: number) => request<Account>(`/cuentas/${userId}`),
  login: (username: string, password: string) => request<Account>('/cuentas/iniciar-sesion', {
    method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify({ username, password }),
  }),
  logout: () => request<void>('/cuentas/cerrar-sesion', { method: 'POST' }),
  submitBid: (reportId: number, presupuesto: number, cv: File) => {
    const form = new FormData()
    form.set('presupuesto', String(presupuesto))
    form.set('cv', cv)
    return request<Bid>(`/licitaciones/reporte/${reportId}`, { method: 'POST', body: form })
  },
  bids: () => request<Bid[]>('/licitaciones'),
  resolveBid: (id: number, decision: 'APROBAR' | 'RECHAZAR') => request<void>(`/licitaciones/${id}/resolver`, { method: 'PUT', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(decision) }),
  finishBid: (id: number) => request<void>(`/licitaciones/${id}/concluir`, { method: 'PUT' }),
  cvUrl: (id: number) => `${API_BASE}/licitaciones/${id}/cv`,
}

export function normalizeCategories(items: { id?: number; categoriaId?: number; nombre: string }[]): Category[] {
  const byName = new Map(items.map((item) => [item.nombre.toLocaleLowerCase(), item]))
  return [
    ...CATEGORY_PRESETS.flatMap((preset) => {
      const source = byName.get(preset.name.toLocaleLowerCase())
      return source ? [{ ...preset, id: source.id ?? source.categoriaId ?? 0 }] : []
    }),
    ...items
      .filter((item) => !CATEGORY_PRESETS.some((preset) => preset.name.toLocaleLowerCase() === item.nombre.toLocaleLowerCase()))
      .map((item) => ({ id: item.id ?? item.categoriaId ?? 0, name: item.nombre, icon: 'other', tone: 'slate' })),
  ]
}

export function normalizeStatuses(items: { id?: number; estadoReporteId?: number; nombre: string; color?: string; colorHex?: string }[]): ReportStatus[] {
  return items.map((item) => ({
    id: item.id ?? item.estadoReporteId ?? 0,
    name: item.nombre,
    color: item.color ?? item.colorHex ?? '#64748b',
  }))
}
