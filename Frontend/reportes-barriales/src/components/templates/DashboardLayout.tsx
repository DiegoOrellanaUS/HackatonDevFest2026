import type { PropsWithChildren } from 'react'
import type { Account, ApiHealth } from '../../types/api'
import type { PageKey } from '../organisms/TopNav'
import { TopNav } from '../organisms/TopNav'

export function DashboardLayout({ children, page, onNavigate, account, health, onAccount }: PropsWithChildren<{
  page: PageKey
  onNavigate: (page: PageKey) => void
  account: Account | null
  health: ApiHealth | null
  onAccount: () => void
}>) {
  return <><TopNav page={page} onNavigate={onNavigate} account={account} health={health} onAccount={onAccount} />
    <main className="site-main">{children}</main>
    <footer className="site-footer"><span>Hecho con cariño en Tarija</span><span>Tu voz mejora tu barrio <span aria-hidden="true">✳</span></span></footer>
  </>
}
