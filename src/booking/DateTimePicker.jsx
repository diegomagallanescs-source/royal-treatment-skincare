import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import { getAvailability } from '../api/booking'
import { DAY_SHORT, addDays, fromDateKey, startOfWeek, toDateKey } from '../utils/dateUtils'
import { clock, rangeFor } from './format'
import CallUsPanel from './CallUsPanel'

const REFRESH_MS = 60_000
const MAX_WEEKS_AHEAD = 13 // ~90 days, matches the API's booking window

/**
 * Week / month calendar of open days, then the open start times for the chosen day.
 * Availability is display-only: the API re-checks everything when the booking is submitted.
 */
export default function DateTimePicker({ serviceId, addOnIds, selectedDate, selectedTime, onSelect, notice, refreshKey, stepNumber = 3 }) {
  const todayKey = toDateKey(new Date())
  const [view, setView] = useState('week')
  const [anchor, setAnchor] = useState(selectedDate || todayKey)
  const [days, setDays] = useState(null) // { 'yyyy-MM-dd': { isOpen, slots } }
  const [status, setStatus] = useState('loading') // loading | ready | error
  const [activeDay, setActiveDay] = useState(selectedDate || null)
  const abortRef = useRef(null)

  const range = useMemo(() => rangeFor(view, anchor), [view, anchor])
  const addOnKey = addOnIds.join(',')

  const load = useCallback(
    async (quiet = false) => {
      abortRef.current?.abort()
      const controller = new AbortController()
      abortRef.current = controller
      if (!quiet) setStatus('loading')
      try {
        const result = await getAvailability(
          { serviceId, addOnIds: addOnKey ? addOnKey.split(',').map(Number) : [], from: range.from, to: range.to },
          controller.signal,
        )
        setDays(Object.fromEntries(result.days.map((d) => [d.date, d])))
        setStatus('ready')
      } catch (err) {
        if (controller.signal.aborted) return
        // A quiet background refresh failing shouldn't wipe what's on screen
        if (!quiet) setStatus('error')
      }
    },
    [serviceId, addOnKey, range.from, range.to],
  )

  // Load whenever the treatment, add-ons, range — or a forced refresh — changes
  useEffect(() => {
    load()
    return () => abortRef.current?.abort()
  }, [load, refreshKey])

  // Keep it fresh while the page sits open: on returning to the tab and every minute
  useEffect(() => {
    const onVisible = () => document.visibilityState === 'visible' && load(true)
    document.addEventListener('visibilitychange', onVisible)
    window.addEventListener('focus', onVisible)
    const timer = setInterval(() => document.visibilityState === 'visible' && load(true), REFRESH_MS)
    return () => {
      document.removeEventListener('visibilitychange', onVisible)
      window.removeEventListener('focus', onVisible)
      clearInterval(timer)
    }
  }, [load])

  // Pick the first open day in view if nothing in view is selected
  useEffect(() => {
    if (status !== 'ready' || !days) return
    if (activeDay && days[activeDay]?.slots.length) return
    const first = Object.values(days).find((d) => d.slots.length)
    setActiveDay(first ? first.date : null)
  }, [status, days, activeDay])

  const thisWeekStart = toDateKey(startOfWeek(new Date()))
  const lastAllowed = toDateKey(addDays(new Date(), MAX_WEEKS_AHEAD * 7))
  const canGoBack = range.from > (view === 'week' ? thisWeekStart : toDateKey(new Date(new Date().getFullYear(), new Date().getMonth(), 1)))
  const canGoForward = range.to < lastAllowed

  const step = (dir) => {
    const a = fromDateKey(anchor)
    const next = view === 'week' ? addDays(a, dir * 7) : new Date(a.getFullYear(), a.getMonth() + dir, 1)
    setAnchor(toDateKey(next))
    setActiveDay(null)
  }

  const switchView = (v) => {
    setView(v)
    setAnchor(activeDay || todayKey)
  }

  const heading =
    view === 'week'
      ? range.from === thisWeekStart
        ? 'This week'
        : `Week of ${fromDateKey(range.from).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })}`
      : fromDateKey(range.from).toLocaleDateString('en-US', { month: 'long', year: 'numeric' })

  const active = activeDay && days?.[activeDay]
  const groups = groupSlots(active?.slots ?? [])
  const anyOpenInView = days && Object.values(days).some((d) => d.slots.length)

  return (
    <section className="bk-card bk-picker" aria-labelledby="pick-title">
      <div className="bk-picker-head">
        <div>
          <p className="bk-eyebrow">Step {stepNumber} · Date &amp; time</p>
          <h2 id="pick-title" className="bk-h2">Choose a day</h2>
        </div>
        <div className="bk-segment" role="tablist" aria-label="Calendar view">
          {['week', 'month'].map((v) => (
            <button key={v} role="tab" aria-selected={view === v} className={view === v ? 'active' : ''} onClick={() => switchView(v)}>
              {v === 'week' ? 'Week' : 'Month'}
            </button>
          ))}
        </div>
      </div>

      {notice && (
        <p className="bk-notice" role="alert">
          {notice}
        </p>
      )}

      <div className="bk-range-nav">
        <button type="button" className="bk-icon-btn" onClick={() => step(-1)} disabled={!canGoBack} aria-label="Previous">
          ‹
        </button>
        <span className="bk-range-title">{heading}</span>
        <button type="button" className="bk-icon-btn" onClick={() => step(1)} disabled={!canGoForward} aria-label="Next">
          ›
        </button>
      </div>

      {status === 'error' ? (
        <CallUsPanel
          compact
          title="We couldn’t load open times"
          message="Our booking calendar isn’t responding right now."
          onRetry={() => load()}
        />
      ) : view === 'week' ? (
        <WeekStrip range={range} days={days} loading={status === 'loading'} activeDay={activeDay} todayKey={todayKey} onPick={setActiveDay} />
      ) : (
        <MonthGrid range={range} days={days} loading={status === 'loading'} activeDay={activeDay} todayKey={todayKey} onPick={setActiveDay} />
      )}

      {status === 'ready' && (
        <div className="bk-slots" aria-live="polite">
          {active ? (
            <>
              <h3 className="bk-slots-title">
                {fromDateKey(active.date).toLocaleDateString('en-US', { weekday: 'long', month: 'long', day: 'numeric' })}
              </h3>
              {groups.map(([label, slots]) => (
                <div key={label} className="bk-slot-group">
                  <span className="bk-slot-label">{label}</span>
                  <div className="bk-slot-grid">
                    {slots.map((t) => (
                      <button
                        key={t}
                        type="button"
                        className={`bk-slot${selectedDate === active.date && selectedTime === t ? ' selected' : ''}`}
                        onClick={() => onSelect(active.date, t)}
                      >
                        {clock(t)}
                      </button>
                    ))}
                  </div>
                </div>
              ))}
            </>
          ) : (
            <p className="bk-empty">
              {anyOpenInView
                ? 'Pick a day above to see open times.'
                : `No open times ${view === 'week' ? 'this week' : 'this month'}. Try the next ${view}.`}
            </p>
          )}
        </div>
      )}
    </section>
  )
}

function dayState(d, key, todayKey) {
  if (!d) return { label: '', disabled: true }
  if (key < todayKey) return { label: '', disabled: true, past: true }
  if (!d.isOpen) return { label: 'Closed', disabled: true }
  if (!d.slots.length) return { label: 'Full', disabled: true }
  return { label: `${d.slots.length} open`, disabled: false }
}

function WeekStrip({ range, days, loading, activeDay, todayKey, onPick }) {
  const start = fromDateKey(range.from)
  return (
    <div className="bk-week">
      {Array.from({ length: 7 }, (_, i) => {
        const date = addDays(start, i)
        const key = toDateKey(date)
        const s = loading ? { label: '', disabled: true } : dayState(days?.[key], key, todayKey)
        return (
          <button
            key={key}
            type="button"
            className={`bk-day${activeDay === key ? ' active' : ''}${s.disabled ? ' disabled' : ''}${key === todayKey ? ' today' : ''}${loading ? ' loading' : ''}`}
            disabled={s.disabled}
            onClick={() => onPick(key)}
            aria-pressed={activeDay === key}
          >
            <span className="bk-day-dow">{DAY_SHORT[date.getDay()]}</span>
            <span className="bk-day-num">{date.getDate()}</span>
            <span className="bk-day-label">{s.label}</span>
          </button>
        )
      })}
    </div>
  )
}

function MonthGrid({ range, days, loading, activeDay, todayKey, onPick }) {
  const first = fromDateKey(range.from)
  const last = fromDateKey(range.to)
  const blanks = first.getDay()
  const cells = []
  for (let i = 0; i < blanks; i++) cells.push(null)
  for (let d = 1; d <= last.getDate(); d++) cells.push(new Date(first.getFullYear(), first.getMonth(), d))

  return (
    <div className="bk-month">
      {DAY_SHORT.map((d) => (
        <span key={d} className="bk-month-dow">
          {d.slice(0, 2)}
        </span>
      ))}
      {cells.map((date, i) => {
        if (!date) return <span key={`b${i}`} />
        const key = toDateKey(date)
        const s = loading ? { disabled: true } : dayState(days?.[key], key, todayKey)
        return (
          <button
            key={key}
            type="button"
            className={`bk-mday${activeDay === key ? ' active' : ''}${s.disabled ? ' disabled' : ' open'}${key === todayKey ? ' today' : ''}`}
            disabled={s.disabled}
            onClick={() => onPick(key)}
            aria-label={`${date.toDateString()}${s.label ? `, ${s.label}` : ''}`}
          >
            {date.getDate()}
          </button>
        )
      })}
    </div>
  )
}

function groupSlots(slots) {
  const groups = [
    ['Morning', slots.filter((t) => t < '12:00')],
    ['Afternoon', slots.filter((t) => t >= '12:00' && t < '17:00')],
    ['Evening', slots.filter((t) => t >= '17:00')],
  ]
  return groups.filter(([, s]) => s.length)
}
