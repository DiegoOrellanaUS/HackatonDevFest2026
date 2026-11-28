export type ApiHealth = {
  api: 'ok' | 'unavailable'
  database: 'ok' | 'unavailable'
  checkedAt: string
}

export type Category = { id: number; name: string; icon: string; tone: string }

export type ReportStatus = {
  id: number
  name: string
  color: string
}

export type Report = {
  reporteId: number
  titulo: string
  descripcion: string
  latitud: number
  longitud: number
  fechaCreacion: string
  barrioId: number
  usuarioAutorId: number
  categoriaId: number
  categoria: string
  estado: string | null
  colorEstado: string | null
  totalVotos: number
  usuarioVoto: boolean
}

export type ReportHistoryItem = { fechaCambio: string; estado: string; color: string; usuarioResponsableId: number }

export type CreateReportInput = {
  titulo: string
  descripcion: string
  latitud: number
  longitud: number
  barrioId: number
  usuarioAutorId: number
  categoriaId: number
  evidencias: { archivoUrl: string; tipoMime: string }[]
}

export type District = { distritoId: number; nombre: string }
export type Neighborhood = { barrioId: number; nombre: string; distritoId: number; poligonoGeojson: string | null }

export type RegisterNeighborInput = {
  ci: string
  nombres: string
  apellidos: string
  fechaNacimiento: string | null
  username: string
  password: string
  direccion: { calleAvenida: string; numeroPuerta: string; referencia: string }
  barrioId: number
}
export type RegisterPresidentInput = Omit<RegisterNeighborInput, 'barrioId'> & { codigoInvitacion: string }
export type RegisterMunicipalInput = Omit<RegisterNeighborInput, 'barrioId'> & { codigoAcceso: string }

export type Account = { usuarioId: number; username: string; personaId: number; rol: string; barrioId: number | null; estadoMembresia?: string | null }
export type Membership = { usuarioId: number; barrioId: number; estado: string; fechaAprobacion: string | null; username: string | null; nombreVecino: string | null }
export type Bid = { licitacionId: number; reporteId: number; tituloReporte: string; usuarioId: number; username: string; presupuesto: number; estado: string; fechaCreacion: string }
