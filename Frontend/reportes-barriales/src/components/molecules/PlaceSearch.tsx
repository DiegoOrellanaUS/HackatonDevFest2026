import { useState } from 'react'
import { LoaderCircle, MapPin, Search, X } from 'lucide-react'
import { useGeosearch, type PlaceResult } from '../../hooks/useGeosearch'

export function PlaceSearch({ onChoose }: { onChoose: (place: PlaceResult) => void }) {
  const [query, setQuery] = useState('')
  const [focused, setFocused] = useState(false)
  const { results, loading, error } = useGeosearch(query)

  return (
    <div className="place-search">
      <label className="sr-only" htmlFor="map-search">Buscar una dirección en Tarija</label>
      <Search size={18} aria-hidden="true" />
      <input
        id="map-search"
        value={query}
        onChange={(event) => setQuery(event.target.value)}
        onFocus={() => setFocused(true)}
        onBlur={() => window.setTimeout(() => setFocused(false), 120)}
        placeholder="Busca una calle o lugar..."
        autoComplete="off"
      />
      {loading && <LoaderCircle className="spin" size={17} aria-label="Buscando" />}
      {query && !loading && <button onClick={() => setQuery('')} className="place-search__clear" aria-label="Borrar búsqueda"><X size={16} /></button>}
      {focused && (results.length > 0 || error) && (
        <ul className="place-search__results" role="listbox" aria-label="Resultados de búsqueda">
          {results.map((place) => (
            <li key={`${place.longitude}-${place.latitude}`}>
              <button role="option" aria-selected="false" onMouseDown={(event) => event.preventDefault()} onClick={() => {
                onChoose(place)
                setQuery(place.label)
                setFocused(false)
              }}>
                <MapPin size={16} aria-hidden="true" /><span>{place.label}</span>
              </button>
            </li>
          ))}
          {error && <li className="place-search__error">No pudimos buscar ahora. Puedes marcar el punto en el mapa.</li>}
        </ul>
      )}
    </div>
  )
}
