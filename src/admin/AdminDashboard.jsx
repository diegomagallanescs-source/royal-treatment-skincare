import { useCallback, useEffect, useState } from 'react'
import {
  ApiError,
  createAppointment,
  deleteAppointment,
  getAvailability,
  getSession,
  listAppointments,
  saveAvailability,
  updateAppointment,
} from './api'
import { toDateKey } from './dateUtils'
import CalendarView from './CalendarView'
import AppointmentModal from './AppointmentModal'
import AvailabilityEditor from './AvailabilityEditor'

const TABS = [
  { id: 'calendar', label: 'Calendar' },
  { id: 'hours', label: 'Hours & Availability' },
]

export default function AdminDashboard({ username, onLogout, onSessionExpired }) {
  const [tab, setTab] = useState('calendar')
  const [appointments, setAppointments] = useState([])
  const [availability, setAvailability] = useState(null)
  const [modal, setModal] = useState(null) // null | appointment | { date, startMinutes }
  const [toast, setToast] = useState('')

  useEffect(() => {
    Promise.all([listAppointments(), getAvailability()]).then(([appts, avail]) => {
      setAppointments(appts)
      setAvailability(avail)
    })
  }, [])

  // Re-check the session when the tab regains focus (cookie may have expired)
  useEffect(() => {
    const onFocus = () =>
      getSession().catch((err) => {
        if (err instanceof ApiError && err.status === 401) onSessionExpired()
      })
    window.addEventListener('focus', onFocus)
    return () => window.removeEventListener('focus', onFocus)
  }, [onSessionExpired])

  const closeModal = useCallback(() => setModal(null), [])

  const flash = useCallback((msg) => {
    setToast(msg)
    setTimeout(() => setToast(''), 2500)
  }, [])

  const handleSave = async (data) => {
    if (modal?.id) {
      const updated = await updateAppointment(modal.id, data)
      setAppointments((list) => list.map((a) => (a.id === updated.id ? updated : a)))
      flash('Appointment updated')
    } else {
      const created = await createAppointment(data)
      setAppointments((list) => [...list, created])
      flash('Appointment added')
    }
    setModal(null)
  }

  const handleDelete = async (id) => {
    await deleteAppointment(id)
    setAppointments((list) => list.filter((a) => a.id !== id))
    setModal(null)
    flash('Appointment deleted')
  }

  const handleSaveAvailability = async (next) => {
    const saved = await saveAvailability(next)
    setAvailability(saved)
    flash('Hours saved')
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

      <div className="adm-preview-note">
        Preview mode: appointments and hours aren’t saved to the server yet, so they reset when you refresh.
      </div>

      <main className="adm-main">
        {!availability ? (
          <p className="adm-muted">Loading…</p>
        ) : tab === 'calendar' ? (
          <CalendarView
            appointments={appointments}
            availability={availability}
            onNew={() => setModal({ date: toDateKey(new Date()), startMinutes: null })}
            onSlotClick={(date, startMinutes) => setModal({ date, startMinutes })}
            onAppointmentClick={(appt) => setModal(appt)}
          />
        ) : (
          <AvailabilityEditor
            key={JSON.stringify(availability)}
            availability={availability}
            onSave={handleSaveAvailability}
          />
        )}
      </main>

      {modal && (
        <AppointmentModal
          initial={modal}
          appointments={appointments}
          availability={availability}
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
