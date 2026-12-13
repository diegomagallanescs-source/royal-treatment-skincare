import { apiUrl, request } from './client'

// ── Public booking endpoints ────────────────────────────────────────────────

export const getCatalog = (signal) => request('/services', { signal })

export function getAvailability({ serviceId, addOnIds = [], from, to }, signal) {
  const q = new URLSearchParams({ serviceId: String(serviceId), from, to })
  if (addOnIds.length) q.set('addOnIds', addOnIds.join(','))
  return request(`/availability?${q}`, { signal })
}

/** The browser sends only choices; the server looks up durations and prices. */
export function createBooking(payload, idempotencyKey) {
  return request('/bookings', {
    method: 'POST',
    body: payload,
    headers: { 'Idempotency-Key': idempotencyKey },
  })
}

export const getBooking = (token) => request(`/bookings/${encodeURIComponent(token)}`)

export const cancelBooking = (token) =>
  request(`/bookings/${encodeURIComponent(token)}/cancel`, { method: 'POST' })

export const calendarFileUrl = (token) => apiUrl(`/bookings/${encodeURIComponent(token)}/calendar.ics`)
