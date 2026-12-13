// Admin API client. All calls go to the ASP.NET API; the admin session is an
// HTTP-only cookie, so no token is ever stored in JavaScript or localStorage.

import { ApiError, request } from '../api/client'
import { minutesToTime } from '../utils/dateUtils'
import { groupOverrides } from './hours'

export { ApiError }

// ── Auth ────────────────────────────────────────────────────────────────────
export const login = (username, password) =>
  request('/auth/login', { method: 'POST', body: { username, password } })

export const logout = () => request('/auth/logout', { method: 'POST' })

export const getSession = () => request('/auth/me')

// ── Services (treatments + add-ons) ─────────────────────────────────────────
export async function getAdminCatalog() {
  const { services } = await request('/services')
  const option = (s) => ({ id: s.id, name: s.name, minutes: s.durationMinutes, price: s.priceLabel })
  return {
    treatments: services.filter((s) => !s.isAddOn).map(option),
    addOns: services.filter((s) => s.isAddOn).map(option),
  }
}

/** Display-only total; the server recalculates when saving. */
export function totalMinutes(catalog, serviceId, addOnIds = []) {
  const main = catalog.treatments.find((t) => t.id === serviceId)?.minutes ?? 0
  return addOnIds.reduce((sum, id) => sum + (catalog.addOns.find((a) => a.id === id)?.minutes ?? 0), main)
}

// ── Appointments ────────────────────────────────────────────────────────────
const fromDto = (a) => ({
  id: a.id,
  confirmationCode: a.confirmationCode,
  status: a.status,
  source: a.source,
  firstName: a.firstName,
  lastName: a.lastName,
  phone: a.phone,
  serviceId: a.serviceId,
  serviceName: a.serviceName,
  addOnIds: a.addOnIds,
  items: a.items,
  date: a.date,
  startMinutes: a.startMinutes,
  durationMinutes: a.durationMinutes,
  totalPriceLabel: a.totalPriceLabel,
  notes: a.notes ?? '',
})

const toPayload = (input) => ({
  firstName: input.firstName,
  lastName: input.lastName,
  phone: input.phone,
  serviceId: input.serviceId,
  addOnIds: input.addOnIds,
  date: input.date,
  startTime: minutesToTime(input.startMinutes),
  notes: input.notes,
  allowOutsideHours: Boolean(input.allowOutsideHours),
})

/** Booked appointments in [from, to] (studio-local 'YYYY-MM-DD', inclusive). */
export async function listAppointments(from, to) {
  const list = await request(`/admin/appointments?from=${from}&to=${to}`)
  return list.map(fromDto)
}

export async function createAppointment(input) {
  return fromDto(await request('/admin/appointments', { method: 'POST', body: toPayload(input) }))
}

export async function updateAppointment(id, input) {
  return fromDto(await request(`/admin/appointments/${id}`, { method: 'PUT', body: toPayload(input) }))
}

/** Soft delete on the server: marked Cancelled, slot freed, history kept. */
export const deleteAppointment = (id) => request(`/admin/appointments/${id}`, { method: 'DELETE' })

// ── Hours & special dates ───────────────────────────────────────────────────
const fromSchedule = (s) => ({
  weekly: s.weekly.map((w) => ({ day: w.dayOfWeek, open: w.isOpen, start: w.openTime, end: w.closeTime })),
  overrides: s.overrides.map((o) => ({
    date: o.date,
    closed: o.isClosed,
    start: o.openTime ?? '10:00',
    end: o.closeTime ?? '18:00',
    note: o.note ?? '',
  })),
})

export async function getAvailability() {
  return fromSchedule(await request('/admin/schedule'))
}

/**
 * Saves weekly hours, then applies special-date additions/removals.
 * Diffs against the server's current schedule (not the browser's copy), so
 * retrying after a partial failure is safe. Returns the schedule as saved.
 */
export async function saveAvailability(next) {
  const previous = await getAvailability()

  await request('/admin/schedule/weekly', {
    method: 'PUT',
    body: {
      days: next.weekly.map((w) => ({ dayOfWeek: w.day, isOpen: w.open, openTime: w.start, closeTime: w.end })),
    },
  })

  const before = new Set(previous.overrides.map((o) => o.date))
  const after = new Set(next.overrides.map((o) => o.date))

  // One request per range (e.g. a whole week off), not one per day
  const removed = groupOverrides(previous.overrides.filter((o) => !after.has(o.date)).map((o) => ({ ...o, closed: true, note: '' })))
  for (const r of removed) {
    await request(`/admin/schedule/overrides?from=${r.from}&to=${r.to}`, { method: 'DELETE' })
  }

  const added = groupOverrides(next.overrides.filter((o) => !before.has(o.date)))
  for (const r of added) {
    await request('/admin/schedule/overrides', {
      method: 'POST',
      body: {
        date: r.from,
        endDate: r.to,
        isClosed: r.closed,
        openTime: r.closed ? null : r.start,
        closeTime: r.closed ? null : r.end,
        note: r.note || null,
      },
    })
  }

  return getAvailability()
}
