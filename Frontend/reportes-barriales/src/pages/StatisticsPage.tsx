import { ArrowUpRight, Check, CircleDot, Clock3, MapPinned } from 'lucide-react'
import type { Category, Report } from '../types/api'

export function StatisticsPage({ reports, categories, loading, error }: {
  reports: Report[]
  categories: Category[]
  loading: boolean
  error: string | null
}) {
  const resolved = reports.filter((report) => report.estado === 'RESUELTO').length
  const pending = reports.filter((report) => report.estado === 'PENDIENTE').length
  const inProgress = reports.filter((report) => report.estado && !['PENDIENTE', 'RESUELTO', 'RECHAZADO'].includes(report.estado)).length
  const byCategory = categories.map((category) => ({
    ...category,
    count: reports.filter((report) => report.categoriaId === category.id).length,
  })).sort((a, b) => b.count - a.count)
  const max = Math.max(1, ...byCategory.map((item) => item.count))

  return <div className="content-section statistics-page">
    <div className="page-intro"><span className="eyebrow">Datos de participación</span><h1>Tarija en cifras<span>.</span></h1>
      <p>Un vistazo a los reportes y al trabajo de nuestra comunidad.</p></div>
    {error && <div className="data-notice" role="status"><span className="data-notice__icon"><MapPinned size={18} /></span><div><strong>Estadísticas sin conexión</strong><p>Los totales aparecerán cuando la base de datos esté disponible.</p></div></div>}
    <div className="metric-grid">
      <article className="metric-card metric-card--dark"><span className="metric-card__icon"><MapPinned size={19} /></span><span className="metric-card__label">Reportes recibidos</span><strong>{loading || error ? '—' : reports.length}</strong><span className="metric-card__foot">En toda la ciudad</span></article>
      <article className="metric-card"><span className="metric-card__icon metric-card__icon--blue"><Clock3 size={19} /></span><span className="metric-card__label">Pendientes</span><strong>{loading || error ? '—' : pending}</strong><span className="metric-card__foot">Esperan revisión</span></article>
      <article className="metric-card"><span className="metric-card__icon metric-card__icon--amber"><CircleDot size={19} /></span><span className="metric-card__label">En gestión</span><strong>{loading || error ? '—' : inProgress}</strong><span className="metric-card__foot">En seguimiento</span></article>
      <article className="metric-card metric-card--green"><span className="metric-card__icon"><Check size={19} /></span><span className="metric-card__label">Resueltos</span><strong>{loading || error ? '—' : resolved}</strong><span className="metric-card__foot">Problemas atendidos</span></article>
    </div>
    <section className="category-stats">
      <header><div><span className="eyebrow">¿Qué necesita atención?</span><h2>Reportes por categoría</h2></div><span className="category-stats__total">{error ? '—' : reports.length} total <ArrowUpRight size={15} /></span></header>
      {error ? <div className="stats-empty">Conecta la base de datos para ver el desglose por categoría.</div> : byCategory.map((item) => <div className="bar-row" key={item.id}>
        <div className="bar-row__label"><span>{item.name}</span><strong>{item.count}</strong></div>
        <div className="bar-track"><span className={`bar-fill bar-fill--${item.tone}`} style={{ width: `${(item.count / max) * 100}%` }} /></div>
      </div>)}
    </section>
    <p className="stats-footnote">Los datos se calculan con los reportes registrados en el sistema. No mostramos cifras de ejemplo.</p>
  </div>
}
