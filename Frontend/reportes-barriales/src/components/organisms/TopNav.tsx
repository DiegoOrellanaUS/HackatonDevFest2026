import { BarChart3, ChevronDown, CircleUserRound, ClipboardList, House, Map, MapPinned, Menu, X } from 'lucide-react'
import { useState } from 'react'
import type { Account, ApiHealth } from '../../types/api'
import { BrandMark } from '../molecules/BrandMark'

export type PageKey = 'inicio' | 'mapa' | 'mis-reportes' | 'estadisticas' | 'gestion'

const links: { id: PageKey; label: string; icon: typeof House }[] = [
  { id: 'inicio', label: 'Inicio', icon: House },
  { id: 'mapa', label: 'Mapa', icon: Map },
  { id: 'mis-reportes', label: 'Mis reportes', icon: MapPinned },
  { id: 'estadisticas', label: 'Estadísticas', icon: BarChart3 },
]

const managementRoles = ['ADMINISTRADOR', 'PRESIDENTE_BARRIO', 'TECNICO_ALCALDIA']

export function TopNav({ page, onNavigate, account, health, onAccount }: {
  page: PageKey
  onNavigate: (page: PageKey) => void
  account: Account | null
  health: ApiHealth | null
  onAccount: () => void
}) {
  const [mobileOpen, setMobileOpen] = useState(false)
  return (
    <header className="topbar">
      <div className="topbar__inner">
        <BrandMark />
        <nav className={`main-nav${mobileOpen ? ' is-open' : ''}`} aria-label="Navegación principal">
          {[...links, ...(account && managementRoles.includes(account.rol) ? [{ id: 'gestion' as const, label: 'Gestión', icon: ClipboardList }] : [])].map(({ id, label, icon: Icon }) => <button key={id} className={page === id ? 'is-active' : ''}
            aria-current={page === id ? 'page' : undefined} onClick={() => { onNavigate(id); setMobileOpen(false) }}>
            <Icon size={17} aria-hidden="true" /><span>{label}</span>
          </button>)}
        </nav>
        <div className="topbar__actions">
          <span className={`connection-pill${health?.api === 'ok' ? ' is-online' : ''}`} title={health?.database === 'ok' ? 'API y base de datos conectadas' : 'API conectada; base de datos no disponible'}>
            <span />{health?.api === 'ok' ? (health.database === 'ok' ? 'En línea' : 'API en línea') : 'Conectando'}
          </span>
          <button className={`profile-button${account ? ' profile-button--signed' : ''}`} onClick={onAccount} title={account ? 'Cerrar sesión' : 'Iniciar sesión'}>
            <CircleUserRound size={19} aria-hidden="true" /><span>{account?.username ?? 'Crear cuenta'}</span><ChevronDown size={15} aria-hidden="true" />
          </button>
          <button className="mobile-menu" aria-label={mobileOpen ? 'Cerrar menú' : 'Abrir menú'} aria-expanded={mobileOpen} onClick={() => setMobileOpen((open) => !open)}>
            {mobileOpen ? <X size={22} /> : <Menu size={22} />}
          </button>
        </div>
      </div>
    </header>
  )
}
