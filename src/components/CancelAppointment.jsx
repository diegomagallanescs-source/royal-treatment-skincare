import { BOOKINGS_EMAIL, BOOKINGS_SMS, BOOKINGS_TEXT, STUDIO_PHONE, STUDIO_PHONE_TEL, bookLinkProps } from '../config'

export default function CancelAppointment() {
  return (
    <div className="cancel-page">
      <div className="container">
        <div className="cancel-page-inner">

          <span className="section-label">Appointments</span>
          <h1>Cancel Appointment</h1>

          <p className="cancel-page-intro">
            To cancel your appointment, please email or text our bookings manager.
            Include the date and time you had chosen for your appointment. Once completed,
            you will receive a confirmation email for your cancellation. Thank you — we
            look forward to serving you at a later date!
          </p>


          <div className="cancel-contact-cards">

            {/* Booking Team */}
            <div className="cancel-contact-card">
              <p className="cancel-contact-card-label">Booking Team</p>
              <p className="cancel-contact-card-name">Bookings Manager</p>
              <div className="cancel-contact-item">
                <span className="cancel-contact-icon">✉</span>
                <span>
                  Email:{' '}
                  <a href={`mailto:${BOOKINGS_EMAIL}`}>{BOOKINGS_EMAIL}</a>
                </span>
              </div>
              <div className="cancel-contact-item">
                <span className="cancel-contact-icon">✆</span>
                <span>
                  Text:{' '}
                  <a href={BOOKINGS_SMS}>{BOOKINGS_TEXT}</a>
                </span>
              </div>
            </div>

            {/* Dawn */}
            <div className="cancel-contact-card">
              <p className="cancel-contact-card-label">Or Reach Directly</p>
              <p className="cancel-contact-card-name">Dawn</p>
              <div className="cancel-contact-item">
                <span className="cancel-contact-icon">✆</span>
                <span>
                  <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a>
                </span>
              </div>
            </div>

          </div>

          <p className="cancel-note">
            Please include your name, appointment date, and time in your message so we
            can locate your booking quickly.
          </p>

          <a
            {...bookLinkProps()}
            className="btn-primary"
          >
            Book a New Appointment
          </a>

        </div>
      </div>
    </div>
  )
}
