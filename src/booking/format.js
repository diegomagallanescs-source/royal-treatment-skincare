import { addDays, formatClock, fromDateKey, startOfWeek, timeToMinutes, toDateKey } from '../utils/dateUtils'
import { priceLabel } from '../data/servicesData'
import { formatDuration } from '../utils/dateUtils'

/**
 * A short one-line subtitle from a service description: the first plain sentence,
 * skipping bullet lines and "Heading:" lines. Returns '' when there isn't one.
 */
export function blurb(description, max = 105) {
  const lines = (description ?? '').split('\n').map((l) => l.trim()).filter(Boolean)
  // Descriptions that are only bullets (e.g. Kenalog) use the first bullet
  const line =
    lines.find((l) => !l.startsWith('•') && !l.endsWith(':')) ?? lines.find((l) => l.startsWith('•'))?.replace(/^•\s*/, '')
  if (!line) return ''
  const firstSentence = line.match(/^.*?[.!?](?=\s|$)/)?.[0] ?? line
  const text = firstSentence.length >= 25 ? firstSentence : line
  return text.length > max ? `${text.slice(0, max).replace(/\s+\S*$/, '')}…` : text
}

/** "14:30" → "2:30 PM" */
export const clock = (hhmm) => formatClock(timeToMinutes(hhmm))

/** "2027-01-07" → "Thursday, January 7, 2027" */
export const longDate = (key) =>
  fromDateKey(key).toLocaleDateString('en-US', { weekday: 'long', month: 'long', day: 'numeric', year: 'numeric' })

/** "2027-01-07" → "Thu, Jan 7" */
export const shortDate = (key) =>
  fromDateKey(key).toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric' })

/** Display-only totals for the summary. The server recalculates everything when booking. */
export function selectionTotals(catalog, serviceId, addOnIds) {
  const byId = new Map(catalog.services.map((s) => [s.id, s]))
  const items = [serviceId, ...addOnIds].map((id) => byId.get(id)).filter(Boolean)
  const minutes = items.reduce((sum, s) => sum + s.durationMinutes, 0)
  const cents = items.reduce((sum, s) => sum + s.priceCents, 0)
  const from = items.some((s) => s.priceFrom)
  return { items, minutes, durationLabel: formatDuration(minutes), priceLabel: priceLabel(cents, from) }
}

/** Visible date range for the week or month view. */
export function rangeFor(view, anchorKey) {
  const anchor = fromDateKey(anchorKey)
  if (view === 'week') {
    const start = startOfWeek(anchor)
    return { from: toDateKey(start), to: toDateKey(addDays(start, 6)) }
  }
  const first = new Date(anchor.getFullYear(), anchor.getMonth(), 1)
  const last = new Date(anchor.getFullYear(), anchor.getMonth() + 1, 0)
  return { from: toDateKey(first), to: toDateKey(last) }
}

/** Google Calendar "add event" link from the booking's ISO start/end. */
export function googleCalendarUrl(booking, studioName, phone) {
  const fmt = (iso) => new Date(iso).toISOString().replace(/[-:]/g, '').replace(/\.\d{3}/, '')
  const services = booking.items.map((i) => i.name).join(', ')
  const manage = `${window.location.origin}/#/booking/${booking.manageToken}`
  const q = new URLSearchParams({
    action: 'TEMPLATE',
    text: `${studioName}: ${services}`,
    dates: `${fmt(booking.startsAt)}/${fmt(booking.endsAt)}`,
    details: `Confirmation: ${booking.confirmationCode}\nNeed to change or cancel? ${manage}\nQuestions: ${phone}`,
  })
  return `https://calendar.google.com/calendar/render?${q}`
}

/** A fresh idempotency key for one booking attempt. */
export function newRequestKey() {
  if (globalThis.crypto?.randomUUID) return crypto.randomUUID()
  return `${Date.now()}-${Math.random().toString(36).slice(2)}`
}
