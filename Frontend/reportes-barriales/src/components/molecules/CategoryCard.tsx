import { Check } from 'lucide-react'
import type { Category } from '../../types/api'
import { CategoryIcon } from '../atoms/CategoryIcon'

export function CategoryCard({ category, selected, onSelect }: {
  category: Category
  selected: boolean
  onSelect: () => void
}) {
  return (
    <button
      type="button"
      className={`category-card category-card--${category.tone}${selected ? ' is-selected' : ''}`}
      aria-pressed={selected}
      onClick={onSelect}
    >
      <span className="category-card__icon"><CategoryIcon name={category.icon} /></span>
      <span className="category-card__label">{category.name}</span>
      {selected && <Check className="category-card__check" size={17} aria-hidden="true" />}
    </button>
  )
}
