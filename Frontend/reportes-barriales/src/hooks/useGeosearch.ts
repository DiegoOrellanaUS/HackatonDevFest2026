import { useEffect, useState } from 'react'

export type PlaceResult = {
  label: string
  latitude: number
  longitude: number
}

type PhotonResponse = {
  features?: {
    geometry: { coordinates: [number, number] }
    properties: { name?: string; street?: string; city?: string; state?: string; country?: string }
  }[]
}

export function useGeosearch(query: string) {
  const [state, setState] = useState<{ query: string; results: PlaceResult[]; loading: boolean; error: boolean }>({
    query: '', results: [], loading: false, error: false,
  })

  useEffect(() => {
    if (query.trim().length < 3) return

    const abort = new AbortController()
    const timer = window.setTimeout(async () => {
      setState({ query, results: [], loading: true, error: false })
      try {
        const params = new URLSearchParams({ q: `${query.trim()}, Tarija, Bolivia`, limit: '5', lang: 'es' })
        const response = await fetch(`https://photon.komoot.io/api/?${params}`, { signal: abort.signal })
        if (!response.ok) throw new Error('Geocoder unavailable')
        const data = await response.json() as PhotonResponse
        const results = (data.features ?? []).map((feature) => {
          const p = feature.properties
          return {
            label: [p.name, p.street, p.city, p.state].filter(Boolean).join(', ') || 'Lugar en Tarija',
            longitude: feature.geometry.coordinates[0],
            latitude: feature.geometry.coordinates[1],
          }
        })
        setState({ query, results, loading: false, error: false })
      } catch (cause) {
        if (cause instanceof DOMException && cause.name === 'AbortError') return
        setState({ query, results: [], loading: false, error: true })
      }
    }, 400)

    return () => { window.clearTimeout(timer); abort.abort() }
  }, [query])

  if (query.trim().length < 3) return { results: [], loading: false, error: false }
  if (state.query !== query) return { results: [], loading: true, error: false }
  return { results: state.results, loading: state.loading, error: state.error }
}

export async function reverseGeocode(latitude: number, longitude: number, signal?: AbortSignal) {
  const params = new URLSearchParams({
    format: 'jsonv2', lat: String(latitude), lon: String(longitude), zoom: '17', addressdetails: '1',
  })
  const response = await fetch(`https://nominatim.openstreetmap.org/reverse?${params}`, {
    headers: { 'Accept-Language': 'es' },
    signal,
  })
  if (!response.ok) throw new Error('No pudimos obtener la dirección de este punto.')
  const data = await response.json() as { display_name?: string }
  return data.display_name ?? 'Ubicación seleccionada'
}
