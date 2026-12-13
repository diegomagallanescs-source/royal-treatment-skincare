import { useCallback, useEffect, useRef, useState } from 'react'
import {
  ApiError,
  createAppointment,
  deleteAppointment,
  getAdminCatalog,
  getAvailability,
  getSession,
  listAppointments,
  saveAvailability,
  updateAppointment,
} from './api'
import { toDateKey } from '../utils/dateUtils'
import { STUDIO_PHONE } from '../config'
import CalendarView from './CalendarView'
import AppointmentModal from './AppointmentModal'
import AvailabilityEditor from './AvailabilityEditor'

const TABS = [
  { id: 'calendar', label: 'Calendar' },
  { id: 'hours', label: 'Hours & Availability' },
]

export default function AdminDashboard({ username, onLogout, onSessionExpired }) {
  const [tab, setTab] = useState('calendar')
  const [catalog, setCatalog] = useState(null)
  const [availability, setAvailability] = useState(null)
  const [loadError, setLoadError] = useState('')
  const [range, setRange] = useState(null) // { from, to } visible on the calendar
  const [appointments, setAppointments] = useState([])
  const [apptStatus, setApptStatus] = useState('idle') // idle | loading | error
  const [modal, setModal] = useState(null) // null | appointment | { date, startMinutes }
  const [toast, setToast] = useState('')
  const latestRange = useRef(null)

  // Any 401 means the cookie expired: go back to the login screen
  const guard = useCallback(
    (err) => {
      if (err instanceof ApiError && err.status === 401) onSessionExpired()
      throw err
    },
    [onSessionExpired],
  )

  const loadBase = useCallback(() => {
    setLoadError('')
    Promise.all([getAdminCatalog(), getAvailability()])
      .then(([cat, avail]) => {
        setCatalog(cat)
        setAvailability(avail)
      })
      .catch((err) => {
        if (err instanceof ApiError && err.status === 401) return onSessionExpired()
        setLoadError(err.message)
      })
  }, [onSessionExpired])

  useEffect(loadBase, [loadBase])

  const loadAppointments = useCallback(
    async (r = latestRange.current, quiet = false) => {
      if (!r) return
      if (!quiet) setApptStatus('loading')
      try {
        const list = await listAppointments(r.from, r.to)
        // Ignore a slow response for a range the admin already navigated away from
        if (latestRange.current === r) {
          setAppointments(list)
          setApptStatus('idle')
        }
      } catch (err) {
        if (err instanceof ApiError && err.status === 401) return onSessionExpired()
        if (latestRange.current === r) setApptStatus('error')
      }
    },
    [onSessionExpired],
  )

  const handleRangeChange = useCallback(
    (from, to) => {
      const r = { from, to }
      latestRange.current = r
      setRange(r)
      loadAppointments(r)
    },
    [loadAppointments],
  )

  // Re-check the session and refresh the calendar when the tab regains focus
  useEffect(() => {
    const onFocus = () => {
      getSession()
        .then(() => loadAppointments(latestRange.current, true))
        .catch((err) => {
          if (err instanceof ApiError && err.status === 401) onSessionExpired()
        })
    }
    window.addEventListener('focus', onFocus)
    return () => window.removeEventListener('focus', onFocus)
  }, [onSessionExpired, loadAppointments])

  const closeModal = useCallback(() => setModal(null), [])

  const flash = useCallback((msg) => {
    setToast(msg)
    setTimeout(() => setToast(''), 2500)
  }, [])

  // Errors are re-thrown so the modal can show them next to the form
  const handleSave = async (data) => {
    try {
      if (modal?.id) {
        await updateAppointment(modal.id, data)
        flash('Appointment updated')
      } else {
        await createAppointment(data)
        flash('Appointment added')
      }
    } catch (err) {
      guard(err)
    }
    setModal(null)
    loadAppointments(latestRange.current, true)
  }

  const handleDelete = async (id) => {
    try {
      await deleteAppointment(id)
    } catch (err) {
      guard(err)
    }
    setAppointments((list) => list.filter((a) => a.id !== id))
    setModal(null)
    flash('Appointment deleted')
  }

  const handleSaveAvailability = async (next) => {
    try {
      const saved = await saveAvailability(next)
      setAvailability(saved)
      flash('Hours saved')
    } catch (err) {
      // The editor keeps the draft and shows the error; saving again is safe
      guard(err)
    }
  }

  return (
    <div className="adm-shell">
      <header className="adm-topbar">
        <div className="adm-topbar-inner">
          <div className="adm-brand">
            <span className="adm-brand-name">Royal Treatment</span>
            <span className="adm-brand-tag">Admin</span>
          </div>
          <nav className="adm-tabs" aria-label="Admin sections">
            {TABS.map((t) => (
              <button
                key={t.id}
                className={tab === t.id ? 'active' : ''}
                aria-current={tab === t.id ? 'page' : undefined}
                onClick={() => setTab(t.id)}
              >
                {t.label}
              </button>
            ))}
          </nav>
          <div className="adm-user">
            <span className="adm-muted adm-user-name">{username}</span>
            <button className="adm-btn adm-btn-ghost adm-btn-sm" onClick={onLogout}>
              Log out
            </button>
          </div>
        </div>
      </header>

      <main className="adm-main">
        {loadError ? (
          <div className="adm-card adm-load-error" role="alert">
            <h2>Couldn’t load the admin data</h2>
            <p className="adm-muted">{loadError} Check your connection and try again.</p>
            <button className="adm-btn adm-btn-primary" onClick={loadBase}>
              Try again
            </button>
          </div>
        ) : !availability || !catalog ? (
          <p className="adm-muted">Loading…</p>
        ) : tab === 'calendar' ? (
          <>
            {apptStatus === 'error' && (
              <div className="adm-error adm-banner" role="alert">
                Couldn’t load appointments for this range.{' '}
                <button className="adm-link" onClick={() => loadAppointments(range)}>
                  Retry
                </button>
              </div>
            )}
            <CalendarView
              appointments={appointments}
              availability={availability}
              loading={apptStatus === 'loading'}
              onRangeChange={handleRangeChange}
              onNew={() => setModal({ date: toDateKey(new Date()), startMinutes: null })}
              onSlotClick={(date, startMinutes) => setModal({ date, startMinutes })}
              onAppointmentClick={(appt) => setModal(appt)}
            />
          </>
        ) : (
          <AvailabilityEditor
            key={JSON.stringify(availability)}
            availability={availability}
            onSave={handleSaveAvailability}
          />
        )}
      </main>

      {modal && catalog && (
        <AppointmentModal
          initial={modal}
          catalog={catalog}
          appointments={appointments}
          availability={availability}
          supportPhone={STUDIO_PHONE}
          onSave={handleSave}
          onDelete={handleDelete}
          onClose={closeModal}
        />
      )}

      {toast && (
        <div className="adm-toast" role="status">
          {toast}
        </div>
      )}
    </div>
  )
}
