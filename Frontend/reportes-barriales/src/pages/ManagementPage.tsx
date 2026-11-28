import { useEffect, useState } from 'react'
import { AlertTriangle, Check, ClipboardList, Copy, KeyRound, LoaderCircle, UserRoundCheck } from 'lucide-react'
import { api } from '../api/client'
import type { Account, Bid, Membership, Neighborhood, Report, ReportStatus } from '../types/api'
import { StatusBadge } from '../components/atoms/StatusBadge'

export function ManagementPage({ reports, statuses, account, neighborhoods, onChanged }: {
  reports: Report[]
  statuses: ReportStatus[]
  account: Account
  neighborhoods: Neighborhood[]
  onChanged: () => void
}) {
  const [busyId, setBusyId] = useState<number | null>(null)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [selectedBarrioId, setSelectedBarrioId] = useState<number | null>(account.barrioId ?? neighborhoods[0]?.barrioId ?? null)
  const [inviteCode, setInviteCode] = useState('')
  const [inviteBusy, setInviteBusy] = useState(false)
  const [memberships, setMemberships] = useState<Membership[]>([])
  const [membershipsError, setMembershipsError] = useState('')
  const [membershipsLoading, setMembershipsLoading] = useState(true)
  const [memberBusyId, setMemberBusyId] = useState<number | null>(null)
  const [bids, setBids] = useState<Bid[]>([])
  const [bidError, setBidError] = useState('')
  const [bidBusyId, setBidBusyId] = useState<number | null>(null)
  const canChangeStatus = ['ADMINISTRADOR', 'PRESIDENTE_BARRIO', 'TECNICO_ALCALDIA'].includes(account.rol)

  useEffect(() => {
    if (!['TECNICO_ALCALDIA', 'ADMINISTRADOR'].includes(account.rol)) return
    void api.bids().then(setBids).catch((cause) => setBidError(cause instanceof Error ? cause.message : 'No pudimos cargar licitaciones.'))
  }, [account.rol])

  async function resolveBid(id: number, decision: 'APROBAR' | 'RECHAZAR') {
    setBidBusyId(id); setBidError('')
    try { await api.resolveBid(id, decision); setBids(await api.bids()); setMessage(decision === 'APROBAR' ? 'Licitación aprobada; las demás propuestas del reporte fueron rechazadas.' : 'Licitación rechazada.') }
    catch (cause) { setBidError(cause instanceof Error ? cause.message : 'No pudimos resolver la licitación.') }
    finally { setBidBusyId(null) }
  }

  async function finishBid(id: number) {
    setBidBusyId(id); setBidError('')
    try { await api.finishBid(id); setBids(await api.bids()); setMessage('Trabajo concluido. El reporte ahora aparece como resuelto en el mapa.'); onChanged() }
    catch (cause) { setBidError(cause instanceof Error ? cause.message : 'No pudimos concluir el trabajo.') }
    finally { setBidBusyId(null) }
  }

  useEffect(() => {
    if (account.rol !== 'PRESIDENTE_BARRIO' || !account.barrioId) return
    let active = true
    void api.memberships(account.barrioId).then((items) => {
      if (active) setMemberships(items)
    }).catch((cause) => {
      if (active) setMembershipsError(cause instanceof Error ? cause.message : 'No pudimos cargar las solicitudes.')
    }).finally(() => { if (active) setMembershipsLoading(false) })
    return () => { active = false }
  }, [account.barrioId, account.rol])

  async function updateStatus(report: Report, statusId: number) {
    setBusyId(report.reporteId)
    setMessage('')
    setError('')
    try {
      await api.changeReportStatus(report.reporteId, statusId, account.usuarioId)
      setMessage(`Estado actualizado: ${report.titulo}`)
      onChanged()
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'No pudimos actualizar el estado.')
    } finally { setBusyId(null) }
  }

  async function generateInvite() {
    if (!selectedBarrioId) return
    setInviteBusy(true)
    setError('')
    setInviteCode('')
    try {
      const invitation = await api.createPresidentCode(selectedBarrioId)
      setInviteCode(invitation.codigo)
      setMessage(`Invitación válida hasta ${new Intl.DateTimeFormat('es-BO', { dateStyle: 'medium' }).format(new Date(invitation.fechaExpiracion))}.`)
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'No pudimos generar el código.')
    } finally { setInviteBusy(false) }
  }

  async function resolveMembership(userId: number, state: 'APROBADO' | 'RECHAZADO') {
    if (!account.barrioId) return
    setMemberBusyId(userId)
    setMembershipsError('')
    try {
      await api.resolveMembership(account.barrioId, userId, state, account.usuarioId)
      setMemberships((current) => current.filter((item) => item.usuarioId !== userId))
      setMessage(state === 'APROBADO' ? 'Solicitud aprobada. El vecino ya puede enviar reportes.' : 'Solicitud rechazada.')
    } catch (cause) {
      setMembershipsError(cause instanceof Error ? cause.message : 'No pudimos resolver la solicitud.')
    } finally { setMemberBusyId(null) }
  }

  return <div className="content-section management-page">
    <div className="page-intro"><span className="eyebrow">Herramientas de gestión</span><h1>Bandeja de reportes<span>.</span></h1>
      <p>Actualiza el avance para que cada vecino pueda seguir la atención de su reporte.</p></div>
    {message && <p className="management-feedback management-feedback--success" role="status"><Check size={16} />{message}</p>}
    {error && <p className="management-feedback management-feedback--error" role="alert"><AlertTriangle size={16} />{error}</p>}
    {!canChangeStatus && <p className="management-feedback management-feedback--error" role="alert">Tu rol no permite cambiar estados.</p>}
    {account.rol === 'PRESIDENTE_BARRIO' && <section className="membership-review" aria-labelledby="membership-title">
      <header><div><span className="eyebrow">Solicitudes de acceso</span><h2 id="membership-title">Vecinos de tu barrio</h2></div><span className="results-count">{memberships.length} pendientes</span></header>
      {membershipsError && <p className="management-feedback management-feedback--error" role="alert"><AlertTriangle size={16} />{membershipsError}</p>}
      {membershipsLoading ? <p className="membership-review__empty">Cargando solicitudes…</p> : !membershipsError && memberships.length === 0 ? <p className="membership-review__empty">No hay solicitudes pendientes por ahora.</p> :
        <ul className="membership-review__list">{memberships.map((membership) => <li key={membership.usuarioId}>
          <span className="membership-review__avatar"><UserRoundCheck size={19} /></span>
          <span className="membership-review__person"><strong>{membership.nombreVecino || membership.username || `Vecino #${membership.usuarioId}`}</strong><small>@{membership.username} · Solicitud pendiente</small></span>
          <span className="membership-review__actions">
            <button type="button" disabled={memberBusyId === membership.usuarioId} onClick={() => void resolveMembership(membership.usuarioId, 'APROBADO')}>Aprobar</button>
            <button type="button" className="membership-review__reject" disabled={memberBusyId === membership.usuarioId} onClick={() => void resolveMembership(membership.usuarioId, 'RECHAZADO')}>Rechazar</button>
          </span>
          {memberBusyId === membership.usuarioId && <LoaderCircle className="spin" size={16} aria-label="Guardando" />}
        </li>)}</ul>}
    </section>}
    {['TECNICO_ALCALDIA', 'ADMINISTRADOR'].includes(account.rol) && <section className="membership-review" aria-labelledby="bids-title">
      <header><div><span className="eyebrow">Propuestas vecinales</span><h2 id="bids-title">Licitaciones de reparación</h2></div><span className="results-count">{bids.length} propuestas</span></header>
      {bidError && <p className="management-feedback management-feedback--error" role="alert">{bidError}</p>}
      {bids.length === 0 ? <p className="membership-review__empty">Aún no hay propuestas de reparación.</p> : <ul className="membership-review__list">{bids.map((bid) => <li key={bid.licitacionId}>
        <span className="membership-review__person"><strong>{bid.tituloReporte}</strong><small>@{bid.username} · Bs {bid.presupuesto.toFixed(2)} · {bid.estado}</small></span>
        <a href={api.cvUrl(bid.licitacionId)} target="_blank" rel="noreferrer">Ver CV (PDF/Word)</a>
        <span className="membership-review__actions">{bid.estado === 'PENDIENTE' && <><button disabled={bidBusyId === bid.licitacionId} onClick={() => void resolveBid(bid.licitacionId, 'APROBAR')}>Aprobar</button><button className="membership-review__reject" disabled={bidBusyId === bid.licitacionId} onClick={() => void resolveBid(bid.licitacionId, 'RECHAZAR')}>Rechazar</button></>}{bid.estado === 'APROBADA' && <button disabled={bidBusyId === bid.licitacionId} onClick={() => void finishBid(bid.licitacionId)}>Marcar trabajo concluido</button>}</span>
      </li>)}</ul>}
    </section>}
    {account.rol === 'ADMINISTRADOR' && <section className="management-invite" aria-labelledby="invite-title">
      <div><span className="eyebrow">Acceso de presidentes</span><h2 id="invite-title">Crear invitación de barrio</h2>
        <p>El código es aleatorio, válido por 7 días y se consume al registrar una cuenta.</p></div>
      <div className="management-invite__controls">
        <label><span className="sr-only">Barrio para la invitación</span><select value={selectedBarrioId ?? ''} onChange={(event) => setSelectedBarrioId(event.target.value ? Number(event.target.value) : null)}>
          <option value="">Selecciona un barrio</option>{neighborhoods.map((item) => <option key={item.barrioId} value={item.barrioId}>{item.nombre}</option>)}
        </select></label>
        <button type="button" className="invite-generate" disabled={inviteBusy || !selectedBarrioId} onClick={() => void generateInvite()}>
          {inviteBusy ? <LoaderCircle className="spin" size={16} /> : <KeyRound size={16} />} Generar código
        </button>
      </div>
      {inviteCode && <div className="invite-code" role="status"><code>{inviteCode}</code><button type="button" aria-label="Copiar código" onClick={() => void navigator.clipboard.writeText(inviteCode)}><Copy size={16} /></button></div>}
    </section>}
    {reports.length === 0 ? <div className="empty-state"><span className="empty-state__icon"><ClipboardList size={24} /></span><h3>No hay reportes para gestionar</h3>
      <p>Cuando la comunidad envíe reportes, aparecerán aquí.</p></div> : <div className="management-table-wrap">
      <table className="management-table"><thead><tr><th>Reporte</th><th>Categoría</th><th>Barrio</th><th>Estado actual</th><th>Actualizar estado</th></tr></thead>
        <tbody>{reports.map((report) => <tr key={report.reporteId}>
          <td><strong>{report.titulo}</strong><small>{new Intl.DateTimeFormat('es-BO', { dateStyle: 'medium' }).format(new Date(report.fechaCreacion))}</small></td>
          <td>{report.categoria}</td><td>{report.barrioId}</td>
          <td><StatusBadge status={report.estado} color={report.colorEstado} /></td>
          <td><label className="sr-only" htmlFor={`status-${report.reporteId}`}>Nuevo estado para {report.titulo}</label>
            <select id={`status-${report.reporteId}`} disabled={!canChangeStatus || busyId === report.reporteId}
              value={statuses.find((status) => status.name === report.estado)?.id ?? ''}
              onChange={(event) => { const id = Number(event.target.value); if (id) void updateStatus(report, id) }}>
              <option value="">Selecciona</option>{statuses.map((status) => <option key={status.id} value={status.id}>{status.name.replaceAll('_', ' ')}</option>)}
            </select>
            {busyId === report.reporteId && <LoaderCircle className="spin management-spinner" size={16} />}
          </td>
        </tr>)}</tbody>
      </table>
    </div>}
  </div>
}
