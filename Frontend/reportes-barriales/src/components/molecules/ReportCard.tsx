import { ArrowUpRight, BriefcaseBusiness, Heart, MapPin, Route } from 'lucide-react'
import { useState } from 'react'
import { api } from '../../api/client'
import type { Report, ReportHistoryItem } from '../../types/api'
import { STATUS_META } from '../../constants/categories'
import { CategoryIcon } from '../atoms/CategoryIcon'
import { StatusBadge } from '../atoms/StatusBadge'

const categoryIcons: Record<string, string> = {
  'Bacheo y Vialidad': 'construction',
  'Recojo de Basura y Limpieza': 'trash',
  'Alumbrado Público': 'light',
  'Agua Potable y Alcantarillado': 'water',
  'Áreas Verdes y Parques': 'park',
  'Seguridad Ciudadana': 'shield',
}

export function ReportCard({ report, onOpen, userId = null, onRequireAccount, onVote }: {
  report: Report
  onOpen?: () => void
  userId?: number | null
  onRequireAccount?: () => void
  onVote?: (reportId: number) => Promise<void>
}) {
  const [historyOpen, setHistoryOpen] = useState(false)
  const [history, setHistory] = useState<ReportHistoryItem[] | null>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [bidOpen, setBidOpen] = useState(false)
  const [budget, setBudget] = useState('')
  const [cv, setCv] = useState<File | null>(null)
  const [bidMessage, setBidMessage] = useState('')
  const status = STATUS_META[report.estado ?? '']
  const date = new Intl.DateTimeFormat('es-BO', { day: 'numeric', month: 'short' }).format(new Date(report.fechaCreacion))

  return (
    <article className="report-card">
      <div className="report-card__category">
        <span className="report-card__category-icon"><CategoryIcon name={categoryIcons[report.categoria] ?? 'other'} size={16} /></span>
        <span>{report.categoria}</span>
        <span className="report-card__dot" aria-hidden="true">·</span>
        <time dateTime={report.fechaCreacion}>{date}</time>
      </div>
      <h3>{report.titulo}</h3>
      <p>{report.descripcion}</p>
      <div className="report-card__footer">
        <StatusBadge status={report.estado} color={report.colorEstado} />
        <span className="report-card__location"><MapPin size={14} aria-hidden="true" /> Barrio #{report.barrioId}</span>
        {onOpen && <button className="icon-link" onClick={onOpen} aria-label={`Ver ${report.titulo}`}><ArrowUpRight size={18} /></button>}
      </div>
      <div className="report-card__actions">
        <button className={`report-vote${report.usuarioVoto ? ' is-active' : ''}`} aria-pressed={report.usuarioVoto} disabled={busy}
          onClick={async () => {
            if (!userId) { onRequireAccount?.(); return }
            if (!onVote) return
            setBusy(true); setError('')
            try { await onVote(report.reporteId) } catch (cause) { setError(cause instanceof Error ? cause.message : 'No pudimos guardar tu apoyo.') }
            finally { setBusy(false) }
          }}>
          <Heart size={16} fill={report.usuarioVoto ? 'currentColor' : 'none'} aria-hidden="true" />
          <span>{report.totalVotos ?? 0} apoyos</span>
        </button>
        <button className="report-history-toggle" aria-expanded={historyOpen} onClick={async () => {
          const next = !historyOpen
          setHistoryOpen(next)
          if (next && history === null) {
            try { setHistory(await api.reportHistory(report.reporteId)) }
            catch { setHistory([]); setError('No pudimos cargar el historial.') }
          }
        }}><Route size={15} aria-hidden="true" /> Seguimiento</button>
        <button className="report-history-toggle" aria-expanded={bidOpen} onClick={() => {
          if (!userId) { onRequireAccount?.(); return }
          setBidOpen((open) => !open); setBidMessage('')
        }}><BriefcaseBusiness size={15} aria-hidden="true" /> Ofrecer reparación</button>
      </div>
      {bidOpen && <form className="bid-form" onSubmit={async (event) => {
        event.preventDefault(); setBusy(true); setError(''); setBidMessage('')
        try {
          if (!cv) throw new Error('Adjunta tu CV en PDF o Word.')
          await api.submitBid(report.reporteId, Number(budget), cv)
          setBidMessage('Licitación enviada. La Alcaldía revisará tu presupuesto y CV.')
          setBidOpen(false)
        } catch (cause) { setError(cause instanceof Error ? cause.message : 'No pudimos enviar la licitación.') }
        finally { setBusy(false) }
      }}>
        <strong>Presentar licitación para este problema</strong>
        <label>Presupuesto (Bs)<input type="number" min="1" step="0.01" required value={budget} onChange={(event) => setBudget(event.target.value)} /></label>
        <label>Currículum (PDF o Word, máximo 5 MB)<input type="file" accept="application/pdf,.pdf,.doc,application/msword,.docx,application/vnd.openxmlformats-officedocument.wordprocessingml.document" required onChange={(event) => setCv(event.target.files?.[0] ?? null)} /></label>
        <button type="submit" disabled={busy}>{busy ? 'Enviando…' : 'Enviar mi licitación'}</button>
      </form>}
      {bidMessage && <p className="report-card__success" role="status">{bidMessage}</p>}
      {error && <p className="report-card__error" role="status">{error}</p>}
      {historyOpen && <ol className="report-timeline" aria-label={`Historial de ${report.titulo}`}>
        {history === null ? <li className="report-timeline__loading">Cargando historial…</li> : history.length === 0 ? <li>Sin movimientos registrados.</li> : history.map((item, index) => (
          <li key={`${item.fechaCambio}-${index}`}>
            <span className="report-timeline__marker" style={{ backgroundColor: item.color }} />
            <strong>{item.estado.replaceAll('_', ' ')}</strong>
            <time dateTime={item.fechaCambio}>{new Intl.DateTimeFormat('es-BO', { dateStyle: 'medium', timeStyle: 'short' }).format(new Date(item.fechaCambio))}</time>
          </li>
        ))}
      </ol>}
      {status?.tone === 'resolved' && <span className="sr-only">Este reporte está resuelto.</span>}
    </article>
  )
}
