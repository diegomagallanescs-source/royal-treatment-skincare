import { useEffect } from 'react'
import { BOOKINGS_EMAIL, BOOKINGS_SMS, BOOKINGS_TEXT, STUDIO_NAME, STUDIO_PHONE, STUDIO_PHONE_TEL } from '../../config'
import { LEGAL_EFFECTIVE_DATE, SMS_PROGRAM_NAME } from './legalInfo'

export default function TermsPage() {
  useEffect(() => {
    document.title = `Terms & Conditions · ${STUDIO_NAME}`
  }, [])

  return (
    <main className="legal-page">
      <div className="container legal-container">
        <p className="section-label">Legal</p>
        <h1 className="legal-title">Terms &amp; Conditions</h1>
        <p className="legal-updated">Effective date: {LEGAL_EFFECTIVE_DATE}</p>

        <p>
          These Terms &amp; Conditions apply to your use of the <strong>{STUDIO_NAME}</strong> website, our online booking,
          and our text messaging program. By using our website or booking an appointment, you agree to these terms.
        </p>

        <nav className="legal-toc" aria-label="On this page">
          <a href="#sms-terms" onClick={(e) => jump(e, 'sms-terms')}>
            SMS Terms
          </a>
          <a href="#appointments" onClick={(e) => jump(e, 'appointments')}>
            Appointments &amp; cancellations
          </a>
          <a href="#payment" onClick={(e) => jump(e, 'payment')}>
            Prices &amp; payment
          </a>
        </nav>

        {/* ── SMS Terms ── */}
        <section id="sms-terms" className="legal-section-highlight">
          <h2>SMS Terms</h2>
          <ol className="legal-sms">
            <li>
              <strong>Program:</strong> {SMS_PROGRAM_NAME}. {STUDIO_NAME} sends text messages about your appointments,
              such as booking confirmations, reminders, and changes to or cancellations of your appointment.
            </li>
            <li>
              <strong>How you opt in:</strong> by checking the text message consent box when you book an appointment on our
              website and providing your mobile number. Consent is optional and is not a condition of booking or purchasing
              any service.
            </li>
            <li>
              <strong>Message frequency:</strong> message frequency varies, typically a few messages per appointment.
            </li>
            <li>
              <strong>Message and data rates may apply.</strong> Check your mobile plan for details.
            </li>
            <li>
              <strong>Opt out:</strong> you can cancel at any time. Reply <strong>STOP</strong> to any message. You will
              receive one final message confirming you have been unsubscribed, and no further messages will be sent.
            </li>
            <li>
              <strong>Help:</strong> reply <strong>HELP</strong> to any message, call <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a>,
              or email <a href={`mailto:${BOOKINGS_EMAIL}`}>{BOOKINGS_EMAIL}</a>.
            </li>
            <li>
              <strong>Carriers:</strong> mobile carriers are not liable for delayed or undelivered messages.
            </li>
            <li>
              <strong>Privacy:</strong> we do not sell or share your SMS opt-in data or personal information with third
              parties for marketing purposes. See our <a href="#/privacy-policy">Privacy Policy</a>.
            </li>
          </ol>
        </section>

        {/* ── Appointments ── */}
        <h2 id="appointments">Appointments &amp; cancellations</h2>
        <ul>
          <li>
            Online bookings are confirmed on screen with a confirmation code. Please arrive on time; late arrivals may
            receive a shortened treatment so the next client isn’t delayed.
          </li>
          <li>
            To cancel or change an appointment, email <a href={`mailto:${BOOKINGS_EMAIL}`}>{BOOKINGS_EMAIL}</a> or text{' '}
            <a href={BOOKINGS_SMS}>{BOOKINGS_TEXT}</a> with your name and confirmation code. Please give at least 24 hours’
            notice.
          </li>
          <li>
            We may need to reschedule or cancel an appointment because of illness, emergencies, or other circumstances. If
            that happens, we will contact you as soon as possible to find a new time.
          </li>
          <li>
            Please tell us about any allergies, skin conditions, medications, or pregnancy before your treatment. Your
            esthetician may decline or adjust a treatment if it isn’t safe or suitable for your skin.
          </li>
        </ul>

        {/* ── Payment ── */}
        <h2 id="payment">Prices &amp; payment</h2>
        <ul>
          <li>Payment is made at the studio at the time of your appointment.</li>
          <li>
            Prices shown on our website may change. Treatments listed as “Starting at” have a final price that depends on
            the area treated, which we confirm with you before starting.
          </li>
        </ul>

        <h2>Treatment results</h2>
        <p>
          Skincare results vary from person to person. Descriptions on our website explain what each treatment is designed
          to do, but they are not a guarantee of specific results and are not medical advice.
        </p>

        <h2>Using our website</h2>
        <ul>
          <li>Please provide accurate information when booking, and book only for yourself or with permission.</li>
          <li>Do not misuse the website, attempt to disrupt the booking system, or make bookings you don’t intend to keep.</li>
          <li>Website content, photos, and text belong to {STUDIO_NAME} or are used with permission.</li>
        </ul>

        <h2>Limitation of liability</h2>
        <p>
          To the fullest extent allowed by law, {STUDIO_NAME} is not liable for indirect or consequential damages arising
          from your use of our website or text messaging program. Nothing in these terms limits any rights you have that
          cannot be limited under applicable law.
        </p>

        <h2>Changes to these terms</h2>
        <p>
          We may update these Terms &amp; Conditions from time to time. The effective date at the top of this page shows
          when they were last changed. Continuing to use our website or text messaging program after a change means you
          accept the updated terms.
        </p>

        <h2>Governing law</h2>
        <p>These terms are governed by the laws of the State of California.</p>

        <h2>Contact us</h2>
        <p>
          {STUDIO_NAME}
          <br />
          Phone: <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a>
        </p>

        <h2 id="cancellations">Cancellations</h2>
        <p>
          To cancel or change an appointment, please contact our bookings manager with your name and confirmation code:
        </p>
        <p>
          Diego Magallanes
          <br />
          Text: <a href={BOOKINGS_SMS}>{BOOKINGS_TEXT}</a>
          <br />
          Email: <a href={`mailto:${BOOKINGS_EMAIL}`}>{BOOKINGS_EMAIL}</a>
        </p>
      </div>
    </main>
  )
}

// In-page links without touching the hash router
function jump(e, id) {
  e.preventDefault()
  document.getElementById(id)?.scrollIntoView({ behavior: 'smooth', block: 'start' })
}
