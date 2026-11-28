import { useState } from 'react'
import { ArrowRight, LoaderCircle, MapPin, X } from 'lucide-react'
import { api } from '../../api/client'
import type { Account } from '../../types/api'
import { Button } from '../atoms/Button'

export function LoginDialog({ onClose, onLogin, onRegister }: {
  onClose: () => void
  onLogin: (account: Account) => void
  onRegister: () => void
}) {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  async function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setBusy(true)
    setError('')
    try { onLogin(await api.login(username.trim(), password)) }
    catch (cause) { setError(cause instanceof Error ? cause.message : 'No pudimos iniciar sesión.') }
    finally { setBusy(false) }
  }

  return <div className="dialog-backdrop" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose() }}>
    <section className="register-dialog login-dialog" role="dialog" aria-modal="true" aria-labelledby="login-title">
      <button className="dialog-close" onClick={onClose} aria-label="Cerrar"><X size={19} /></button>
      <span className="dialog-kicker"><MapPin size={15} /> Cuenta vecinal</span>
      <h2 id="login-title">Qué bueno verte.</h2>
      <p>Inicia sesión para apoyar reportes y seguir lo que pasa en tu barrio.</p>
      <form className="register-form" onSubmit={submit}>
        <label>Nombre de usuario<input autoComplete="username" required maxLength={60} value={username} onChange={(event) => setUsername(event.target.value)} /></label>
        <label>Contraseña<input autoComplete="current-password" type="password" required maxLength={128} value={password} onChange={(event) => setPassword(event.target.value)} /></label>
        {error && <p className="form-error" role="alert">{error}</p>}
        <Button type="submit" size="large" disabled={busy} icon={busy ? <LoaderCircle className="spin" size={18} /> : <ArrowRight size={17} />}>
          {busy ? 'Ingresando…' : 'Iniciar sesión'}
        </Button>
      </form>
      <button className="back-link" onClick={onRegister}>¿Aún no tienes cuenta? Regístrate <ArrowRight size={15} /></button>
    </section>
  </div>
}
