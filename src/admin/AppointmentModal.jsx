import { useEffect, useMemo, useState } from 'react'
import { totalMinutes } from './api'
import { formatClock, formatDuration, fromDateKey, minutesToTime, timeToMinutes } from '../utils/dateUtils'
import { hoursForDate, overlaps } from './hours'

const NAME_RE = /^[\p{L}][\p{L}\p{M}' .-]{0,49}$/u

function formatPhone(raw) {
  const d = raw.replace(/\D/g, '').slice(0, 10)
  if (d.length < 4) return d
  if (d.length < 7) return `(${d.slice(0, 3)}) ${d.slice(3)}`
  return `(${d.slice(0, 3)}) ${d.slice(3, 6)}-${d.slice(6)}`
}

/**
 * Create / edit an appointment.
 * `initial` is either an existing appointment (edit) or { date, startMinutes } (new).
 */
export default function AppointmentModal({ initial, catalog, appointments, availability, supportPhone, onSave, onDelete, onClose }) {
  const isEdit = Boolean(initial?.id)

  const [form, setForm] = useState(() => ({
    firstName: initial?.firstName ?? '',
    lastName: initial?.lastName ?? '',
    phone: initial?.phone ?? '',
    serviceId: initial?.serviceId ?? '',
    addOnIds: initial?.addOnIds ?? [],
    date: initial?.date ?? '',
    time: initial?.startMinutes != null ? minutesToTime(initial.startMinutes) : '',
    notes: initial?.notes ?? '',
  }))
  const [errors, setErrors] = useState({})
  const [saving, setSaving] = useState(false)
  const [confirmDelete, setConfirmDelete] = useState(false)
  const [allowOutsideHours, setAllowOutsideHours] = useState(false)
  const [serverError, setServerError] = useState('')

  // Turn an API failure into field messages or one message at the top of the footer
  const showApiError = (err) => {
    if (err.code === 'VALIDATION_FAILED' && err.fields) {
      const { startTime, ...rest } = err.fields
      setErrors(startTime ? { ...rest, time: startTime } : rest)
      setServerError('')
    } else if (err.isUnexpected) {
      setServerError('Couldn’t save: the server didn’t respond. Check your internet connection and try again.')
    } else {
      setServerError(err.message)
    }
  }

  // Close on Escape
  useEffect(() => {
    const onKey = (e) => e.key === 'Escape' && onClose()
    window.addEventListener('keydown', onKey)
    document.body.style.overflow = 'hidden'
    return () => {
      window.removeEventListener('keydown', onKey)
      document.body.style.overflow = ''
    }
  }, [onClose])

  const set = (field) => (e) => setForm((f) => ({ ...f, [field]: e.target.value }))

  const toggleAddOn = (id) =>
    setForm((f) => ({
      ...f,
      addOnIds: f.addOnIds.includes(id) ? f.addOnIds.filter((x) => x !== id) : [...f.addOnIds, id],
    }))

  const serviceId = form.serviceId === '' ? null : Number(form.serviceId)
  const duration = serviceId ? totalMinutes(catalog, serviceId, form.addOnIds) : 0
  const startMinutes = form.time ? timeToMinutes(form.time) : null

  // Live hints: outside opening hours (warning) and overlap (blocking)
  const outsideHours = useMemo(() => {
    if (!form.date || startMinutes == null || !duration) return false
    const h = hoursForDate(availability, fromDateKey(form.date))
    return !h.open || startMinutes < h.start || startMinutes + duration > h.end
  }, [form.date, startMinutes, duration, availability])

  const conflict = useMemo(() => {
    if (!form.date || startMinutes == null || !duration) return null
    const candidate = { date: form.date, startMinutes, durationMinutes: duration }
    return appointments.find((a) => a.id !== initial?.id && overlaps(a, candidate)) ?? null
  }, [form.date, startMinutes, duration, appointments, initial])

  const validate = () => {
    const e = {}
    if (!NAME_RE.test(form.firstName.trim())) e.firstName = 'Enter a first name (letters only).'
    if (!NAME_RE.test(form.lastName.trim())) e.lastName = 'Enter a last name (letters only).'
    if (form.phone.replace(/\D/g, '').length !== 10) e.phone = 'Enter a 10-digit phone number.'
    if (!serviceId) e.serviceId = 'Choose a treatment.'
    if (!form.date) e.date = 'Choose a date.'
    if (!form.time) e.time = 'Choose a start time.'
    if (form.notes.length > 500) e.notes = 'Notes must be 500 characters or fewer.'
    if (conflict) e.time = 'This overlaps another appointment.'
    return e
  }

  const handleSubmit = async (ev) => {
    ev.preventDefault()
    const e = validate()
    setErrors(e)
    if (Object.keys(e).length) return

    setSaving(true)
    setServerError('')
    try {
      await onSave({
        firstName: form.firstName.trim(),
        lastName: form.lastName.trim(),
        phone: form.phone,
        serviceId,
        addOnIds: form.addOnIds,
        date: form.date,
        startMinutes,
        durationMinutes: duration,
        notes: form.notes.trim(),
        allowOutsideHours: outsideHours && allowOutsideHours,
      })
    } catch (err) {
      showApiError(err)
    } finally {
      setSaving(false)
    }
  }

  const handleDelete = async () => {
    setSaving(true)
    setServerError('')
    try {
      await onDelete(initial.id)
    } catch (err) {
      showApiError(err)
      setConfirmDelete(false)
    } finally {
      setSaving(false)
    }
  }

  // Start times every 15 minutes, 6 AM – 10 PM
  const timeOptions = []
  for (let m = 6 * 60; m <= 22 * 60; m += 15) timeOptions.push(m)

  return (
    <div className="adm-modal-backdrop" onMouseDown={(e) => e.target === e.currentTarget && onClose()}>
      <form className="adm-modal" onSubmit={handleSubmit} noValidate role="dialog" aria-modal="true" aria-labelledby="appt-title">
        <header className="adm-modal-head">
          <h2 id="appt-title">{isEdit ? 'Edit appointment' : 'New appointment'}</h2>
          <button type="button" className="adm-icon-btn" onClick={onClose} aria-label="Close">
            ✕
          </button>
        </header>

        <div className="adm-modal-body">
          <div className="adm-row">
            <label className="adm-field">
              <span>First name</span>
              <input value={form.firstName} onChange={set('firstName')} maxLength={50} autoComplete="off" />
              {errors.firstName && <small className="adm-field-error">{errors.firstName}</small>}
            </label>
            <label className="adm-field">
              <span>Last name</span>
              <input value={form.lastName} onChange={set('lastName')} maxLength={50} autoComplete="off" />
              {errors.lastName && <small className="adm-field-error">{errors.lastName}</small>}
            </label>
          </div>

          <label className="adm-field">
            <span>Phone</span>
            <input
              type="tel"
              inputMode="tel"
              value={form.phone}
              onChange={(e) => setForm((f) => ({ ...f, phone: formatPhone(e.target.value) }))}
              placeholder="(909) 555-0123"
              autoComplete="off"
            />
            {errors.phone && <small className="adm-field-error">{errors.phone}</small>}
          </label>

          <label className="adm-field">
            <span>Treatment</span>
            <select value={form.serviceId} onChange={set('serviceId')}>
              <option value="">Choose a treatment…</option>
              {catalog.treatments.map((t) => (
                <option key={t.id} value={t.id}>
                  {t.name} · {formatDuration(t.minutes)} · {t.price}
                </option>
              ))}
            </select>
            {errors.serviceId && <small className="adm-field-error">{errors.serviceId}</small>}
          </label>

          <fieldset className="adm-field adm-addons">
            <legend>Add-ons</legend>
            {catalog.addOns.map((a) => (
              <label key={a.id} className="adm-check">
                <input type="checkbox" checked={form.addOnIds.includes(a.id)} onChange={() => toggleAddOn(a.id)} />
                <span>{a.name}</span>
                <span className="adm-muted">+{formatDuration(a.minutes)}</span>
              </label>
            ))}
          </fieldset>

          <div className="adm-row">
            <label className="adm-field">
              <span>Date</span>
              <input type="date" value={form.date} onChange={set('date')} />
              {errors.date && <small className="adm-field-error">{errors.date}</small>}
            </label>
            <label className="adm-field">
              <span>Start time</span>
              <select value={form.time} onChange={set('time')}>
                <option value="">Choose…</option>
                {timeOptions.map((m) => (
                  <option key={m} value={minutesToTime(m)}>
                    {formatClock(m)}
                  </option>
                ))}
              </select>
              {errors.time && <small className="adm-field-error">{errors.time}</small>}
            </label>
          </div>

          {duration > 0 && (
            <div className="adm-summary">
              <strong>{formatDuration(duration)}</strong>
              {startMinutes != null && (
                <span>
                  {' '}
                  · {formatClock(startMinutes)} – {formatClock(startMinutes + duration)}
                </span>
              )}
            </div>
          )}

          {conflict && (
            <p className="adm-error" role="alert">
              Overlaps {conflict.firstName} {conflict.lastName} at {formatClock(conflict.startMinutes)}.
            </p>
          )}
          {!conflict && outsideHours && (
            <div className="adm-warning">
              <p>Heads up: this is outside your open hours for that day.</p>
              <label className="adm-inline-check">
                <input type="checkbox" checked={allowOutsideHours} onChange={(e) => setAllowOutsideHours(e.target.checked)} />
                <span>Book it anyway</span>
              </label>
            </div>
          )}

          <label className="adm-field">
            <span>Notes (optional)</span>
            <textarea rows={2} value={form.notes} onChange={set('notes')} maxLength={500} />
            {errors.notes && <small className="adm-field-error">{errors.notes}</small>}
          </label>
          {serverError && (
            <p className="adm-error" role="alert">
              {serverError}
            </p>
          )}
        </div>

        <footer className="adm-modal-foot">
          {isEdit &&
            (confirmDelete ? (
              <div className="adm-confirm">
                <span>Delete this appointment?</span>
                <button type="button" className="adm-btn adm-btn-danger" onClick={handleDelete} disabled={saving}>
                  {saving ? 'Deleting…' : 'Yes, delete'}
                </button>
                <button type="button" className="adm-btn adm-btn-ghost" onClick={() => setConfirmDelete(false)}>
                  Keep
                </button>
              </div>
            ) : (
              <button type="button" className="adm-btn adm-btn-danger-outline" onClick={() => setConfirmDelete(true)}>
                Delete
              </button>
            ))}
          {!confirmDelete && (
            <div className="adm-modal-foot-right">
              <button type="button" className="adm-btn adm-btn-ghost" onClick={onClose}>
                Cancel
              </button>
              <button type="submit" className="adm-btn adm-btn-primary" disabled={saving}>
                {saving ? 'Saving…' : isEdit ? 'Save changes' : 'Add appointment'}
              </button>
            </div>
          )}
        </footer>
      </form>
    </div>
  )
}
