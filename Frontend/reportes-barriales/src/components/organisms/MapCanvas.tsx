import { useEffect } from 'react'
import L from 'leaflet'
import { Circle, MapContainer, Marker, Popup, TileLayer, useMap, useMapEvents } from 'react-leaflet'
import type { LatLngExpression, Map as LeafletMap } from 'leaflet'
import { TARIJA_CENTER } from '../../constants/categories'
import type { Report } from '../../types/api'
import { StatusBadge } from '../atoms/StatusBadge'

export type MapPoint = { latitude: number; longitude: number }

function reportIcon(color: string | null) {
  const safeColor = /^#[\da-f]{6}$/i.test(color ?? '') ? color : '#e77d5d'
  return L.divIcon({
    className: 'map-pin map-pin--report',
    html: `<span style="--pin-color:${safeColor}" aria-hidden="true"></span>`,
    iconSize: [25, 25],
    iconAnchor: [12, 12],
  })
}

const selectedIcon = L.divIcon({
  className: 'map-pin map-pin--selected',
  html: '<span aria-hidden="true"></span>',
  iconSize: [30, 38],
  iconAnchor: [15, 35],
})

function SetMapView({ point }: { point: MapPoint | null }) {
  const map = useMap()
  useEffect(() => {
    if (point) map.flyTo([point.latitude, point.longitude], Math.max(map.getZoom(), 16), { duration: 0.8 })
  }, [map, point])
  return null
}

function ClickHandler({ onSelect }: { onSelect?: (point: MapPoint) => void }) {
  useMapEvents({
    click(event) {
      onSelect?.({ latitude: event.latlng.lat, longitude: event.latlng.lng })
    },
  })
  return null
}

function LocateControl({ onLocate }: { onLocate: (map: LeafletMap) => void }) {
  const map = useMap()
  useEffect(() => { onLocate(map) }, [map, onLocate])
  return null
}

export function MapCanvas({
  reports,
  selectedPoint,
  onSelectPoint,
  onMyLocation,
  showMyLocation = false,
  className = '',
}: {
  reports: Report[]
  selectedPoint?: MapPoint | null
  onSelectPoint?: (point: MapPoint) => void
  onMyLocation?: (locate: () => void) => void
  showMyLocation?: boolean
  className?: string
}) {
  const center: LatLngExpression = selectedPoint
    ? [selectedPoint.latitude, selectedPoint.longitude]
    : TARIJA_CENTER

  return (
    <div className={`map-canvas ${className}`}>
      <MapContainer center={center} zoom={14} scrollWheelZoom className="map-canvas__map">
        <TileLayer
          attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
          maxZoom={19}
        />
        <ClickHandler onSelect={onSelectPoint} />
        <SetMapView point={selectedPoint ?? null} />
        <LocateControl onLocate={(map) => onMyLocation?.(() => {
          if (!navigator.geolocation) return
          navigator.geolocation.getCurrentPosition(
            ({ coords }) => map.flyTo([coords.latitude, coords.longitude], 17, { duration: 0.8 }),
            () => undefined,
            { enableHighAccuracy: true, timeout: 8000 },
          )
        })} />
        {reports.map((report) => (
          <Marker key={report.reporteId} position={[report.latitud, report.longitud]} icon={reportIcon(report.colorEstado)} title={report.titulo}>
            <Popup className="report-popup">
              <strong>{report.titulo}</strong>
              <span>{report.categoria}</span>
              <StatusBadge status={report.estado} color={report.colorEstado} />
            </Popup>
          </Marker>
        ))}
        {selectedPoint && (
          <Marker
            position={[selectedPoint.latitude, selectedPoint.longitude]}
            icon={selectedIcon}
            draggable={Boolean(onSelectPoint)}
            eventHandlers={{ dragend: (event) => {
              const point = event.target.getLatLng()
              onSelectPoint?.({ latitude: point.lat, longitude: point.lng })
            } }}
          />
        )}
        {showMyLocation && <Circle center={TARIJA_CENTER} radius={120} pathOptions={{ className: 'map-radius' }} />}
      </MapContainer>
      <div className="map-canvas__hint"><span className="map-canvas__hint-dot" />Reportes de tu comunidad</div>
    </div>
  )
}
