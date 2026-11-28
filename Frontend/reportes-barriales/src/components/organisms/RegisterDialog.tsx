import { useState } from 'react'
import { ArrowLeft, LoaderCircle, MapPin, X } from 'lucide-react'
import { api } from '../../api/client'
import type { Account, Neighborhood, RegisterNeighborInput, RegisterPresidentInput, RegisterMunicipalInput } from '../../types/api'
import { Button } from '../atoms/Button'

export function RegisterDialog({ neighborhoods, onClose, onRegistered, onLogin }: {
  neighborhoods: Neighborhood[]
  onClose: () => void
  onRegistered: (account: Account) => void
  onLogin: () => void
}) {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const [accountType, setAccountType] = useState<'vecino' | 'presidente' | 'alcaldia'>('vecino')
  const [form, setForm] = useState({
    ci: '', nombres: '', apellidos: '', username: '', password: '',
    barrioId: '', calleAvenida: '', numeroPuerta: '', referencia: '', codigoInvitacion: '', codigoAcceso: '',
  })
  const update = (key: keyof typeof form, value: string) => setForm((current) => ({ ...current, [key]: value }))

  async function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setBusy(true)
    setError('')
    const common = {
      ci: form.ci,
      nombres: form.nombres,
      apellidos: form.apellidos,
      username: form.username,
      password: form.password,
      fechaNacimiento: null,
      direccion: { calleAvenida: form.calleAvenida, numeroPuerta: form.numeroPuerta, referencia: form.referencia },
    }
    try {
      const account = accountType === 'vecino'
        ? await api.registerNeighbor({ ...common, barrioId: Number(form.barrioId) } satisfies RegisterNeighborInput)
        : accountType === 'presidente'
          ? await api.registerPresident({ ...common, codigoInvitacion: form.codigoInvitacion.trim() } satisfies RegisterPresidentInput)
          : await api.registerMunicipal({ ...common, codigoAcceso: form.codigoAcceso.trim() } satisfies RegisterMunicipalInput)
      onRegistered(account)
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'No pudimos crear la cuenta.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="dialog-backdrop" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose() }}>
      <section className="register-dialog" role="dialog" aria-modal="true" aria-labelledby="register-title">
        <button className="dialog-close" onClick={onClose} aria-label="Cerrar"><X size={19} /></button>
        <span className="dialog-kicker"><MapPin size={15} /> Registro de cuenta</span>
        <h2 id="register-title">Tu voz empieza aquí.</h2>
        <p>Elige el tipo de cuenta y completa tus datos.</p>
        <div className="account-type-switch" role="group" aria-label="Tipo de cuenta">
          <button type="button" className={accountType === 'vecino' ? 'is-active' : ''} aria-pressed={accountType === 'vecino'} onClick={() => setAccountType('vecino')}>Vecino</button>
          <button type="button" className={accountType === 'presidente' ? 'is-active' : ''} aria-pressed={accountType === 'presidente'} onClick={() => setAccountType('presidente')}>Presidente de barrio</button>
          <button type="button" className={accountType === 'alcaldia' ? 'is-active' : ''} aria-pressed={accountType === 'alcaldia'} onClick={() => setAccountType('alcaldia')}>Alcaldía</button>
        </div>
        <form className="register-form" onSubmit={submit}>
          <div className="form-grid form-grid--two">
            <label>Nombre<input autoComplete="given-name" required maxLength={100} value={form.nombres} onChange={(e) => update('nombres', e.target.value)} /></label>
            <label>Apellido<input autoComplete="family-name" required maxLength={100} value={form.apellidos} onChange={(e) => update('apellidos', e.target.value)} /></label>
          </div>
          <div className="form-grid form-grid--two">
            <label>Carnet de identidad<input required maxLength={20} value={form.ci} onChange={(e) => update('ci', e.target.value)} /></label>
            <label>Nombre de usuario<input autoComplete="username" required maxLength={60} value={form.username} onChange={(e) => update('username', e.target.value)} /></label>
          </div>
          <label>Contraseña<input autoComplete="new-password" type="password" minLength={8} maxLength={128} required value={form.password} onChange={(e) => update('password', e.target.value)} /></label>
          {accountType === 'vecino' ? <label>Tu barrio
            <select required value={form.barrioId} onChange={(e) => update('barrioId', e.target.value)}>
              <option value="">Selecciona tu barrio</option>
              {neighborhoods.map((item) => <option key={item.barrioId} value={item.barrioId}>{item.nombre}</option>)}
            </select>
          </label> : accountType === 'presidente' ? <>
            <label>Código de invitación<input required maxLength={50} autoComplete="one-time-code" placeholder="admin" value={form.codigoInvitacion} onChange={(e) => update('codigoInvitacion', e.target.value)} /></label>
            <p className="inline-note">Para el barrio piloto, el código inicial es <strong>admin</strong> y solo puede usarse una vez. Después, el administrador debe entregarte una invitación nueva.</p>
          </> : <>
            <label>Código de Alcaldía<input required maxLength={50} autoComplete="one-time-code" placeholder="alcaldia" value={form.codigoAcceso} onChange={(e) => update('codigoAcceso', e.target.value)} /></label>
            <p className="inline-note">El código inicial de Alcaldía es <strong>alcaldia</strong> y solo puede usarse una vez.</p>
          </>}
          <label>Calle o avenida<input autoComplete="street-address" required maxLength={150} value={form.calleAvenida} onChange={(e) => update('calleAvenida', e.target.value)} /></label>
          <div className="form-grid form-grid--two">
            <label>Número de puerta <span className="optional">(opcional)</span><input maxLength={20} value={form.numeroPuerta} onChange={(e) => update('numeroPuerta', e.target.value)} /></label>
            <label>Referencia <span className="optional">(opcional)</span><input maxLength={255} value={form.referencia} onChange={(e) => update('referencia', e.target.value)} /></label>
          </div>
          {accountType === 'vecino' && neighborhoods.length === 0 && <p className="inline-note">No hay barrios configurados todavía.</p>}
          {error && <p className="form-error" role="alert">{error}</p>}
          {accountType === 'vecino' && <div className="approval-note"><span>i</span><p>Un presidente de barrio debe aprobar tu solicitud antes de que puedas enviar reportes.</p></div>}
          <Button type="submit" size="large" disabled={busy || (accountType === 'vecino' && neighborhoods.length === 0)} icon={busy ? <LoaderCircle className="spin" size={18} /> : undefined}>
          {busy ? 'Creando cuenta…' : accountType === 'presidente' ? 'Crear cuenta de presidente' : accountType === 'alcaldia' ? 'Crear cuenta de Alcaldía' : 'Crear cuenta vecinal'}
          </Button>
        </form>
        <button className="back-link" onClick={onLogin}><ArrowLeft size={15} /> ¿Ya tienes cuenta? Inicia sesión</button>
      </section>
    </div>
  )
}
