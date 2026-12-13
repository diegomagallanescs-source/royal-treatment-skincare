import { useEffect, useState } from 'react'
import './admin.css'
import { getSession, logout } from './api'
import AdminLogin from './AdminLogin'
import AdminDashboard from './AdminDashboard'

export default function AdminApp() {
  // 'checking' | 'signed-out' | 'signed-in'
  const [status, setStatus] = useState('checking')
  const [username, setUsername] = useState('')

  useEffect(() => {
    document.title = 'Admin · Royal Treatment'
    getSession()
      .then((s) => {
        setUsername(s.username)
        setStatus('signed-in')
      })
      .catch(() => setStatus('signed-out'))
  }, [])

  const handleLogout = async () => {
    try {
      await logout()
    } finally {
      setUsername('')
      setStatus('signed-out')
    }
  }

  if (status === 'checking') {
    return (
      <div className="adm-shell adm-center">
        <p className="adm-muted">Loading…</p>
      </div>
    )
  }

  if (status === 'signed-out') {
    return (
      <AdminLogin
        onSuccess={(name) => {
          setUsername(name)
          setStatus('signed-in')
        }}
      />
    )
  }

  return (
    <AdminDashboard
      username={username}
      onLogout={handleLogout}
      onSessionExpired={() => setStatus('signed-out')}
    />
  )
}
