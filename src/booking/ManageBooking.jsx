import { useEffect, useState } from 'react'
import './booking.css'
import { cancelBooking, calendarFileUrl, getBooking } from '../api/booking'
import { STUDIO_NAME, STUDIO_PHONE, STUDIO_PHONE_TEL } from '../config'
import { bookingHref } from '../config'
import CallUsPanel from './CallUsPanel'
import { clock, googleCalendarUrl, longDate } from './format'

function tokenFromUrl() {
  const match = window.location.hash.match(/^#\/booking\/([A-Za-z0-9_-]+)/)
  return match ? match[1] : ''
}

/** The customer's private page for one booking: details, add to calendar, cancel. */
export default function ManageBooking() {
  const [token] = useState(tokenFromUrl)
  const [booking, setBooking] = useState(null)
  const [status, setStatus] = useState('loading') // loading | ready | notfound | error
  const [confirming, setConfirming] = useState(false)
  const [cancelling, setCancelling] = useState(false)
  const [cancelError, setCancelError] = useState(null)

  const load = () => {
    setStatus('loading')
    getBooking(token)
      .then((b) => {
        setBooking(b)
        setStatus('ready')
      })
      .catch((err) => setStatus(err.code === 'NOT_FOUND' ? 'notfound' : 'error'))
  }

  useEffect(() => {
    document.title = 'Your Appointment · Royal Treatment Skincare'
    if (token) load()
    else setStatus('notfound')
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [token])

  const cancel = async () => {
    setCancelling(true)
    setCancelError(null)
    try {
      setBooking(await cancelBooking(token))
      setConfirming(false)
    } catch (err) {
      setCancelError(err)
    } finally {
      setCancelling(false)
    }
  }

  return (
    <main className="bk-page">
      <div className="bk-container bk-narrow">
        <header className="bk-header">
          <p className="bk-eyebrow">Royal Treatment Skincare</p>
          <h1 className="bk-title">Your appointment</h1>
        </header>

        {status === 'loading' && <div className="bk-card bk-skeleton" aria-busy="true">Loading your appointment…</div>}

        {status === 'notfound' && (
          <div className="bk-card">
            <h2 className="bk-h2">We couldn’t find that booking</h2>
            <p className="bk-muted">
              Please check that you opened the full link from your confirmation. You can also call{' '}
              <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a> and we’ll look it up.
            </p>
          </div>
        )}

        {status === 'error' && (
          <CallUsPanel title="We couldn’t load your appointment" message="Our booking system isn’t responding right now." onRetry={load} />
        )}

        {status === 'ready' && booking && (
          <div className="bk-confirm-card bk-manage">
            {booking.status === 'Cancelled' ? (
              <div className="bk-status bk-status-cancelled">This appointment was cancelled</div>
            ) : (
              <div className="bk-status bk-status-booked">Confirmed</div>
            )}

            <p className="bk-confirm-code">
              Confirmation <strong>{booking.confirmationCode}</strong> · {booking.firstName} {booking.lastName}
            </p>

            <dl className="bk-confirm-details">
              <div>
                <dt>Date</dt>
                <dd>{longDate(booking.date)}</dd>
              </div>
              <div>
                <dt>Time</dt>
                <dd>
                  {clock(booking.startTime)} – {clock(booking.endTime)} <span className="bk-muted">({booking.durationLabel})</span>
                </dd>
              </div>
              <div>
                <dt>Treatment</dt>
                <dd>
                  <ul className="bk-confirm-items">
                    {booking.items.map((i) => (
                      <li key={i.serviceId}>
                        <span>
                          {i.isAddOn && <span className="bk-plus">+ </span>}
                          {i.name}
                        </span>
                        <span className="bk-muted">{i.priceLabel}</span>
                      </li>
                    ))}
                  </ul>
                </dd>
              </div>
              <div>
                <dt>Total</dt>
                <dd>
                  <strong>{booking.totalPriceLabel}</strong>
                </dd>
              </div>
            </dl>

            {booking.status === 'Booked' && (
              <>
                <div className="bk-confirm-actions">
                  <a className="bk-btn bk-btn-ghost" href={calendarFileUrl(token)} download>
                    Add to Apple / Outlook Calendar
                  </a>
                  <a className="bk-btn bk-btn-ghost" href={googleCalendarUrl(booking, STUDIO_NAME, STUDIO_PHONE)} target="_blank" rel="noopener noreferrer">
                    Add to Google Calendar
                  </a>
                </div>

                <div className="bk-manage-box">
                  {booking.canCancel ? (
                    confirming ? (
                      <div className="bk-cancel-confirm">
                        <p>
                          <strong>Cancel this appointment?</strong> Your time will be released to other clients.
                        </p>
                        <div className="bk-confirm-actions">
                          <button type="button" className="bk-btn bk-btn-danger" onClick={cancel} disabled={cancelling}>
                            {cancelling ? 'Cancelling…' : 'Yes, cancel it'}
                          </button>
                          <button type="button" className="bk-btn bk-btn-ghost" onClick={() => setConfirming(false)} disabled={cancelling}>
                            Keep my appointment
                          </button>
                        </div>
                      </div>
                    ) : (
                      <>
                        <p className="bk-muted">{booking.cancelPolicy}</p>
                        <button type="button" className="bk-btn bk-btn-danger-outline" onClick={() => setConfirming(true)}>
                          Cancel appointment
                        </button>
                      </>
                    )
                  ) : (
                    <p>
                      Online cancellation has closed for this appointment. To make a change, please call{' '}
                      <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a>.
                    </p>
                  )}

                  {cancelError &&
                    (cancelError.isUnexpected ? (
                      <CallUsPanel compact title="We couldn’t cancel online" message="Something went wrong on our end." onRetry={cancel} />
                    ) : (
                      <p className="bk-notice" role="alert">
                        {cancelError.message}
                      </p>
                    ))}
                </div>
              </>
            )}

            {booking.status === 'Cancelled' && (
              <div className="bk-confirm-actions">
                <a className="bk-btn bk-btn-primary" href={bookingHref()}>
                  Book a new appointment
                </a>
              </div>
            )}
          </div>
        )}
      </div>
    </main>
  )
}
