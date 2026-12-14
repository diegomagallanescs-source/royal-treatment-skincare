// Site-wide settings. Change the phone number here and every page and error message follows.

export const STUDIO_NAME = 'Royal Treatment Skincare'
export const STUDIO_OWNER = 'Dawn'
export const STUDIO_PHONE = '(909) 635-5124'
export const STUDIO_PHONE_TEL = 'tel:+19096355124'
export const STUDIO_PHONE_SMS = 'sms:+19096355124'

// Cancellations go to the bookings manager by email or text (sms: links open
// the phone's messaging app, so nobody calls this number by accident)
export const BOOKINGS_EMAIL = 'dmgwebdesign@gmail.com'
export const BOOKINGS_TEXT = '(909) 636-7478'
export const BOOKINGS_SMS = 'sms:+19096367478'

/** Base URL of the API. Default: same origin (Vercel proxies /api/v1 to Railway). */
export const API_BASE = import.meta.env.VITE_API_BASE_URL || '/api/v1'

/** The built-in booking page, optionally with a treatment preselected. */
export function bookingHref(serviceId) {
  return serviceId ? `#/book?service=${serviceId}` : '#/book'
}

/** Props for any <a> that books: <a {...bookLinkProps(id)}>Book</a>. */
export function bookLinkProps(serviceId) {
  return { href: bookingHref(serviceId) }
}

/** Skin Consultation: free, no add-ons. */
export const CONSULTATION_ID = 1

/** A service's own page with photo and full description. */
export function serviceHref(serviceId) {
  return `#/services/${serviceId}`
}
