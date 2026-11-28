import { useEffect, useState } from 'react'
import { AlertTriangle } from 'lucide-react'
import { CATEGORY_PRESETS, STATUS_META } from './constants/categories'
import { useDashboardData } from './hooks/useDashboardData'
import { useReportDraft } from './hooks/useReportDraft'
import type { Account, Category, ReportStatus } from './types/api'
import { api } from './api/client'
import { DashboardLayout } from './components/templates/DashboardLayout'
import { RegisterDialog } from './components/organisms/RegisterDialog'
import { LoginDialog } from './components/organisms/LoginDialog'
import { ReportWizard } from './components/organisms/ReportWizard'
import { Toast } from './components/molecules/Toast'
import { CommunityPage } from './pages/CommunityPage'
import { StatisticsPage } from './pages/StatisticsPage'
import { ManagementPage } from './pages/ManagementPage'
import type { PageKey } from './components/organisms/TopNav'
import './App.css'

const ACCOUNT_KEY = 'reportes-barriales:account:v1'

function readAccount(): Account | null {
  try {
    const value = localStorage.getItem(ACCOUNT_KEY)
    return value ? JSON.parse(value) as Account : null
  } catch {
    return null
  }
}

const fallbackCategoryIds: Record<string, number> = {
  'Bacheo y Vialidad': 1,
  'Alumbrado Público': 2,
  'Agua Potable y Alcantarillado': 3,
  'Áreas Verdes y Parques': 4,
  'Recojo de Basura y Limpieza': 5,
  'Seguridad Ciudadana': 6,
}
const fallbackCategories: Category[] = CATEGORY_PRESETS.map((category) => ({ ...category, id: fallbackCategoryIds[category.name] }))
const fallbackStatuses: ReportStatus[] = Object.keys(STATUS_META)
  .filter((name) => name !== 'RECHAZADO')
  .map((name, index) => ({ id: index + 1, name, color: '#75816e' }))

function App() {
  const [page, setPage] = useState<PageKey>('inicio')
  const [wizardOpen, setWizardOpen] = useState(false)
  const [registerOpen, setRegisterOpen] = useState(false)
  const [loginOpen, setLoginOpen] = useState(false)
  const [account, setAccount] = useState<Account | null>(readAccount)
  const [toast, setToast] = useState<{ message: string; tone: 'success' | 'error' } | null>(null)
  const data = useDashboardData(account?.usuarioId ?? null)
  const { draft, patchDraft, clearDraft } = useReportDraft()
  const accountId = account?.usuarioId

  useEffect(() => {
    if (!accountId) return
    let active = true
    void api.account(accountId).then((freshAccount) => {
      if (!active) return
      localStorage.setItem(ACCOUNT_KEY, JSON.stringify(freshAccount))
      setAccount(freshAccount)
    }).catch(() => {
      if (!active) return
      localStorage.removeItem(ACCOUNT_KEY)
      setAccount(null)
    })
    return () => { active = false }
  }, [accountId])

  const categories = data.categories.length ? data.categories : fallbackCategories
  const statuses = data.statuses.length ? data.statuses : fallbackStatuses

  function setCurrentAccount(next: Account) {
    localStorage.setItem(ACCOUNT_KEY, JSON.stringify(next))
    setAccount(next)
    setRegisterOpen(false)
    setToast({ message: 'Cuenta creada. Tu solicitud de barrio queda pendiente de aprobación.', tone: 'success' })
  }

  function setSignedInAccount(next: Account) {
    localStorage.setItem(ACCOUNT_KEY, JSON.stringify(next))
    setAccount(next)
    setLoginOpen(false)
    setToast({ message: `Hola, ${next.username}. Ya puedes participar en tu comunidad.`, tone: 'success' })
  }

  async function closeSession() {
    try { await api.logout() } catch { /* Also clear a stale local session when the API is unavailable. */ }
    localStorage.removeItem(ACCOUNT_KEY)
    setAccount(null)
    setToast({ message: 'Has cerrado sesión.', tone: 'success' })
  }

  function handleCreated() {
    setWizardOpen(false)
    clearDraft()
    setPage('mis-reportes')
    setToast({ message: 'Reporte enviado. Ya puedes seguir su avance en Mis reportes.', tone: 'success' })
    void data.refresh()
  }

  return <DashboardLayout page={page} onNavigate={setPage} account={account} health={data.health}
    onAccount={() => account ? void closeSession() : setLoginOpen(true)}>
    {data.health?.database === 'unavailable' && <div className="service-banner" role="status">
      <AlertTriangle size={17} aria-hidden="true" />
      <span>La API responde, pero la base de datos no está disponible. El mapa y los reportes se actualizarán al conectarla.</span>
      <button onClick={() => void data.refresh()}>Reintentar</button>
    </div>}

    {page === 'estadisticas' ? <StatisticsPage reports={data.reports} categories={categories} loading={data.loading} error={data.error} /> :
      page === 'gestion' && account ? <ManagementPage reports={data.reports} statuses={statuses} account={account} neighborhoods={data.neighborhoods} onChanged={() => void data.refresh()} /> :
      <CommunityPage page={page === 'inicio' ? 'inicio' : page === 'mapa' ? 'mapa' : 'mis-reportes'}
        reports={data.reports} categories={categories} statuses={statuses} loading={data.loading} error={data.error}
        onRetry={() => void data.refresh()} onReport={() => setWizardOpen(true)} onAccount={() => setRegisterOpen(true)}
        onVote={data.vote} userId={account?.usuarioId ?? null} />}

    {wizardOpen && <ReportWizard categories={categories} neighborhoods={data.neighborhoods} account={account} draft={draft}
      patchDraft={patchDraft} onClose={() => setWizardOpen(false)} onRequireAccount={() => setRegisterOpen(true)}
      onCreated={handleCreated} />}
    {registerOpen && <RegisterDialog neighborhoods={data.neighborhoods} onClose={() => setRegisterOpen(false)} onRegistered={setCurrentAccount}
      onLogin={() => { setRegisterOpen(false); setLoginOpen(true) }} />}
    {loginOpen && <LoginDialog onClose={() => setLoginOpen(false)} onLogin={setSignedInAccount}
      onRegister={() => { setLoginOpen(false); setRegisterOpen(true) }} />}
    {toast && <Toast message={toast.message} tone={toast.tone} onClose={() => setToast(null)} />}
  </DashboardLayout>
}

export default App
