import { calendarFileUrl } from '../api/booking'
import {
  BOOKINGS_EMAIL,
  BOOKINGS_SMS,
  BOOKINGS_TEXT,
  STUDIO_NAME,
  STUDIO_OWNER,
  STUDIO_PHONE,
  STUDIO_PHONE_SMS,
} from '../config'
import { clock, googleCalendarUrl, longDate, shortDate } from './format'

/** "You're booked" — designed to be screenshot-friendly, with calendar links and how to cancel. */
export default function Confirmation({ booking, onBookAnother }) {
  // Pre-filled cancellation message so the customer just hits send
  const message = `Hi, I need to cancel my Royal Treatment appointment ${booking.confirmationCode} on ${shortDate(booking.date)} at ${clock(booking.startTime)}. Name: ${booking.firstName} ${booking.lastName}.`
  // "?&body=" works on both iPhone and Android messaging apps
  const textLink = (sms) => `${sms}?&body=${encodeURIComponent(message)}`
  const emailLink = `mailto:${BOOKINGS_EMAIL}?subject=${encodeURIComponent(`Cancel appointment ${booking.confirmationCode}`)}&body=${encodeURIComponent(message)}`

  return (
    <section className="bk-confirm" aria-labelledby="confirm-title">
      <div className="bk-confirm-card">
        <div className="bk-confirm-check" aria-hidden="true">✓</div>
        <p className="bk-eyebrow">Appointment confirmed</p>
        <h1 id="confirm-title" className="bk-confirm-title">You’re booked, {booking.firstName}!</h1>
        <p className="bk-confirm-code">
          Confirmation <strong>{booking.confirmationCode}</strong>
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
              <strong>{booking.totalPriceLabel}</strong> <span className="bk-muted">· paid at the studio</span>
            </dd>
          </div>
        </dl>

        <p className="bk-confirm-tip">📸 Take a screenshot or add it to your calendar so you have it handy.</p>

        <div className="bk-confirm-actions">
          <a className="bk-btn bk-btn-primary" href={calendarFileUrl(booking.manageToken)} download>
            Add to Apple / Outlook Calendar
          </a>
          <a className="bk-btn bk-btn-ghost" href={googleCalendarUrl(booking, STUDIO_NAME, STUDIO_PHONE)} target="_blank" rel="noopener noreferrer">
            Add to Google Calendar
          </a>
        </div>

        <div className="bk-cancel-box">
          <p>
            <strong>Need to cancel?</strong> Email or text us with your name and confirmation code:
          </p>
          <ul className="bk-cancel-contacts">
            <li>
              <span className="bk-cancel-label">Email</span>
              <a href={emailLink}>{BOOKINGS_EMAIL}</a>
            </li>
            <li>
              <span className="bk-cancel-label">Text</span>
              <a href={textLink(BOOKINGS_SMS)}>{BOOKINGS_TEXT}</a>
            </li>
            <li>
              <span className="bk-cancel-label">Text {STUDIO_OWNER}</span>
              <a href={textLink(STUDIO_PHONE_SMS)}>{STUDIO_PHONE}</a>
            </li>
          </ul>
        </div>
      </div>

      <div className="bk-confirm-more">
        <a href="#/" className="bk-btn bk-btn-ghost">Back to home</a>
        <button type="button" className="bk-link" onClick={onBookAnother}>
          Book another appointment
        </button>
      </div>
    </section>
  )
}
