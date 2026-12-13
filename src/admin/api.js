// Admin API client.
//
// Auth talks to the real ASP.NET API (session lives in an HTTP-only cookie,
// so no token is ever stored in JavaScript or localStorage).
//
// Appointments and availability are TEMPORARY in-memory stubs with the same
// async shape the real endpoints will have. Nothing here persists: a page
// refresh starts empty again. Swap each function body for a `request(...)`
// call once the back-end endpoints exist.

import { services } from '../data/servicesData'
import { parseDuration } from './dateUtils'

const BASE = import.meta.env.VITE_API_BASE_URL || '/api/v1'

export class ApiError extends Error {
  constructor(status, message) {
    super(message)
    this.status = status
  }
}

async function request(path, { method = 'GET', body } = {}) {
  let res
  try {
    res = await fetch(`${BASE}${path}`, {
      method,
      credentials: 'include',
      headers: body ? { 'Content-Type': 'application/json' } : undefined,
      body: body ? JSON.stringify(body) : undefined,
    })
  } catch {
    throw new ApiError(0, 'Could not reach the server. Please try again.')
  }

  if (res.status === 204) return null
  const data = await res.json().catch(() => null)
  if (!res.ok) {
    throw new ApiError(res.status, data?.message || 'Something went wrong. Please try again.')
  }
  return data
}

// ── Auth (real) ─────────────────────────────────────────────────────────────
export const login = (username, password) =>
  request('/auth/login', { method: 'POST', body: { username, password } })

export const logout = () => request('/auth/logout', { method: 'POST' })

export const getSession = () => request('/auth/me')

// ── Services (from the front-end list until the services endpoint exists) ──
export const treatmentOptions = services
  .filter((s) => !s.addOn && s.category !== 'Add-Ons')
  .map((s) => ({ id: s.id, name: s.name, minutes: parseDuration(s.duration), price: s.price }))

export const addOnOptions = services
  .filter((s) => s.addOn || s.category === 'Add-Ons')
  .map((s) => ({ id: s.id, name: s.name, minutes: parseDuration(s.duration), price: s.price }))

export function totalMinutes(serviceId, addOnIds = []) {
  const main = treatmentOptions.find((t) => t.id === serviceId)?.minutes ?? 0
  const extra = addOnIds.reduce((sum, id) => sum + (addOnOptions.find((a) => a.id === id)?.minutes ?? 0), 0)
  return main + extra
}

// ── Appointments (STUB → GET/POST/PUT/DELETE /admin/appointments) ──────────
let appointments = []
let nextId = 1

export async function listAppointments() {
  return appointments.map((a) => ({ ...a }))
}

export async function createAppointment(input) {
  const appt = { ...input, id: nextId++ }
  appointments = [...appointments, appt]
  return { ...appt }
}

export async function updateAppointment(id, input) {
  appointments = appointments.map((a) => (a.id === id ? { ...input, id } : a))
  return { ...input, id }
}

export async function deleteAppointment(id) {
  appointments = appointments.filter((a) => a.id !== id)
}

// ── Availability (STUB → GET/PUT /admin/availability) ──────────────────────
// Defaults match the hours shown on the public site.
let availability = {
  weekly: [
    { day: 0, open: false, start: '10:00', end: '14:00' },
    { day: 1, open: true, start: '11:00', end: '19:00' },
    { day: 2, open: false, start: '10:00', end: '18:00' },
    { day: 3, open: true, start: '11:00', end: '19:00' },
    { day: 4, open: true, start: '10:00', end: '18:00' },
    { day: 5, open: true, start: '10:00', end: '18:00' },
    { day: 6, open: true, start: '10:00', end: '14:00' },
  ],
  // Specific dates that differ from the weekly hours: { date: 'YYYY-MM-DD', closed, start, end, note }
  overrides: [],
}

export async function getAvailability() {
  return structuredClone(availability)
}

export async function saveAvailability(next) {
  availability = structuredClone(next)
  return structuredClone(availability)
}
