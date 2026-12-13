// Site-wide settings. Change the phone number here and every page and error message follows.

export const STUDIO_NAME = 'Royal Treatment Skincare'
export const STUDIO_OWNER = 'Dawn'
export const STUDIO_PHONE = '(909) 635-5124'
export const STUDIO_PHONE_TEL = 'tel:+19096355124'

/** Base URL of the API. Default: same origin (/api is proxied to Railway). */
export const API_BASE = import.meta.env.VITE_API_BASE_URL || '/api/v1'

/**
 * When true, every "Book" button opens the new booking page instead of Wix.
 * Set VITE_ONLINE_BOOKING=true in the hosting environment once the API is live.
 */
export const ONLINE_BOOKING = import.meta.env.VITE_ONLINE_BOOKING === 'true'

/** The existing Wix booking page, used until ONLINE_BOOKING is turned on. */
export const WIX_BOOK_URL = 'https://www.royaltreatmentskincare.net/book-online'

/**
 * Props for any <a> that books: <a {...bookLinkProps()}>Book</a>.
 * New tab for Wix; same tab for the built-in booking page.
 */
export function bookLinkProps(serviceId) {
  return ONLINE_BOOKING
    ? { href: bookingHref(serviceId) }
    : { href: WIX_BOOK_URL, target: '_blank', rel: 'noopener noreferrer' }
}

/** Where a "Book" button should go, optionally preselecting a treatment. */
export function bookingHref(serviceId) {
  if (!ONLINE_BOOKING) return WIX_BOOK_URL
  return serviceId ? `#/book?service=${serviceId}` : '#/book'
}
