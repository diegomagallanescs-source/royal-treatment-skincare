import { useEffect } from 'react'
import { BOOKINGS_EMAIL, STUDIO_NAME, STUDIO_PHONE, STUDIO_PHONE_TEL } from '../../config'
import { LEGAL_EFFECTIVE_DATE, SMS_PROGRAM_NAME } from './legalInfo'

export default function PrivacyPolicy() {
  useEffect(() => {
    document.title = `Privacy Policy · ${STUDIO_NAME}`
  }, [])

  return (
    <main className="legal-page">
      <div className="container legal-container">
        <p className="section-label">Legal</p>
        <h1 className="legal-title">Privacy Policy</h1>
        <p className="legal-updated">Effective date: {LEGAL_EFFECTIVE_DATE}</p>

        <p>
          This Privacy Policy explains how <strong>{STUDIO_NAME}</strong> (“{STUDIO_NAME},” “we,” “us,” or “our”)
          collects, uses, and protects your information when you visit our website, book an appointment, or sign up to
          receive text messages from us.
        </p>

        <h2>Information we collect</h2>
        <p>We only collect the information we need to schedule and provide your services:</p>
        <ul>
          <li>
            <strong>Contact details:</strong> your first name, last name, and mobile phone number, which you enter when you
            book an appointment or contact us.
          </li>
          <li>
            <strong>Appointment details:</strong> the treatments and add-ons you choose, and the date and time of your
            appointment.
          </li>
          <li>
            <strong>Text message consent:</strong> whether you agreed to receive text messages from us, and when.
          </li>
          <li>
            <strong>Messages you send us:</strong> for example, an email or text asking to cancel or change an appointment.
          </li>
          <li>
            <strong>Basic technical data:</strong> your IP address and browser information, used only to keep our booking
            system secure and prevent abuse. We do not use advertising or tracking cookies.
          </li>
        </ul>

        <h2>How we use your information</h2>
        <ul>
          <li>To schedule, confirm, change, and cancel your appointments.</li>
          <li>To contact you about your appointment by phone, email, or text message.</li>
          <li>
            To send appointment text messages (such as booking confirmations and reminders) <strong>only if you opted in</strong>.
          </li>
          <li>To answer your questions and provide customer service.</li>
          <li>To keep our website and booking system secure and working properly.</li>
        </ul>
        <p>We do not use your information for any purpose that isn’t related to providing our services to you.</p>

        <h2>Text messaging (SMS)</h2>
        <p>
          If you check the text message consent box when booking, {STUDIO_NAME} will send text messages about your
          appointments to the phone number you provided, through the {SMS_PROGRAM_NAME} program. Consent is optional and
          is not a condition of booking or purchasing any service. You can opt out at any time by replying <strong>STOP</strong>.
          Reply <strong>HELP</strong> for help. See our{' '}
          <a href="#/terms">Terms &amp; Conditions</a> for full SMS terms.
        </p>
        <p className="legal-callout">
          <strong>
            We do not sell or share your SMS opt-in data or personal information with third parties for marketing
            purposes.
          </strong>{' '}
          Text messaging originator opt-in data and consent will not be shared with any third parties, except with the
          service providers that deliver our messages on our behalf.
        </p>

        <h2>How we share information</h2>
        <p>
          We do not sell, rent, or trade your personal information. We share it only with service providers that help us
          run our business and only as needed to provide our services, for example:
        </p>
        <ul>
          <li>Our website and database hosting providers, which store your booking securely.</li>
          <li>Our text messaging provider, which delivers appointment messages if you opted in.</li>
        </ul>
        <p>
          These providers may only use your information to provide their service to us. We may also disclose information
          if required by law.
        </p>

        <h2>How long we keep your information</h2>
        <p>
          We keep appointment records for as long as needed to provide our services and maintain accurate business
          records. You can ask us to delete your information at any time (see “Your choices” below).
        </p>

        <h2>How we protect your information</h2>
        <p>
          Your information is stored on secure, access-controlled systems and sent over encrypted (HTTPS) connections.
          Only {STUDIO_NAME} staff who manage appointments can see your booking details.
        </p>

        <h2>Your choices and rights</h2>
        <ul>
          <li>
            <strong>Stop text messages:</strong> reply STOP to any message from us at any time.
          </li>
          <li>
            <strong>See, correct, or delete your information:</strong> contact us using the details below and we will help.
          </li>
          <li>
            <strong>California residents:</strong> you may have additional rights under California law, including the right
            to know what personal information we collect and to request its deletion. We do not sell personal information.
          </li>
        </ul>

        <h2>Children’s privacy</h2>
        <p>
          Our website is not directed to children under 13, and we do not knowingly collect personal information from
          children under 13. Appointments for minors should be booked by a parent or guardian.
        </p>

        <h2>Changes to this policy</h2>
        <p>
          We may update this Privacy Policy from time to time. The effective date at the top of this page shows when it was
          last changed.
        </p>

        <h2>Contact us</h2>
        <p>
          {STUDIO_NAME}
          <br />
          Phone: <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a>
          <br />
          Email: <a href={`mailto:${BOOKINGS_EMAIL}`}>{BOOKINGS_EMAIL}</a>
        </p>
      </div>
    </main>
  )
}
