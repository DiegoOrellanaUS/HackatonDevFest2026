import { useMemo, useState } from 'react'
import { List, Map as MapIcon, SlidersHorizontal } from 'lucide-react'
import type { Category, Report, ReportStatus } from '../../types/api'
import { MapCanvas } from './MapCanvas'
import { ReportFilters } from '../molecules/ReportFilters'
import { ReportCard } from '../molecules/ReportCard'

export function ReportExplorer({
  reports,
  categories,
  statuses,
  loading,
  error,
  onRetry,
  myUserId,
  title = 'Lo que pasa cerca de ti',
  compact = false,
  userId,
  onRequireAccount,
  onVote,
}: {
  reports: Report[]
  categories: Category[]
  statuses: ReportStatus[]
  loading: boolean
  error: string | null
  onRetry: () => void
  myUserId?: number
  title?: string
  compact?: boolean
  userId: number | null
  onRequireAccount: () => void
  onVote: (reportId: number) => Promise<void>
}) {
  const [mode, setMode] = useState<'map' | 'list'>('map')
  const [categoryId, setCategoryId] = useState<number | null>(null)
  const [statusId, setStatusId] = useState<number | null>(null)
  const [search, setSearch] = useState('')

  const filtered = useMemo(() => reports.filter((report) => {
    const matchesCategory = !categoryId || report.categoriaId === categoryId
    const matchesStatus = !statusId || statuses.find((status) => status.id === statusId)?.name === report.estado
    const term = search.trim().toLocaleLowerCase()
    const matchesSearch = !term || `${report.titulo} ${report.descripcion} ${report.categoria}`.toLocaleLowerCase().includes(term)
    const matchesUser = !myUserId || report.usuarioAutorId === myUserId
    return matchesCategory && matchesStatus && matchesSearch && matchesUser
  }), [reports, categoryId, statusId, statuses, search, myUserId])

  return (
    <section className={`report-explorer${compact ? ' report-explorer--compact' : ''}`} aria-labelledby="explorer-title">
      <div className="section-heading">
        <div><span className="eyebrow">La ciudad, entre todos</span><h2 id="explorer-title">{title}</h2></div>
        <span className="results-count">{filtered.length} {filtered.length === 1 ? 'reporte' : 'reportes'}</span>
      </div>
      <div className="explorer-toolbar">
        <div className="view-switch" role="tablist" aria-label="Vista de reportes">
          <button role="tab" aria-selected={mode === 'map'} className={mode === 'map' ? 'is-active' : ''} onClick={() => setMode('map')}><MapIcon size={16} />Mapa</button>
          <button role="tab" aria-selected={mode === 'list'} className={mode === 'list' ? 'is-active' : ''} onClick={() => setMode('list')}><List size={16} />Lista</button>
        </div>
        <ReportFilters categories={categories} statuses={statuses} categoryId={categoryId} statusId={statusId} search={search}
          onCategory={setCategoryId} onStatus={setStatusId} onSearch={setSearch} />
      </div>

      {error && <div className="data-notice" role="status"><span className="data-notice__icon"><SlidersHorizontal size={18} /></span>
        <div><strong>No pudimos cargar los reportes</strong><p>{error}</p></div><button onClick={onRetry}>Reintentar</button></div>}

      {loading ? <div className="loading-panel"><span className="spinner" />Cargando reportes de Tarija…</div> : mode === 'map' ?
        filtered.length > 0 ? <div className="explorer-map-layout">
          <MapCanvas reports={filtered} className="explorer-map" />
          <div className="explorer-map-layout__list" aria-label="Reportes visibles en el mapa">
            {filtered.slice(0, 3).map((report) => <ReportCard key={report.reporteId} report={report} userId={userId} onRequireAccount={onRequireAccount} onVote={onVote} />)}
            {filtered.length > 3 && <button className="show-more" onClick={() => setMode('list')}>Ver los {filtered.length} reportes <span>→</span></button>}
          </div>
        </div> : <>
          <MapCanvas reports={[]} className="explorer-map explorer-map--empty" />
          <div className="empty-state empty-state--compact"><span className="empty-state__icon"><MapIcon size={24} /></span><h3>Sé el primero en reportar</h3>
            <p>{error ? 'Cuando el servicio esté disponible, aquí verás los reportes de tu comunidad.' : 'Todavía no hay reportes con estos filtros. Tu comunidad puede empezar aquí.'}</p></div>
        </> : filtered.length === 0 ?
          <div className="empty-state"><span className="empty-state__icon"><MapIcon size={24} /></span><h3>Sé el primero en reportar</h3>
            <p>{error ? 'Cuando el servicio esté disponible, aquí verás los reportes de tu comunidad.' : 'Todavía no hay reportes con estos filtros. Tu comunidad puede empezar aquí.'}</p></div> :
          <div className="report-grid">{filtered.map((report) => <ReportCard key={report.reporteId} report={report} userId={userId} onRequireAccount={onRequireAccount} onVote={onVote} />)}</div>}
    </section>
  )
}
