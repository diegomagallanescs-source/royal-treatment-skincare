import { useState } from 'react'
import { DAY_NAMES, formatClock, fromDateKey, timeToMinutes, toDateKey } from '../utils/dateUtils'
import { datesBetween, groupOverrides } from './hours'

const MAX_RANGE_DAYS = 366

const shortLabel = (key) => fromDateKey(key).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })

/** "Wed, Dec 24, 2027" or "Wed, Dec 24 – Fri, Jan 2, 2028" */
function rangeLabel(from, to) {
  const opts = { weekday: 'short', month: 'short', day: 'numeric' }
  const a = fromDateKey(from)
  const b = fromDateKey(to)
  if (from === to) return a.toLocaleDateString('en-US', { ...opts, year: 'numeric' })
  const sameYear = a.getFullYear() === b.getFullYear()
  return `${a.toLocaleDateString('en-US', sameYear ? opts : { ...opts, year: 'numeric' })} – ${b.toLocaleDateString('en-US', {
    ...opts,
    year: 'numeric',
  })}`
}

// Show Monday first — easier to scan for a business week
const DAY_ORDER = [1, 2, 3, 4, 5, 6, 0]

function rangeError(start, end) {
  if (!start || !end) return 'Set both times.'
  if (timeToMinutes(end) <= timeToMinutes(start)) return 'Closing time must be after opening time.'
  return ''
}

export default function AvailabilityEditor({ availability, onSave }) {
  const [draft, setDraft] = useState(() => structuredClone(availability))
  const [saving, setSaving] = useState(false)
  const [savedAt, setSavedAt] = useState(null)
  const [saveError, setSaveError] = useState('')
  const [newOverride, setNewOverride] = useState({ date: '', endDate: '', closed: true, start: '10:00', end: '18:00', note: '' })
  const [overrideError, setOverrideError] = useState('')

  const dirty = JSON.stringify(draft) !== JSON.stringify(availability)

  const updateDay = (day, patch) =>
    setDraft((d) => ({ ...d, weekly: d.weekly.map((w) => (w.day === day ? { ...w, ...patch } : w)) }))

  const weeklyErrors = Object.fromEntries(
    draft.weekly.filter((w) => w.open).map((w) => [w.day, rangeError(w.start, w.end)]),
  )
  const hasErrors = Object.values(weeklyErrors).some(Boolean)

  const addOverride = () => {
    const { date: start, closed, start: open, end: close } = newOverride
    const end = newOverride.endDate || start
    if (!start) return setOverrideError('Choose a start date.')
    if (end < start) return setOverrideError('The end date must be on or after the start date.')
    const dates = datesBetween(start, end)
    if (dates.length > MAX_RANGE_DAYS) return setOverrideError(`Choose at most ${MAX_RANGE_DAYS} days at a time.`)

    const taken = dates.filter((d) => draft.overrides.some((o) => o.date === d))
    if (taken.length)
      return setOverrideError(
        `${taken.slice(0, 3).map(shortLabel).join(', ')}${taken.length > 3 ? ' and others' : ''} already ${
          taken.length === 1 ? 'has' : 'have'
        } special hours. Remove ${taken.length === 1 ? 'it' : 'them'} first.`,
      )
    if (!closed) {
      const err = rangeError(open, close)
      if (err) return setOverrideError(err)
    }

    setOverrideError('')
    const note = newOverride.note.trim().slice(0, 100)
    setDraft((d) => ({
      ...d,
      overrides: [...d.overrides, ...dates.map((date) => ({ date, closed, start: open, end: close, note }))].sort((a, b) =>
        a.date.localeCompare(b.date),
      ),
    }))
    setNewOverride((o) => ({ ...o, date: '', endDate: '', note: '' }))
  }

  // Removes a whole range (one row in the list)
  const removeRange = (from, to) =>
    setDraft((d) => ({ ...d, overrides: d.overrides.filter((o) => o.date < from || o.date > to) }))

  const ranges = groupOverrides(draft.overrides)
  const rangeDays = newOverride.date ? datesBetween(newOverride.date, newOverride.endDate || newOverride.date).length : 0

  const handleSave = async () => {
    if (hasErrors) return
    setSaving(true)
    setSaveError('')
    try {
      await onSave(draft)
      setSavedAt(new Date())
    } catch (err) {
      setSaveError(
        err.isUnexpected
          ? 'Couldn’t save: the server didn’t respond. Check your connection and try again.'
          : err.fields
            ? Object.values(err.fields).join(' ')
            : err.message,
      )
    } finally {
      setSaving(false)
    }
  }

  const today = toDateKey(new Date())

  return (
    <section className="adm-hours">
      <div className="adm-card">
        <div className="adm-card-head">
          <div>
            <h2>Weekly hours</h2>
            <p className="adm-muted">Your regular schedule. Clients can only book inside these hours.</p>
          </div>
        </div>

        <ul className="adm-week-list">
          {DAY_ORDER.map((dayIdx) => {
            const w = draft.weekly.find((x) => x.day === dayIdx)
            return (
              <li key={dayIdx} className={`adm-week-row${w.open ? '' : ' closed'}`}>
                <label className="adm-switch">
                  <input type="checkbox" checked={w.open} onChange={(e) => updateDay(dayIdx, { open: e.target.checked })} />
                  <span className="adm-switch-track" aria-hidden="true" />
                  <span className="adm-week-day">{DAY_NAMES[dayIdx]}</span>
                </label>

                {w.open ? (
                  <div className="adm-week-times">
                    <input
                      type="time"
                      step={900}
                      value={w.start}
                      onChange={(e) => updateDay(dayIdx, { start: e.target.value })}
                      aria-label={`${DAY_NAMES[dayIdx]} opening time`}
                    />
                    <span className="adm-muted">to</span>
                    <input
                      type="time"
                      step={900}
                      value={w.end}
                      onChange={(e) => updateDay(dayIdx, { end: e.target.value })}
                      aria-label={`${DAY_NAMES[dayIdx]} closing time`}
                    />
                  </div>
                ) : (
                  <span className="adm-muted adm-week-closed">Closed</span>
                )}

                {weeklyErrors[dayIdx] && <small className="adm-field-error adm-week-error">{weeklyErrors[dayIdx]}</small>}
              </li>
            )
          })}
        </ul>
      </div>

      <div className="adm-card">
        <div className="adm-card-head">
          <div>
            <h2>Special dates</h2>
            <p className="adm-muted">
              Time off, holidays, or one-off hours that replace the weekly schedule. Pick one day, or a start and end
              date for a stretch of time off.
            </p>
          </div>
        </div>

        <div className="adm-override-form">
          <label className="adm-field">
            <span>Start date</span>
            <input
              type="date"
              min={today}
              value={newOverride.date}
              onChange={(e) =>
                setNewOverride((o) => ({
                  ...o,
                  date: e.target.value,
                  // keep the end date valid when the start moves past it
                  endDate: o.endDate && o.endDate < e.target.value ? '' : o.endDate,
                }))
              }
            />
          </label>
          <label className="adm-field">
            <span>End date (optional)</span>
            <input
              type="date"
              min={newOverride.date || today}
              value={newOverride.endDate}
              onChange={(e) => setNewOverride((o) => ({ ...o, endDate: e.target.value }))}
              aria-describedby="range-hint"
            />
          </label>
          <label className="adm-field">
            <span>Hours</span>
            <select
              value={newOverride.closed ? 'closed' : 'custom'}
              onChange={(e) => setNewOverride((o) => ({ ...o, closed: e.target.value === 'closed' }))}
            >
              <option value="closed">Closed all day</option>
              <option value="custom">Custom hours</option>
            </select>
          </label>
          {!newOverride.closed && (
            <div className="adm-field">
              <span>From – to</span>
              <div className="adm-week-times">
                <input
                  type="time"
                  step={900}
                  value={newOverride.start}
                  onChange={(e) => setNewOverride((o) => ({ ...o, start: e.target.value }))}
                  aria-label="Opening time"
                />
                <span className="adm-muted">to</span>
                <input
                  type="time"
                  step={900}
                  value={newOverride.end}
                  onChange={(e) => setNewOverride((o) => ({ ...o, end: e.target.value }))}
                  aria-label="Closing time"
                />
              </div>
            </div>
          )}
          <label className="adm-field">
            <span>Note (optional)</span>
            <input
              value={newOverride.note}
              maxLength={100}
              placeholder="e.g. Holiday"
              onChange={(e) => setNewOverride((o) => ({ ...o, note: e.target.value }))}
            />
          </label>
          <button type="button" className="adm-btn adm-btn-ghost adm-override-add" onClick={addOverride}>
            {rangeDays > 1 ? `+ Add ${rangeDays} days` : '+ Add date'}
          </button>
        </div>
        <p id="range-hint" className="adm-muted adm-range-hint">
          {rangeDays > 1
            ? `${rangeLabel(newOverride.date, newOverride.endDate)} · ${rangeDays} days`
            : 'Leave the end date empty for a single day.'}
        </p>
        {overrideError && <p className="adm-error">{overrideError}</p>}

        {ranges.length === 0 ? (
          <p className="adm-muted adm-empty-note">No special dates yet.</p>
        ) : (
          <ul className="adm-override-list">
            {ranges.map((r) => (
              <li key={r.from}>
                <div>
                  <strong>{rangeLabel(r.from, r.to)}</strong>
                  <span className="adm-muted">
                    {r.days > 1 && ` · ${r.days} days`}
                    {' · '}
                    {r.closed ? 'Closed' : `${formatClock(timeToMinutes(r.start))} – ${formatClock(timeToMinutes(r.end))}`}
                    {r.note && ` · ${r.note}`}
                  </span>
                </div>
                <button
                  type="button"
                  className="adm-btn adm-btn-danger-outline adm-btn-sm"
                  onClick={() => removeRange(r.from, r.to)}
                  aria-label={`Remove ${rangeLabel(r.from, r.to)}`}
                >
                  Remove
                </button>
              </li>
            ))}
          </ul>
        )}
      </div>

      <div className={`adm-savebar${dirty ? ' visible' : ''}`}>
        <span role={saveError ? 'alert' : undefined} className={saveError ? 'adm-savebar-error' : ''}>
          {saveError || (dirty ? 'You have unsaved changes.' : savedAt ? 'All changes saved.' : '')}
        </span>
        <div>
          <button
            type="button"
            className="adm-btn adm-btn-ghost"
            disabled={!dirty || saving}
            onClick={() => setDraft(structuredClone(availability))}
          >
            Discard
          </button>
          <button type="button" className="adm-btn adm-btn-primary" disabled={!dirty || saving || hasErrors} onClick={handleSave}>
            {saving ? 'Saving…' : 'Save hours'}
          </button>
        </div>
      </div>
    </section>
  )
}
