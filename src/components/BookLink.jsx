import { ONLINE_BOOKING, bookingHref } from '../config'

/**
 * A "Book" link that goes to the new booking page when online booking is on,
 * or opens the Wix booking page in a new tab when it's off.
 */
export default function BookLink({ serviceId, children, ...props }) {
  const external = !ONLINE_BOOKING
  return (
    <a
      href={bookingHref(serviceId)}
      {...(external ? { target: '_blank', rel: 'noopener noreferrer' } : {})}
      {...props}
    >
      {children}
    </a>
  )
}
