import { mockGetTickets, mockCreateTicket } from './mockTickets.js'

const USE_MOCK = import.meta.env.VITE_USE_MOCK === 'true'
const baseUrl = import.meta.env.VITE_API_BASE_URL

function authHeaders() {
  const token = localStorage.getItem('token')
  const headers = { 'Content-Type': 'application/json' }
  if (token) {
    headers['Authorization'] = `Bearer ${token}`
  }
  return headers
}

export async function getTickets() {
  if (USE_MOCK) return mockGetTickets()

  const response = await fetch(`${baseUrl}/api/tickets`, {
    headers: authHeaders()
  })
  if (!response.ok) {
    const data = await response.json().catch(() => ({}))
    return { ok: false, status: response.status, data }
  }
  return { ok: true, status: response.status, data: await response.json() }
}

export async function createTicket(body) {
  if (USE_MOCK) return mockCreateTicket(body)

  const response = await fetch(`${baseUrl}/api/tickets`, {
    method: 'POST',
    headers: authHeaders(),
    body: JSON.stringify(body)
  })
  const data = await response.json().catch(() => ({}))
  return { ok: response.ok, status: response.status, data }
}

export async function assignTicket(id, assigneeUserId) {
  const response = await fetch(`${baseUrl}/api/tickets/${id}/assignee`, {
    method: 'PATCH',
    headers: authHeaders(),
    body: JSON.stringify({ assigneeUserId })
  })
  const data = await response.json().catch(() => ({}))
  return { ok: response.ok, status: response.status, data }
}

export async function changeTicketStatus(id, status) {
  const response = await fetch(`${baseUrl}/api/tickets/${id}/status`, {
    method: 'PATCH',
    headers: authHeaders(),
    body: JSON.stringify({ status })
  })
  const data = await response.json().catch(() => ({}))
  return { ok: response.ok, status: response.status, data }
}