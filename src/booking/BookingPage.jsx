import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import { flushSync } from 'react-dom'
import './booking.css'
import useCatalog from '../hooks/useCatalog'
import { createBooking } from '../api/booking'
import { BOOKINGS_EMAIL, BOOKINGS_SMS, BOOKINGS_TEXT, serviceHref } from '../config'
import AddOnSheet from './AddOnSheet'
import DateTimePicker from './DateTimePicker'
import Confirmation from './Confirmation'
import CallUsPanel from './CallUsPanel'
import { blurb, clock, longDate, newRequestKey, selectionTotals, shortDate } from './format'

// The free consultation has no add-ons, so that step is skipped for it
const allowsAddOns = (service) => service?.category !== 'Consultations'

// Errors that mean "that time no longer works": send them back to pick another
const TIME_PROBLEMS = new Set(['SLOT_UNAVAILABLE', 'OUTSIDE_HOURS', 'TOO_SOON', 'TOO_FAR_AHEAD', 'IN_THE_PAST'])

function readServiceFromUrl() {
  const query = window.location.hash.split('?')[1] ?? ''
  const id = Number(new URLSearchParams(query).get('service'))
  return Number.isInteger(id) && id > 0 ? id : null
}

function formatPhone(raw) {
  const d = raw.replace(/\D/g, '').replace(/^1(?=\d{10})/, '').slice(0, 10)
  if (d.length < 4) return d
  if (d.length < 7) return `(${d.slice(0, 3)}) ${d.slice(3)}`
  return `(${d.slice(0, 3)}) ${d.slice(3, 6)}-${d.slice(6)}`
}

export default function BookingPage() {
  const { catalog, live, loading } = useCatalog()

  const [serviceId, setServiceId] = useState(readServiceFromUrl)
  const [addOnIds, setAddOnIds] = useState([])
  const [step, setStep] = useState(() => (readServiceFromUrl() ? 'addons' : 'treatment'))
  const [date, setDate] = useState(null)
  const [time, setTime] = useState(null)
  const [details, setDetails] = useState({ firstName: '', lastName: '', phone: '', website: '' })
  // Text-message opt-in. Front end only for now: not sent to the API yet.
  const [smsOptIn, setSmsOptIn] = useState(false)
  const [fieldErrors, setFieldErrors] = useState({})
  const [submitting, setSubmitting] = useState(false)
  const [submitError, setSubmitError] = useState(null) // ApiError for unexpected failures
  const [timeNotice, setTimeNotice] = useState('')
  const [refreshKey, setRefreshKey] = useState(0)
  const [booking, setBooking] = useState(null)
  const requestKey = useRef(newRequestKey())
  const topRef = useRef(null)

  const treatments = useMemo(() => catalog.services.filter((s) => !s.isAddOn), [catalog])
  const service = catalog.services.find((s) => s.id === serviceId && !s.isAddOn) ?? null
  const totals = service ? selectionTotals(catalog, service.id, addOnIds) : null
  const withAddOns = !service || allowsAddOns(service)
  const steps = ['treatment', ...(withAddOns ? ['addons'] : []), 'datetime', 'details']
  const stepLabels = { treatment: 'Treatment', addons: 'Add-ons', datetime: 'Date & time', details: 'Your details' }

  // Arriving on the add-ons step with a service that has none: go straight to the calendar
  useEffect(() => {
    if (step === 'addons' && service && !allowsAddOns(service)) setStep('datetime')
  }, [step, service])

  // A different choice is a different booking attempt: new idempotency key
  useEffect(() => {
    requestKey.current = newRequestKey()
  }, [serviceId, addOnIds, date, time])

  // Unknown ?service= id once the live catalog is in: fall back to picking one
  useEffect(() => {
    if (!loading && serviceId && !service) {
      setServiceId(null)
      setStep('treatment')
    }
  }, [loading, serviceId, service])

  // Keep the URL in sync (without a page reload) so refresh keeps the treatment
  useEffect(() => {
    const hash = service ? `#/book?service=${service.id}` : '#/book'
    if (window.location.hash !== hash) window.history.replaceState(null, '', hash)
  }, [service])

  useEffect(() => {
    document.title = 'Book an Appointment · Royal Treatment Skincare'
  }, [])

  const scrollTop = () => topRef.current?.scrollIntoView({ behavior: 'smooth', block: 'start' })

  const chooseTreatment = (id) => {
    setServiceId(id)
    setAddOnIds([])
    setDate(null)
    setTime(null)
    const chosen = catalog.services.find((s) => s.id === id)
    setStep(allowsAddOns(chosen) && catalog.services.some((s) => s.isAddOn) ? 'addons' : 'datetime')
  }

  const toggleAddOn = (id) =>
    setAddOnIds((ids) => (ids.includes(id) ? ids.filter((x) => x !== id) : [...ids, id]))

  const confirmAddOns = useCallback(() => {
    setTime(null)
    setStep('datetime')
    setTimeout(scrollTop, 50)
  }, [])

  const closeAddOns = useCallback(() => setStep(service ? 'datetime' : 'treatment'), [service])

  const pickTime = (d, t) => {
    setDate(d)
    setTime(t)
    setTimeNotice('')
    setSubmitError(null)
    setStep('details')
    setTimeout(scrollTop, 50)
  }

  const setField = (field) => (e) => {
    const value = field === 'phone' ? formatPhone(e.target.value) : e.target.value
    setDetails((d) => ({ ...d, [field]: value }))
    setFieldErrors((f) => ({ ...f, [field]: undefined }))
  }

  const validate = () => {
    const e = {}
    if (!details.firstName.trim()) e.firstName = 'Enter your first name.'
    if (!details.lastName.trim()) e.lastName = 'Enter your last name.'
    if (details.phone.replace(/\D/g, '').length !== 10) e.phone = 'Enter a 10-digit phone number.'
    return e
  }

  const submit = async (ev) => {
    ev.preventDefault()
    if (submitting) return
    const errors = validate()
    setFieldErrors(errors)
    if (Object.keys(errors).length) return

    setSubmitting(true)
    setSubmitError(null)
    try {
      const result = await createBooking(
        {
          serviceId: service.id,
          addOnIds,
          date,
          startTime: time,
          firstName: details.firstName.trim(),
          lastName: details.lastName.trim(),
          phone: details.phone,
          website: details.website,
        },
        requestKey.current,
      )
      setBooking(result)
      setStep('done')
      window.scrollTo({ top: 0, behavior: 'smooth' })
    } catch (err) {
      if (TIME_PROBLEMS.has(err.code)) {
        // Someone else took it, or it's no longer bookable: pick again with fresh times
        setTimeNotice(err.message)
        setTime(null)
        setRefreshKey((k) => k + 1)
        setStep('datetime')
        setTimeout(scrollTop, 50)
      } else if (err.code === 'VALIDATION_FAILED' && err.fields) {
        const { date: d, startTime, serviceId: s, addOnIds: a, ...rest } = err.fields
        if (d || startTime) {
          setTimeNotice(d || startTime)
          setRefreshKey((k) => k + 1)
          setStep('datetime')
        } else if (s || a) {
          setStep('treatment')
        }
        setFieldErrors(rest)
      } else if (err.code === 'SERVICE_UNAVAILABLE') {
        setSubmitError({ title: 'That treatment can’t be booked online right now', message: err.message })
      } else if (err.code === 'RATE_LIMITED') {
        setSubmitError({ title: 'Too many attempts', message: err.message })
      } else {
        // Server down, no connection, anything unexpected
        setSubmitError({
          title: 'Your appointment was not booked',
          message: 'Something went wrong on our end and we couldn’t confirm your appointment.',
        })
      }
    } finally {
      setSubmitting(false)
    }
  }

  const startOver = () => {
    setBooking(null)
    setServiceId(null)
    setAddOnIds([])
    setDate(null)
    setTime(null)
    setStep('treatment')
    window.scrollTo({ top: 0 })
  }

  if (step === 'done' && booking) {
    return (
      <main className="bk-page">
        <div className="bk-container">
          <Confirmation booking={booking} onBookAnother={startOver} />
        </div>
      </main>
    )
  }

  const stepIndex = Math.max(0, steps.indexOf(step))

  return (
    <main className="bk-page" ref={topRef}>
      <div className="bk-container">
        <header className="bk-header">
          <p className="bk-eyebrow">Royal Treatment Skincare</p>
          <h1 className="bk-title">Book an appointment</h1>
          <ol className="bk-steps" aria-label="Booking progress">
            {steps.map((key, i) => (
              <li key={key} className={i < stepIndex ? 'done' : i === stepIndex ? 'current' : ''} aria-current={i === stepIndex ? 'step' : undefined}>
                <span className="bk-step-num">{i < stepIndex ? '✓' : i + 1}</span>
                <span className="bk-step-label">{stepLabels[key]}</span>
              </li>
            ))}
          </ol>
        </header>

        {!loading && !live && (
          <CallUsPanel
            title="Online booking is unavailable right now"
            message="We can’t reach our booking calendar at the moment."
            onRetry={() => window.location.reload()}
          />
        )}

        <div className="bk-layout">
          <div className="bk-main">
            {/* ── Step 1: treatment ── */}
            {(step === 'treatment' || !service) && (
              <TreatmentPicker catalog={catalog} treatments={treatments} selectedId={serviceId} onChoose={chooseTreatment} />
            )}

            {/* ── Step 3: date & time ── */}
            {service && step === 'datetime' && live && (
              <DateTimePicker
                serviceId={service.id}
                addOnIds={addOnIds}
                selectedDate={date}
                selectedTime={time}
                onSelect={pickTime}
                notice={timeNotice}
                refreshKey={refreshKey}
                stepNumber={steps.indexOf('datetime') + 1}
              />
            )}

            {/* ── Step 4: details ── */}
            {service && step === 'details' && (
              <form className="bk-card bk-details" onSubmit={submit} noValidate aria-labelledby="details-title">
                <p className="bk-eyebrow">Step {steps.indexOf('details') + 1} · Your details</p>
                <h2 id="details-title" className="bk-h2">Who’s coming in?</h2>
                <p className="bk-when">
                  {longDate(date)} at {clock(time)}{' '}
                  <button type="button" className="bk-link" onClick={() => setStep('datetime')}>
                    Change
                  </button>
                </p>

                <div className="bk-row">
                  <Field label="First name" error={fieldErrors.firstName}>
                    <input value={details.firstName} onChange={setField('firstName')} autoComplete="given-name" maxLength={50} required />
                  </Field>
                  <Field label="Last name" error={fieldErrors.lastName}>
                    <input value={details.lastName} onChange={setField('lastName')} autoComplete="family-name" maxLength={50} required />
                  </Field>
                </div>
                <Field label="Phone number" error={fieldErrors.phone} hint="We’ll only use this about your appointment.">
                  <input
                    type="tel"
                    inputMode="tel"
                    value={details.phone}
                    onChange={setField('phone')}
                    autoComplete="tel-national"
                    placeholder="(909) 555-0123"
                    required
                  />
                </Field>

                {/* Opt-in only: unchecked by default, never required to book */}
                <label className="bk-consent">
                  <input type="checkbox" checked={smsOptIn} onChange={(e) => setSmsOptIn(e.target.checked)} />
                  <span>
                    I agree to receive appointment text messages from Royal Treatment Skincare, such as booking
                    confirmations and reminders, at the phone number above.
                    <small className="bk-muted">
                      {' '}
                      Message frequency varies. Message and data rates may apply. Reply STOP to opt out or HELP for
                      help. Consent is not a condition of booking. See our{' '}
                      <a href="/privacy-policy" target="_blank" rel="noopener noreferrer">
                        Privacy Policy
                      </a>{' '}
                      and{' '}
                      <a href="/terms" target="_blank" rel="noopener noreferrer">
                        Terms &amp; Conditions
                      </a>
                      .
                    </small>
                  </span>
                </label>

                {/* Honeypot: invisible to people, irresistible to bots */}
                <div className="bk-hp" aria-hidden="true">
                  <label>
                    Website
                    <input tabIndex={-1} autoComplete="off" value={details.website} onChange={setField('website')} />
                  </label>
                </div>

                {fieldErrors.form && <p className="bk-notice">{fieldErrors.form}</p>}
                {submitError && <CallUsPanel compact title={submitError.title} message={submitError.message} onRetry={() => submit(new Event('submit'))} />}

                <button type="submit" className="bk-btn bk-btn-primary bk-btn-lg bk-btn-block" disabled={submitting}>
                  {submitting ? 'Booking…' : 'Confirm booking'}
                </button>
                <p className="bk-fineprint">
                  Payment is made at the studio. Need to cancel later? Email{' '}
                  <a href={`mailto:${BOOKINGS_EMAIL}`}>{BOOKINGS_EMAIL}</a> or text{' '}
                  <a href={BOOKINGS_SMS}>{BOOKINGS_TEXT}</a>.
                </p>
              </form>
            )}
          </div>

          {/* ── Summary ── */}
          {service && (
            <aside className="bk-summary" aria-label="Your appointment">
              <h2 className="bk-summary-title">Your appointment</h2>
              <ul className="bk-summary-items">
                {totals.items.map((s, i) => (
                  <li key={s.id}>
                    <span>
                      {i > 0 && <span className="bk-plus">+ </span>}
                      {s.name}
                    </span>
                    <span className="bk-muted">{s.durationLabel}</span>
                  </li>
                ))}
              </ul>
              <div className="bk-summary-actions">
                <button type="button" className="bk-link" onClick={() => setStep('treatment')}>
                  Change treatment
                </button>
                {withAddOns && (
                  <button type="button" className="bk-link" onClick={() => setStep('addons')}>
                    {addOnIds.length ? 'Edit add-ons' : 'Add extras'}
                  </button>
                )}
              </div>
              {date && time && (
                <p className="bk-summary-when">
                  {shortDate(date)} · {clock(time)}
                </p>
              )}
              <div className="bk-summary-total">
                <span>Total</span>
                <strong>
                  {totals.durationLabel} · {totals.priceLabel}
                </strong>
              </div>
            </aside>
          )}
        </div>
      </div>

      {/* ── Step 2: add-ons (sheet over the page) ── */}
      {service && step === 'addons' && withAddOns && live && (
        <AddOnSheet
          catalog={catalog}
          service={service}
          addOnIds={addOnIds}
          onToggle={toggleAddOn}
          onContinue={confirmAddOns}
          onBack={closeAddOns}
        />
      )}
    </main>
  )
}

function Field({ label, error, hint, children }) {
  return (
    <label className={`bk-field${error ? ' has-error' : ''}`}>
      <span className="bk-field-label">{label}</span>
      {children}
      {error ? <small className="bk-field-error">{error}</small> : hint ? <small className="bk-muted">{hint}</small> : null}
    </label>
  )
}

function TreatmentPicker({ catalog, treatments, selectedId, onChoose }) {
  const categories = catalog.categories.filter((c) => treatments.some((t) => t.category === c))
  const [open, setOpen] = useState(() => categories[0] ?? null)
  const featured = treatments.find((t) => t.isFeatured)

  // Opening one category closes another. If the closed one was above, the page
  // gets shorter and the tapped bar would jump off screen, so hold it in place.
  const toggle = (e, cat) => {
    const head = e.currentTarget
    const before = head.getBoundingClientRect().top
    flushSync(() => setOpen((current) => (current === cat ? null : cat)))
    const moved = head.getBoundingClientRect().top - before
    if (moved) window.scrollBy({ top: moved, behavior: 'instant' })
  }

  return (
    <section className="bk-card" aria-labelledby="treat-title">
      <p className="bk-eyebrow">Step 1 · Treatment</p>
      <h2 id="treat-title" className="bk-h2">What would you like to book?</h2>

      {featured && (
        <div className="bk-featured">
          <button type="button" className="bk-featured-main" onClick={() => onChoose(featured.id)}>
            <span className="bk-featured-badge">✦ Facial of the Month</span>
            <span className="bk-treat-name">{featured.name}</span>
            {blurb(featured.description) && <span className="bk-treat-sub">{blurb(featured.description)}</span>}
            <span className="bk-muted">
              {featured.durationLabel} · {featured.priceLabel}
            </span>
          </button>
          <a href={serviceHref(featured.id)} className="bk-readmore" aria-label={`Read more about ${featured.name}`}>
            Read more
          </a>
        </div>
      )}

      <div className="bk-cats">
        {categories.map((cat) => {
          // The Facial of the Month has its own card above, so it isn't repeated here
          const items = treatments.filter((t) => t.category === cat && !t.isFeatured)
          if (!items.length) return null
          const isOpen = open === cat
          return (
            <div key={cat} className={`bk-cat${isOpen ? ' open' : ''}`}>
              <button type="button" className="bk-cat-head" onClick={(e) => toggle(e, cat)} aria-expanded={isOpen}>
                <span>{cat}</span>
                <svg className="bk-chevron" viewBox="0 0 20 20" width="20" height="20" aria-hidden="true" focusable="false">
                  <path d="M5 7.5l5 5 5-5" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round" />
                </svg>
              </button>
              {isOpen && (
                <ul className="bk-treat-list">
                  {items.map((t) => {
                    const sub = blurb(t.description)
                    return (
                      <li key={t.id} className={`bk-treat-card${selectedId === t.id ? ' selected' : ''}`}>
                        <button type="button" className="bk-treat" onClick={() => onChoose(t.id)}>
                          <span className="bk-treat-text">
                            <span className="bk-treat-name">{t.name}</span>
                            {sub && <span className="bk-treat-sub">{sub}</span>}
                          </span>
                          <span className="bk-treat-meta">
                            <span className="bk-treat-price">{t.priceLabel}</span>
                            <span>{t.durationLabel}</span>
                          </span>
                        </button>
                        <a href={serviceHref(t.id)} className="bk-readmore" aria-label={`Read more about ${t.name}`}>
                          Read more
                        </a>
                      </li>
                    )
                  })}
                </ul>
              )}
            </div>
          )
        })}
      </div>
    </section>
  )
}
