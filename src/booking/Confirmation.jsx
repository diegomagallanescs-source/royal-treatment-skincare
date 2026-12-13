import { useState } from 'react'
import { calendarFileUrl } from '../api/booking'
import { STUDIO_NAME, STUDIO_PHONE, STUDIO_PHONE_TEL } from '../config'
import { clock, googleCalendarUrl, longDate } from './format'

/** "You're booked" — designed to be screenshot-friendly, with calendar + manage links. */
export default function Confirmation({ booking, onBookAnother }) {
  const [copied, setCopied] = useState(false)
  const manageUrl = `${window.location.origin}/#/booking/${booking.manageToken}`

  const copy = async () => {
    try {
      await navigator.clipboard.writeText(manageUrl)
      setCopied(true)
      setTimeout(() => setCopied(false), 2500)
    } catch {
      /* clipboard blocked: the link is visible to copy by hand */
    }
  }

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

        <div className="bk-manage-box">
          <p>
            <strong>Need to cancel?</strong> Save this private link. {booking.cancelPolicy}
          </p>
          <div className="bk-manage-link">
            <code>{manageUrl}</code>
            <button type="button" className="bk-btn bk-btn-ghost bk-btn-sm" onClick={copy}>
              {copied ? 'Copied ✓' : 'Copy link'}
            </button>
          </div>
        </div>

        <p className="bk-muted bk-confirm-foot">
          Questions? Call <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a>.
        </p>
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
