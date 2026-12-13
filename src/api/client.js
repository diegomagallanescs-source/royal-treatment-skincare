import { API_BASE } from '../config'

/**
 * Every API failure becomes an ApiError with:
 *   status  – HTTP status (0 when the server couldn't be reached)
 *   code    – the API's error code (VALIDATION_FAILED, SLOT_UNAVAILABLE, …) or NETWORK
 *   fields  – per-field messages for forms, when the API sent them
 */
export class ApiError extends Error {
  constructor(status, code, message, fields = null) {
    super(message)
    this.status = status
    this.code = code
    this.fields = fields
  }

  /** True for failures the customer can't fix themselves: show "please call us". */
  get isUnexpected() {
    return this.status === 0 || this.status >= 500 || this.code === 'SERVER_ERROR' || this.code === 'NETWORK'
  }
}

const TIMEOUT_MS = 20000

export async function request(path, { method = 'GET', body, headers, signal } = {}) {
  const controller = new AbortController()
  const timer = setTimeout(() => controller.abort(), TIMEOUT_MS)
  signal?.addEventListener('abort', () => controller.abort())

  let res
  try {
    res = await fetch(`${API_BASE}${path}`, {
      method,
      credentials: 'include',
      headers: {
        Accept: 'application/json',
        ...(body ? { 'Content-Type': 'application/json' } : {}),
        ...headers,
      },
      body: body ? JSON.stringify(body) : undefined,
      signal: controller.signal,
    })
  } catch (err) {
    if (signal?.aborted) throw err
    throw new ApiError(0, 'NETWORK', 'We couldn’t reach our booking system.')
  } finally {
    clearTimeout(timer)
  }

  if (res.status === 204) return null

  const data = await res.json().catch(() => null)
  if (!res.ok) {
    throw new ApiError(
      res.status,
      data?.code || (res.status >= 500 ? 'SERVER_ERROR' : 'ERROR'),
      data?.message || 'Something went wrong.',
      data?.fields || null,
    )
  }
  return data
}

export const apiUrl = (path) => `${API_BASE}${path}`
