import { STUDIO_OWNER, STUDIO_PHONE, STUDIO_PHONE_TEL } from '../config'

/**
 * Shown whenever something fails that the customer can't fix (server down,
 * no connection, unexpected error). Always gives them a way to still book.
 */
export default function CallUsPanel({ title, message, onRetry, compact = false }) {
  return (
    <div className={`bk-callus${compact ? ' compact' : ''}`} role="alert">
      <div className="bk-callus-icon" aria-hidden="true">!</div>
      <div className="bk-callus-body">
        <strong>{title || 'Something went wrong'}</strong>
        <p>
          {message || 'We couldn’t complete that just now.'} Please call {STUDIO_OWNER} at{' '}
          <a href={STUDIO_PHONE_TEL}>{STUDIO_PHONE}</a> and we’ll get you booked.
        </p>
        <div className="bk-callus-actions">
          <a href={STUDIO_PHONE_TEL} className="bk-btn bk-btn-primary">
            Call {STUDIO_PHONE}
          </a>
          {onRetry && (
            <button type="button" className="bk-btn bk-btn-ghost" onClick={onRetry}>
              Try again
            </button>
          )}
        </div>
      </div>
    </div>
  )
}
