const baseUrl = import.meta.env.VITE_API_BASE_URL

export async function login(login, password) {
  const response = await fetch(`${baseUrl}/api/auth/login`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ login, password })
  })

  const data = await response.json().catch(() => ({}))

  if (!response.ok) {
    return { ok: false, status: response.status, data }
  }

  localStorage.setItem('token', data.token)
  localStorage.setItem('role', data.role)
  localStorage.setItem('userId', String(data.userId))
  localStorage.setItem('login', data.login)

  return { ok: true, status: response.status, data }
}

export function logout() {
  localStorage.removeItem('token')
  localStorage.removeItem('role')
  localStorage.removeItem('userId')
  localStorage.removeItem('login')
}

export function getCurrentUser() {
  const token = localStorage.getItem('token')
  if (!token) return null
  return {
    token,
    role: localStorage.getItem('role'),
    userId: Number(localStorage.getItem('userId')),
    login: localStorage.getItem('login')
  }
}