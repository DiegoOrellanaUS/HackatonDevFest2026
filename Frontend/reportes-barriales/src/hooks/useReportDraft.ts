import { useEffect, useState } from 'react'

const DRAFT_KEY = 'reportes-barriales:draft:v1'

export type ReportDraft = {
  categoryId: number | null
  barrioId: number | null
  latitude: number | null
  longitude: number | null
  title: string
  description: string
  photoName: string
}

const emptyDraft: ReportDraft = {
  categoryId: null,
  barrioId: null,
  latitude: null,
  longitude: null,
  title: '',
  description: '',
  photoName: '',
}

function readDraft(): ReportDraft {
  try {
    const saved = localStorage.getItem(DRAFT_KEY)
    return saved ? { ...emptyDraft, ...(JSON.parse(saved) as Partial<ReportDraft>) } : emptyDraft
  } catch {
    return emptyDraft
  }
}

export function useReportDraft() {
  const [draft, setDraft] = useState<ReportDraft>(readDraft)
  useEffect(() => {
    localStorage.setItem(DRAFT_KEY, JSON.stringify(draft))
  }, [draft])

  const patchDraft = (patch: Partial<ReportDraft>) => setDraft((current) => ({ ...current, ...patch }))
  const clearDraft = () => {
    localStorage.removeItem(DRAFT_KEY)
    setDraft(emptyDraft)
  }
  return { draft, patchDraft, clearDraft }
}
