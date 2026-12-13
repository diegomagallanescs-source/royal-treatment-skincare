import { addDays, fromDateKey, timeToMinutes, toDateKey } from '../utils/dateUtils'

/** Every 'YYYY-MM-DD' from start to end, inclusive. */
export function datesBetween(start, end) {
  const out = []
  for (let d = fromDateKey(start); toDateKey(d) <= end; d = addDays(d, 1)) out.push(toDateKey(d))
  return out
}

const sameSettings = (a, b) =>
  a.closed === b.closed && (a.closed || (a.start === b.start && a.end === b.end)) && (a.note || '') === (b.note || '')

/**
 * Special dates are stored one per day. This merges back-to-back days with the
 * same hours and note into ranges: [{ from, to, days, closed, start, end, note }].
 */
export function groupOverrides(overrides) {
  const sorted = [...overrides].sort((a, b) => a.date.localeCompare(b.date))
  const groups = []
  for (const o of sorted) {
    const last = groups[groups.length - 1]
    if (last && toDateKey(addDays(fromDateKey(last.to), 1)) === o.date && sameSettings(last, o)) {
      last.to = o.date
      last.days += 1
    } else {
      groups.push({ ...o, from: o.date, to: o.date, days: 1 })
    }
  }
  return groups
}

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
