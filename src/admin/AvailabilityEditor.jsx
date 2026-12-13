import { useState } from 'react'
import { DAY_NAMES, formatClock, fromDateKey, timeToMinutes, toDateKey } from '../utils/dateUtils'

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
  const [newOverride, setNewOverride] = useState({ date: '', closed: true, start: '10:00', end: '18:00', note: '' })
  const [overrideError, setOverrideError] = useState('')

  const dirty = JSON.stringify(draft) !== JSON.stringify(availability)

  const updateDay = (day, patch) =>
    setDraft((d) => ({ ...d, weekly: d.weekly.map((w) => (w.day === day ? { ...w, ...patch } : w)) }))

  const weeklyErrors = Object.fromEntries(
    draft.weekly.filter((w) => w.open).map((w) => [w.day, rangeError(w.start, w.end)]),
  )
  const hasErrors = Object.values(weeklyErrors).some(Boolean)

  const addOverride = () => {
    if (!newOverride.date) return setOverrideError('Choose a date.')
    if (draft.overrides.some((o) => o.date === newOverride.date))
      return setOverrideError('That date already has special hours. Remove it first.')
    if (!newOverride.closed) {
      const err = rangeError(newOverride.start, newOverride.end)
      if (err) return setOverrideError(err)
    }
    setOverrideError('')
    setDraft((d) => ({
      ...d,
      overrides: [...d.overrides, { ...newOverride, note: newOverride.note.trim().slice(0, 100) }].sort((a, b) =>
        a.date.localeCompare(b.date),
      ),
    }))
    setNewOverride((o) => ({ ...o, date: '', note: '' }))
  }

  const removeOverride = (date) => setDraft((d) => ({ ...d, overrides: d.overrides.filter((o) => o.date !== date) }))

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
            <p className="adm-muted">Days off, holidays, or one-off hours that replace the weekly schedule.</p>
          </div>
        </div>

        <div className="adm-override-form">
          <label className="adm-field">
            <span>Date</span>
            <input
              type="date"
              min={today}
              value={newOverride.date}
              onChange={(e) => setNewOverride((o) => ({ ...o, date: e.target.value }))}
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
            + Add date
          </button>
        </div>
        {overrideError && <p className="adm-error">{overrideError}</p>}

        {draft.overrides.length === 0 ? (
          <p className="adm-muted adm-empty-note">No special dates yet.</p>
        ) : (
          <ul className="adm-override-list">
            {draft.overrides.map((o) => (
              <li key={o.date}>
                <div>
                  <strong>
                    {fromDateKey(o.date).toLocaleDateString('en-US', {
                      weekday: 'short',
                      month: 'short',
                      day: 'numeric',
                      year: 'numeric',
                    })}
                  </strong>
                  <span className="adm-muted">
                    {' '}
                    · {o.closed ? 'Closed' : `${formatClock(timeToMinutes(o.start))} – ${formatClock(timeToMinutes(o.end))}`}
                    {o.note && ` · ${o.note}`}
                  </span>
                </div>
                <button type="button" className="adm-btn adm-btn-danger-outline adm-btn-sm" onClick={() => removeOverride(o.date)}>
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
