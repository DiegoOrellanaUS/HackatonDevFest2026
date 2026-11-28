import { useEffect, useRef, useState } from 'react'
import { ArrowLeft, ArrowRight, Camera, Check, Crosshair, ImagePlus, LoaderCircle, MapPin, ShieldCheck, X } from 'lucide-react'
import { api } from '../../api/client'
import type { Account, Category, Neighborhood, Report } from '../../types/api'
import { reverseGeocode } from '../../hooks/useGeosearch'
import type { ReportDraft } from '../../hooks/useReportDraft'
import { Button } from '../atoms/Button'
import { CategoryIcon } from '../atoms/CategoryIcon'
import { MapCanvas, type MapPoint } from './MapCanvas'
import { PlaceSearch } from '../molecules/PlaceSearch'

const stepNames = ['El problema', 'El lugar', 'Los detalles']

export function ReportWizard({
  categories,
  neighborhoods,
  account,
  draft,
  patchDraft,
  onClose,
  onRequireAccount,
  onCreated,
}: {
  categories: Category[]
  neighborhoods: Neighborhood[]
  account: Account | null
  draft: ReportDraft
  patchDraft: (patch: Partial<ReportDraft>) => void
  onClose: () => void
  onRequireAccount: () => void
  onCreated: (report: Report) => void
}) {
  const [step, setStep] = useState(draft.categoryId ? (draft.latitude ? 2 : 1) : 0)
  const [locationName, setLocationName] = useState('')
  const [photoPreview, setPhotoPreview] = useState('')
  const [photoFile, setPhotoFile] = useState<File | null>(null)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')
  const reverseTimer = useRef<number | null>(null)
  const selectedPoint = draft.latitude !== null && draft.longitude !== null
    ? { latitude: draft.latitude, longitude: draft.longitude }
    : null

  useEffect(() => () => {
    if (reverseTimer.current !== null) window.clearTimeout(reverseTimer.current)
    if (photoPreview) URL.revokeObjectURL(photoPreview)
  }, [photoPreview])

  function choosePoint(point: MapPoint, label?: string) {
    patchDraft({ latitude: point.latitude, longitude: point.longitude })
    if (label) {
      setLocationName(label)
      return
    }
    if (reverseTimer.current !== null) window.clearTimeout(reverseTimer.current)
    reverseTimer.current = window.setTimeout(() => {
      void reverseGeocode(point.latitude, point.longitude)
        .then(setLocationName)
        .catch(() => setLocationName('Punto marcado en el mapa'))
    }, 650)
  }

  function useMyLocation() {
    if (!navigator.geolocation) {
      setError('Tu navegador no ofrece ubicación. Marca el lugar directamente en el mapa.')
      return
    }
    navigator.geolocation.getCurrentPosition(
      ({ coords }) => choosePoint({ latitude: coords.latitude, longitude: coords.longitude }),
      () => setError('No pudimos acceder a tu ubicación. Puedes marcar el punto en el mapa.'),
      { enableHighAccuracy: true, timeout: 10000 },
    )
  }

  function next() {
    setError('')
    if (step === 0 && !draft.categoryId) return setError('Elige una categoría para continuar.')
    if (step === 1 && (!draft.latitude || !draft.longitude || !draft.barrioId))
      return setError('Marca el punto en el mapa y selecciona tu barrio.')
    setStep((current) => Math.min(current + 1, 2))
  }

  function previous() { setError(''); setStep((current) => Math.max(current - 1, 0)) }

  async function submit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!account) return onRequireAccount()
    if (account.estadoMembresia !== 'APROBADO') {
      setError('Tu solicitud de membresía está pendiente. Un presidente de barrio debe aprobarla antes de enviar reportes.')
      return
    }
    if (!draft.categoryId || !draft.latitude || !draft.longitude || !draft.barrioId) {
      setError('Completa la categoría, ubicación y barrio antes de enviar.')
      return
    }
    setBusy(true)
    setError('')
    try {
      const evidence = photoFile ? [await api.uploadEvidence(photoFile)] : []
      const created = await api.createReport({
        titulo: draft.title.trim(),
        descripcion: draft.description.trim(),
        latitud: draft.latitude,
        longitud: draft.longitude,
        barrioId: draft.barrioId,
        usuarioAutorId: account.usuarioId,
        categoriaId: draft.categoryId,
        evidencias: evidence,
      })
      onCreated(created)
    } catch (cause) {
      setError(cause instanceof Error ? cause.message : 'No pudimos enviar tu reporte.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="wizard-backdrop" role="presentation" onMouseDown={(event) => { if (event.target === event.currentTarget) onClose() }}>
      <section className="report-wizard" role="dialog" aria-modal="true" aria-labelledby="wizard-title">
        <header className="wizard-header">
          <div>
            <span className="eyebrow">Reporte ciudadano · {step + 1} de 3</span>
            <h2 id="wizard-title">Hagamos que pase.</h2>
          </div>
          <button className="dialog-close" onClick={onClose} aria-label="Cerrar formulario"><X size={20} /></button>
        </header>

        <ol className="wizard-steps" aria-label="Pasos del reporte">
          {stepNames.map((name, index) => (
            <li key={name} className={index === step ? 'is-current' : index < step ? 'is-complete' : ''}>
              <span>{index < step ? <Check size={15} /> : index + 1}</span>{name}
            </li>
          ))}
        </ol>

        <form className="wizard-body" onSubmit={submit}>
          {step === 0 && <section aria-labelledby="category-title" className="wizard-pane">
            <span className="eyebrow">Paso 1 · Categoría</span>
            <h3 id="category-title">¿Qué necesita atención?</h3>
            <p>Elige la categoría que mejor describe el problema.</p>
            <div className="category-grid">
              {categories.map((category) => (
                <button type="button" key={category.id} className={`category-option category-option--${category.tone}${draft.categoryId === category.id ? ' is-selected' : ''}`}
                  onClick={() => patchDraft({ categoryId: category.id })} aria-pressed={draft.categoryId === category.id}>
                  <span><CategoryIcon name={category.icon} size={22} /></span>
                  <strong>{category.name}</strong>
                  {draft.categoryId === category.id && <Check size={16} className="category-option__check" aria-hidden="true" />}
                </button>
              ))}
            </div>
          </section>}

          {step === 1 && <section aria-labelledby="location-title" className="wizard-pane wizard-pane--location">
            <span className="eyebrow">Paso 2 · Ubicación</span>
            <h3 id="location-title">¿Dónde está el problema?</h3>
            <p>Busca una dirección o toca el mapa para colocar el pin.</p>
            <div className="location-tools">
              <PlaceSearch onChoose={(place) => choosePoint(place, place.label)} />
              <Button type="button" variant="secondary" onClick={useMyLocation} icon={<Crosshair size={17} />}>Usar mi ubicación</Button>
            </div>
            <MapCanvas reports={[]} selectedPoint={selectedPoint} onSelectPoint={choosePoint} className="wizard-map" />
            <div className="location-summary">
              <span className="location-summary__pin"><MapPin size={17} /></span>
              <div><strong>{locationName || (selectedPoint ? 'Punto marcado' : 'Aún no elegiste un punto')}</strong>
                <small>{selectedPoint ? `${selectedPoint.latitude.toFixed(5)}, ${selectedPoint.longitude.toFixed(5)}` : 'El pin aparecerá aquí'}</small>
              </div>
            </div>
            <label className="field-label">¿En qué barrio está?
              <select value={draft.barrioId ?? ''} onChange={(event) => patchDraft({ barrioId: event.target.value ? Number(event.target.value) : null })}>
                <option value="">Selecciona un barrio</option>
                {neighborhoods.map((barrio) => <option key={barrio.barrioId} value={barrio.barrioId}>{barrio.nombre}</option>)}
              </select>
            {neighborhoods.find((barrio) => barrio.barrioId === draft.barrioId && !barrio.poligonoGeojson) &&
              <small className="field-help">Esta zona piloto todavía no tiene límites oficiales en el mapa.</small>}
            {neighborhoods.length === 0 && <small className="field-help">No hay barrios configurados. Vuelve a intentar cuando el catálogo esté disponible.</small>}
            </label>
          </section>}

          {step === 2 && <section aria-labelledby="details-title" className="wizard-pane">
            <span className="eyebrow">Paso 3 · Detalles</span>
            <h3 id="details-title">Cuéntanos un poco más.</h3>
            <p>Una descripción clara ayuda a que el municipio lo atienda mejor.</p>
            <label className="field-label">Título del reporte
              <input required minLength={3} maxLength={180} placeholder="Ej. Bache grande en la esquina" value={draft.title}
                onChange={(event) => patchDraft({ title: event.target.value })} />
            </label>
            <label className="field-label">Descripción
              <textarea required minLength={5} maxLength={5000} rows={4} placeholder="Describe qué pasa y desde cuándo…" value={draft.description}
                onChange={(event) => patchDraft({ description: event.target.value })} />
              <small className="field-count">{draft.description.length}/5000</small>
            </label>
            <label className="photo-upload">
              <input type="file" accept="image/*" onChange={(event) => {
                const file = event.target.files?.[0]
                if (!file) return
              if (!['image/jpeg', 'image/png', 'image/webp'].includes(file.type) || file.size > 5 * 1024 * 1024) {
                setError('Elige una imagen JPG, PNG o WebP de hasta 5 MB.')
                event.target.value = ''
                return
              }
              setError('')
                if (photoPreview) URL.revokeObjectURL(photoPreview)
                setPhotoPreview(URL.createObjectURL(file))
              setPhotoFile(file)
                patchDraft({ photoName: file.name })
              }} />
              {photoPreview ? <img src={photoPreview} alt={`Vista previa de ${draft.photoName}`} /> : <span className="photo-upload__icon"><ImagePlus size={22} /></span>}
              <span><strong>{draft.photoName || 'Añadir una foto'}</strong><small>Opcional · JPG o PNG</small></span>
              <Camera className="photo-upload__camera" size={19} />
            </label>
            {photoPreview && <button type="button" className="photo-remove" onClick={() => {
              URL.revokeObjectURL(photoPreview)
              setPhotoPreview('')
              setPhotoFile(null)
              patchDraft({ photoName: '' })
            }}>Quitar foto</button>}
            <div className="privacy-note"><ShieldCheck size={19} /><p><strong>Tu reporte será público.</strong> No subas fotos con rostros, placas de vehículos ni información personal.</p></div>
            {account?.estadoMembresia === 'APROBADO' && <p className="account-note"><Check size={15} /> Enviarás como <strong>{account.username}</strong>.</p>}
            {account && account.estadoMembresia !== 'APROBADO' && <div className="approval-note"><span>i</span><p>Tu cuenta está creada, pero la membresía de barrio sigue <strong>pendiente</strong>. Un presidente debe aprobarla antes de que puedas enviar el reporte.</p></div>}
            {!account && <button type="button" className="account-prompt" onClick={onRequireAccount}>Necesitas una cuenta vecinal para enviar →</button>}
          </section>}

          {error && <p className="form-error" role="alert">{error}</p>}
          <footer className="wizard-footer">
            {step > 0 ? <Button type="button" variant="quiet" onClick={previous} icon={<ArrowLeft size={17} />}>Atrás</Button> : <span />}
            {step < 2 ? <Button type="button" size="large" onClick={next} icon={<ArrowRight size={17} />}>Continuar</Button> :
              <Button type="submit" size="large" disabled={busy || (!!account && account.estadoMembresia !== 'APROBADO')} icon={busy ? <LoaderCircle className="spin" size={18} /> : <Check size={17} />}>
                {busy ? 'Enviando…' : account && account.estadoMembresia !== 'APROBADO' ? 'Esperando aprobación' : 'Enviar reporte'}
              </Button>}
          </footer>
        </form>
      </section>
    </div>
  )
}
