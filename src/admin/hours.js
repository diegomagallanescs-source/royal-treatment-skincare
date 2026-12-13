import { timeToMinutes, toDateKey } from '../utils/dateUtils'

/**
 * Opening hours for one date: a date override wins over the weekly hours.
 * Returns { open, start, end, override } with start/end in minutes.
 */
export function hoursForDate(availability, date) {
  const key = toDateKey(date)
  const override = availability.overrides.find((o) => o.date === key)
  if (override) {
    return override.closed
      ? { open: false, override }
      : { open: true, start: timeToMinutes(override.start), end: timeToMinutes(override.end), override }
  }
  const day = availability.weekly.find((w) => w.day === date.getDay())
  if (!day || !day.open) return { open: false }
  return { open: true, start: timeToMinutes(day.start), end: timeToMinutes(day.end) }
}

/** Do two appointments on the same date overlap in time? */
export function overlaps(a, b) {
  return (
    a.date === b.date &&
    a.startMinutes < b.startMinutes + b.durationMinutes &&
    b.startMinutes < a.startMinutes + a.durationMinutes
  )
}
