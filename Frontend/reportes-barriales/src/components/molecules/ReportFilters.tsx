import { Search, SlidersHorizontal, X } from 'lucide-react'
import type { Category, ReportStatus } from '../../types/api'

export function ReportFilters({
  categories,
  statuses,
  categoryId,
  statusId,
  search,
  onCategory,
  onStatus,
  onSearch,
}: {
  categories: Category[]
  statuses: ReportStatus[]
  categoryId: number | null
  statusId: number | null
  search: string
  onCategory: (value: number | null) => void
  onStatus: (value: number | null) => void
  onSearch: (value: string) => void
}) {
  return (
    <div className="report-filters" aria-label="Filtros de reportes">
      <div className="report-filters__search"><Search size={17} aria-hidden="true" /><label className="sr-only" htmlFor="report-search">Buscar reporte</label>
        <input id="report-search" placeholder="Buscar un reporte..." value={search} onChange={(e) => onSearch(e.target.value)} />
        {search && <button onClick={() => onSearch('')} aria-label="Borrar búsqueda"><X size={15} /></button>}
      </div>
      <label className="filter-select"><SlidersHorizontal size={15} aria-hidden="true" /><span className="sr-only">Filtrar por categoría</span>
        <select value={categoryId ?? ''} onChange={(e) => onCategory(e.target.value ? Number(e.target.value) : null)}>
          <option value="">Todas las categorías</option>
          {categories.map((category) => <option value={category.id} key={category.id}>{category.name}</option>)}
        </select>
      </label>
      <label className="filter-select"><span className="sr-only">Filtrar por situación</span>
        <select value={statusId ?? ''} onChange={(e) => onStatus(e.target.value ? Number(e.target.value) : null)}>
          <option value="">Todas las situaciones</option>
          {statuses.map((status) => <option value={status.id} key={status.id}>{status.name.replaceAll('_', ' ')}</option>)}
        </select>
      </label>
    </div>
  )
}
