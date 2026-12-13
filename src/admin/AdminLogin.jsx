import { useState } from 'react'
import { login } from './api'

const LOGO_URL = 'https://static.wixstatic.com/media/2908e0_ae0890bf293b4175918c7749d8e29c0d~mv2.png'

export default function AdminLogin({ onSuccess }) {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState('')
  const [submitting, setSubmitting] = useState(false)

  const handleSubmit = async (e) => {
    e.preventDefault()
    if (submitting) return
    if (!username.trim() || !password) {
      setError('Enter your username and password.')
      return
    }

    setSubmitting(true)
    setError('')
    try {
      const session = await login(username.trim(), password)
      setPassword('')
      onSuccess(session.username)
    } catch (err) {
      // Server messages are generic on purpose ("Invalid username or password.")
      setError(err.message)
      setPassword('')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <div className="adm-shell adm-center adm-login-bg">
      <form className="adm-login-card" onSubmit={handleSubmit} noValidate>
        <img
          src={LOGO_URL}
          alt=""
          className="adm-login-logo"
          onError={(e) => (e.currentTarget.style.display = 'none')}
        />
        <p className="adm-eyebrow">Royal Treatment</p>
        <h1 className="adm-login-title">Studio Admin</h1>

        <label className="adm-field">
          <span>Username</span>
          <input
            type="text"
            name="username"
            autoComplete="username"
            autoCapitalize="none"
            spellCheck={false}
            maxLength={64}
            value={username}
            onChange={(e) => setUsername(e.target.value)}
            autoFocus
          />
        </label>

        <label className="adm-field">
          <span>Password</span>
          <input
            type="password"
            name="password"
            autoComplete="current-password"
            maxLength={128}
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </label>

        {error && (
          <p className="adm-error" role="alert">
            {error}
          </p>
        )}

        <button type="submit" className="adm-btn adm-btn-primary adm-btn-block" disabled={submitting}>
          {submitting ? 'Signing in…' : 'Sign in'}
        </button>

        <a href="/" className="adm-login-back">
          ← Back to website
        </a>
      </form>
    </div>
  )
}
