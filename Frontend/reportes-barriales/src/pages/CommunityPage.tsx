import { ArrowDownRight, ArrowRight, ArrowUpRight, MapPin, Sparkles } from 'lucide-react'
import { Button } from '../components/atoms/Button'
import { ReportExplorer } from '../components/organisms/ReportExplorer'
import type { Category, Report, ReportStatus } from '../types/api'

export function CommunityPage({
  page,
  reports,
  categories,
  statuses,
  loading,
  error,
  onRetry,
  onReport,
  onAccount,
  userId,
  onVote,
}: {
  page: 'inicio' | 'mapa' | 'mis-reportes'
  reports: Report[]
  categories: Category[]
  statuses: ReportStatus[]
  loading: boolean
  error: string | null
  onRetry: () => void
  onReport: () => void
  onAccount: () => void
  userId: number | null
  onVote: (reportId: number) => Promise<void>
}) {
  const isHome = page === 'inicio'
  const isMine = page === 'mis-reportes'
  const resolved = reports.filter((report) => report.estado === 'RESUELTO').length
  const count = isMine && userId ? reports.filter((report) => report.usuarioAutorId === userId).length : reports.length

  return <>
    {isHome && <section className="welcome-hero">
      <div className="welcome-hero__content">
        <span className="hero-kicker"><Sparkles size={15} /> Una ciudad que escucha</span>
        <h1>Tu voz mejora<br /><em>tu barrio.</em></h1>
        <p>¿Viste algo que podemos mejorar? Cuéntanos y hagamos que llegue a quien puede resolverlo.</p>
        <Button size="large" onClick={onReport} icon={<ArrowRight size={18} />}>Reportar un problema</Button>
        <span className="hero-footnote"><MapPin size={14} /> Tarija, Bolivia <span>·</span> Juntos hacemos ciudad</span>
      </div>
      <div className="welcome-hero__art" aria-hidden="true">
        <div className="sun-disc" />
        <div className="hill hill--back" /><div className="hill hill--front" />
        <div className="hero-sticker"><span>tarija</span><strong>te escucha</strong><ArrowDownRight size={19} /></div>
        <div className="hero-flowers"><span>✳</span><span>✳</span><span>✳</span></div>
      </div>
      <div className="hero-scroll" aria-hidden="true"><span /> DESLIZA</div>
    </section>}

    {isHome && <section className="stats-strip" aria-label="Resumen de reportes">
      <div><span className="stats-strip__value">{error ? '—' : reports.length.toString().padStart(2, '0')}</span><span className="stats-strip__label">Reportes en la ciudad</span></div>
      <span className="stats-strip__divider" />
      <div><span className="stats-strip__value">{error ? '—' : resolved.toString().padStart(2, '0')}</span><span className="stats-strip__label">Problemas resueltos</span></div>
      <div className="stats-strip__message">Un reporte pequeño puede<br /><strong>hacer una gran diferencia.</strong></div>
      <a href="#reportes" className="stats-strip__link">Explorar reportes <ArrowUpRight size={16} /></a>
    </section>}

    <div id="reportes" className="content-section">
      {isMine && <div className="page-intro"><span className="eyebrow">Tu participación</span><h1>Mis reportes<span>.</span></h1>
        <p>Sigue cada paso de lo que has compartido con tu comunidad.</p>
        {!userId && <div className="account-empty"><strong>Registra una cuenta vecinal</strong><p>Así podremos mostrar aquí los reportes que envíes.</p><button onClick={onAccount}>Crear mi cuenta <ArrowRight size={15} /></button></div>}
      </div>}
      {page === 'mapa' && <div className="page-intro page-intro--compact"><span className="eyebrow">Explora tu comunidad</span><h1>Mapa de reportes<span>.</span></h1><p>Encuentra un problema cerca de ti o busca una calle para conocer lo que sucede.</p></div>}
      {(!isMine || userId) && <ReportExplorer reports={reports} categories={categories} statuses={statuses} loading={loading} error={error}
        onRetry={onRetry} title={isMine ? 'Tu actividad reciente' : 'Lo que pasa cerca de ti'} myUserId={isMine ? (userId ?? undefined) : undefined}
        userId={userId} onRequireAccount={onAccount} onVote={onVote} />}
      {isHome && <div className="community-cta"><div><span className="eyebrow">Un barrio mejor empieza contigo</span><h2>¿Hay algo que<br />quieres cambiar?</h2></div>
        <p>Una foto, un punto en el mapa y unos detalles. Así de simple.</p><Button variant="secondary" onClick={onReport}>Cuéntanos <ArrowRight size={17} /></Button></div>}
      {isMine && userId && count === 0 && !loading && !error && <p className="subtle-empty">Aún no enviaste reportes. Cuando lo hagas, aparecerán aquí.</p>}
    </div>
  </>
}
