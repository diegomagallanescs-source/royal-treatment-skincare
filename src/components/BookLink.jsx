import { bookingHref } from '../config'

/** A "Book" link into the built-in booking flow, optionally preselecting a treatment. */
export default function BookLink({ serviceId, children, ...props }) {
  return (
    <a href={bookingHref(serviceId)} {...props}>
      {children}
    </a>
  )
}
