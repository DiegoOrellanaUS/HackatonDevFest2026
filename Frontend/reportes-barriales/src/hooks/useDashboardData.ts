import { useCallback, useEffect, useState } from 'react'
import { api, normalizeCategories, normalizeStatuses } from '../api/client'
import type { ApiHealth, Category, District, Neighborhood, Report, ReportStatus } from '../types/api'

type State = {
  health: ApiHealth | null
  categories: Category[]
  statuses: ReportStatus[]
  districts: District[]
  neighborhoods: Neighborhood[]
  reports: Report[]
  loading: boolean
  refreshing: boolean
  error: string | null
}

export function useDashboardData(userId: number | null) {
  const [state, setState] = useState<State>({
    health: null,
    categories: [],
    statuses: [],
    districts: [],
    neighborhoods: [],
    reports: [],
    loading: true,
    refreshing: false,
    error: null,
  })

  const loadData = useCallback(async (refreshing: boolean) => {
    const [healthResult, categoriesResult, statusesResult, districtsResult, neighborhoodsResult, reportsResult] = await Promise.allSettled([
      api.health(), api.categories(), api.statuses(), api.districts(), api.neighborhoods(), api.reports({ usuarioId: userId ?? undefined }),
    ])

    setState((current) => {
      const errors = [categoriesResult, reportsResult]
        .filter((result) => result.status === 'rejected')
        .map((result) => result.reason instanceof Error ? result.reason.message : 'Error al cargar los reportes.')
      return {
        health: healthResult.status === 'fulfilled' ? healthResult.value : null,
        categories: categoriesResult.status === 'fulfilled' ? normalizeCategories(categoriesResult.value) : current.categories,
        statuses: statusesResult.status === 'fulfilled' ? normalizeStatuses(statusesResult.value) : current.statuses,
        districts: districtsResult.status === 'fulfilled' ? districtsResult.value : current.districts,
        neighborhoods: neighborhoodsResult.status === 'fulfilled' ? neighborhoodsResult.value : current.neighborhoods,
        reports: reportsResult.status === 'fulfilled' ? reportsResult.value : current.reports,
        loading: false,
        refreshing: refreshing ? false : current.refreshing,
        error: errors[0] ?? null,
      }
    })
  }, [userId])

  const refresh = useCallback(async () => {
    setState((current) => ({ ...current, refreshing: true, error: null }))
    await loadData(true)
  }, [loadData])

  const vote = useCallback(async (reportId: number) => {
    if (!userId) throw new Error('Crea una cuenta para apoyar este reporte.')
    const report = state.reports.find((item) => item.reporteId === reportId)
    if (!report) return
    const nextVoted = !report.usuarioVoto
    setState((current) => ({ ...current, reports: current.reports.map((item) => item.reporteId === reportId
      ? { ...item, usuarioVoto: nextVoted, totalVotos: Math.max(0, item.totalVotos + (nextVoted ? 1 : -1)) } : item) }))
    try { await api.vote(reportId, userId, nextVoted) }
    catch (error) {
      setState((current) => ({ ...current, reports: current.reports.map((item) => item.reporteId === reportId
        ? { ...item, usuarioVoto: !nextVoted, totalVotos: Math.max(0, item.totalVotos + (nextVoted ? -1 : 1)) } : item) }))
      throw error
    }
  }, [userId, state.reports])

  useEffect(() => {
    const timer = window.setTimeout(() => { void loadData(false) }, 0)
    return () => window.clearTimeout(timer)
  }, [loadData])
  return { ...state, refresh, vote }
}
