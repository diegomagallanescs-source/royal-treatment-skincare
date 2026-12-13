// Small date helpers. All times are the studio's local time.

export const DAY_NAMES = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday']
export const DAY_SHORT = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat']

const pad = (n) => String(n).padStart(2, '0')

/** Date -> 'YYYY-MM-DD' (local) */
export function toDateKey(d) {
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`
}

/** 'YYYY-MM-DD' -> Date at local midnight */
export function fromDateKey(key) {
  const [y, m, d] = key.split('-').map(Number)
  return new Date(y, m - 1, d)
}

export function startOfDay(d) {
  return new Date(d.getFullYear(), d.getMonth(), d.getDate())
}

export function addDays(d, n) {
  const r = new Date(d)
  r.setDate(r.getDate() + n)
  return r
}

/** Week starts on Sunday */
export function startOfWeek(d) {
  return addDays(startOfDay(d), -d.getDay())
}

export function isSameDay(a, b) {
  return toDateKey(a) === toDateKey(b)
}

/** 'HH:mm' -> minutes since midnight */
export function timeToMinutes(t) {
  const [h, m] = t.split(':').map(Number)
  return h * 60 + m
}

/** minutes since midnight -> 'HH:mm' */
export function minutesToTime(min) {
  return `${pad(Math.floor(min / 60))}:${pad(min % 60)}`
}

/** minutes since midnight -> '2:30 PM' */
export function formatClock(min) {
  const h24 = Math.floor(min / 60)
  const m = min % 60
  const suffix = h24 >= 12 ? 'PM' : 'AM'
  const h12 = h24 % 12 === 0 ? 12 : h24 % 12
  return m === 0 ? `${h12} ${suffix}` : `${h12}:${pad(m)} ${suffix}`
}

/** 90 -> '1 hr 30 min' */
export function formatDuration(min) {
  const h = Math.floor(min / 60)
  const m = min % 60
  if (h && m) return `${h} hr ${m} min`
  if (h) return `${h} hr`
  return `${m} min`
}

/** '1 hr 30 min' / '30 min' / '2 hr' -> minutes */
export function parseDuration(text) {
  const h = /(\d+)\s*hr/.exec(text)
  const m = /(\d+)\s*min/.exec(text)
  return (h ? Number(h[1]) * 60 : 0) + (m ? Number(m[1]) : 0)
}

/** Heading for the visible range, e.g. 'Jan 4 – 10, 2027' */
export function formatRange(days) {
  const first = days[0]
  const last = days[days.length - 1]
  const month = (d) => d.toLocaleDateString('en-US', { month: 'short' })
  if (days.length === 1) {
    return first.toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric', year: 'numeric' })
  }
  if (first.getMonth() === last.getMonth()) {
    return `${month(first)} ${first.getDate()} – ${last.getDate()}, ${last.getFullYear()}`
  }
  return `${month(first)} ${first.getDate()} – ${month(last)} ${last.getDate()}, ${last.getFullYear()}`
}
