import { useEffect, useMemo, useState } from 'react'
import {
  DAY_SHORT,
  addDays,
  formatClock,
  formatRange,
  isSameDay,
  startOfDay,
  startOfWeek,
  toDateKey,
} from '../utils/dateUtils'
import { hoursForDate } from './hours'

const VIEWS = [
  { id: 'day', label: 'Day', days: 1 },
  { id: '3day', label: '3 Days', days: 3 },
  { id: 'week', label: 'Week', days: 7 },
]

const HOUR_PX = 64
const PX_PER_MIN = HOUR_PX / 60
const SLOT_MIN = 30

const isNarrow = () => typeof window !== 'undefined' && window.innerWidth < 700

/** Side-by-side lanes for overlapping appointments within one day. */
function layoutDay(appts) {
  const sorted = [...appts].sort((a, b) => a.startMinutes - b.startMinutes)
  const laneEnds = []
  const placed = sorted.map((a) => {
    let lane = laneEnds.findIndex((end) => end <= a.startMinutes)
    if (lane === -1) lane = laneEnds.length
    laneEnds[lane] = a.startMinutes + a.durationMinutes
    return { appt: a, lane }
  })
  const lanes = Math.max(1, laneEnds.length)
  return placed.map((p) => ({ ...p, lanes }))
}

export default function CalendarView({ appointments, availability, loading, onRangeChange, onSlotClick, onAppointmentClick, onNew }) {
  const [view, setView] = useState(() => (isNarrow() ? 'day' : 'week'))
  const [anchor, setAnchor] = useState(() => startOfDay(new Date()))
  const [now, setNow] = useState(() => new Date())

  useEffect(() => {
    const t = setInterval(() => setNow(new Date()), 60_000)
    return () => clearInterval(t)
  }, [])

  const dayCount = VIEWS.find((v) => v.id === view).days

  // Week view starts on Sunday; Day and 3-Day start on the anchor date
  const days = useMemo(() => {
    const first = view === 'week' ? startOfWeek(anchor) : anchor
    return Array.from({ length: dayCount }, (_, i) => addDays(first, i))
  }, [anchor, view, dayCount])

  // Tell the dashboard which dates are on screen so it loads just those appointments
  const firstKey = toDateKey(days[0])
  const lastKey = toDateKey(days[days.length - 1])
  useEffect(() => {
    onRangeChange?.(firstKey, lastKey)
  }, [firstKey, lastKey, onRangeChange])

  // Visible hours: cover every open period and appointment, default 8 AM – 8 PM
  const [gridStart, gridEnd] = useMemo(() => {
    let lo = 8 * 60
    let hi = 20 * 60
    for (const d of days) {
      const h = hoursForDate(availability, d)
      if (h.open) {
        lo = Math.min(lo, h.start)
        hi = Math.max(hi, h.end)
      }
    }
    for (const a of appointments) {
      if (days.some((d) => toDateKey(d) === a.date)) {
        lo = Math.min(lo, a.startMinutes)
        hi = Math.max(hi, a.startMinutes + a.durationMinutes)
      }
    }
    return [Math.floor(lo / 60) * 60, Math.min(24 * 60, Math.ceil(hi / 60) * 60)]
  }, [days, availability, appointments])

  const hours = []
  for (let m = gridStart; m < gridEnd; m += 60) hours.push(m)
  const slots = []
  for (let m = gridStart; m < gridEnd; m += SLOT_MIN) slots.push(m)

  const step = (dir) => setAnchor((a) => addDays(a, dir * dayCount))

  const nowMinutes = now.getHours() * 60 + now.getMinutes()

  return (
    <section className="adm-cal">
      {/* ── Toolbar ── */}
      <div className="adm-cal-toolbar">
        <div className="adm-cal-nav">
          <button className="adm-btn adm-btn-ghost" onClick={() => setAnchor(startOfDay(new Date()))}>
            Today
          </button>
          <button className="adm-icon-btn" onClick={() => step(-1)} aria-label="Previous">
            ‹
          </button>
          <button className="adm-icon-btn" onClick={() => step(1)} aria-label="Next">
            ›
          </button>
          <h2 className="adm-cal-title">{formatRange(days)}</h2>
        </div>

        <div className="adm-cal-actions">
          <div className="adm-segment" role="tablist" aria-label="Calendar view">
            {VIEWS.map((v) => (
              <button
                key={v.id}
                role="tab"
                aria-selected={view === v.id}
                className={view === v.id ? 'active' : ''}
                onClick={() => setView(v.id)}
              >
                {v.label}
              </button>
            ))}
          </div>
          <button className="adm-btn adm-btn-primary" onClick={onNew}>
            + New appointment
          </button>
        </div>
      </div>

      {/* ── Grid ── */}
      <div className={`adm-cal-scroll${loading ? ' is-loading' : ''}`} aria-busy={loading || undefined}>
        <div className={`adm-cal-grid adm-cal-grid--${view}`} style={{ '--days': dayCount }}>
          {/* Header row */}
          <div className="adm-cal-corner" />
          {days.map((d) => {
            const h = hoursForDate(availability, d)
            return (
              <div key={toDateKey(d)} className={`adm-cal-dayhead${isSameDay(d, now) ? ' today' : ''}`}>
                <span className="adm-cal-dow">{DAY_SHORT[d.getDay()]}</span>
                <span className="adm-cal-date">{d.getDate()}</span>
                <span className="adm-cal-hours">
                  {h.open ? `${formatClock(h.start)} – ${formatClock(h.end)}` : 'Closed'}
                </span>
              </div>
            )
          })}

          {/* Time gutter */}
          <div className="adm-cal-gutter" style={{ height: (gridEnd - gridStart) * PX_PER_MIN }}>
            {hours.map((m) => (
              <span key={m} style={{ top: (m - gridStart) * PX_PER_MIN }}>
                {formatClock(m)}
              </span>
            ))}
          </div>

          {/* Day columns */}
          {days.map((d) => {
            const key = toDateKey(d)
            const h = hoursForDate(availability, d)
            const dayAppts = layoutDay(appointments.filter((a) => a.date === key))
            return (
              <div
                key={key}
                className="adm-cal-col"
                style={{ height: (gridEnd - gridStart) * PX_PER_MIN }}
              >
                {/* Open-hours band (everything else is shaded as closed) */}
                {h.open && (
                  <div
                    className="adm-cal-open"
                    style={{
                      top: (h.start - gridStart) * PX_PER_MIN,
                      height: (h.end - h.start) * PX_PER_MIN,
                    }}
                  />
                )}

                {/* Clickable empty slots */}
                {slots.map((m) => (
                  <button
                    key={m}
                    className={`adm-cal-slot${m % 60 === 0 ? ' hour' : ''}`}
                    style={{ top: (m - gridStart) * PX_PER_MIN, height: SLOT_MIN * PX_PER_MIN }}
                    onClick={() => onSlotClick(key, m)}
                    aria-label={`New appointment ${d.toDateString()} ${formatClock(m)}`}
                  />
                ))}

                {/* Appointments */}
                {dayAppts.map(({ appt, lane, lanes }) => {
                  const short = appt.durationMinutes < 45
                  return (
                    <button
                      key={appt.id}
                      className={`adm-cal-appt${short ? ' short' : ''}`}
                      style={{
                        top: (appt.startMinutes - gridStart) * PX_PER_MIN,
                        height: Math.max(appt.durationMinutes * PX_PER_MIN - 2, 18),
                        left: `calc(${(lane / lanes) * 100}% + 2px)`,
                        width: `calc(${100 / lanes}% - 4px)`,
                      }}
                      onClick={() => onAppointmentClick(appt)}
                    >
                      <span className="adm-cal-appt-time">
                        {formatClock(appt.startMinutes)} – {formatClock(appt.startMinutes + appt.durationMinutes)}
                      </span>
                      <span className="adm-cal-appt-name">
                        {appt.firstName} {appt.lastName}
                      </span>
                      {!short && appt.serviceName && <span className="adm-cal-appt-svc">{appt.serviceName}</span>}
                      {!short && appt.addOnIds.length > 0 && (
                        <span className="adm-cal-appt-svc">+ {appt.addOnIds.length} add-on{appt.addOnIds.length > 1 ? 's' : ''}</span>
                      )}
                    </button>
                  )
                })}

                {/* Current time line */}
                {isSameDay(d, now) && nowMinutes >= gridStart && nowMinutes <= gridEnd && (
                  <div className="adm-cal-now" style={{ top: (nowMinutes - gridStart) * PX_PER_MIN }} />
                )}
              </div>
            )
          })}
        </div>
      </div>

      {!loading && appointments.length === 0 && (
        <p className="adm-cal-empty">
          No appointments in this range. Tap an open time on the calendar or use “New appointment” to add one.
        </p>
      )}
    </section>
  )
}
