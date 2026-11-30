import { useState } from 'react'
import { useNavigate } from 'react-router'
import { useAuth } from '../auth/AuthContext.jsx'

export default function LoginPage() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fout, setFout] = useState('')

  async function submit(e) {
    e.preventDefault()
    setFout('')
    try {
      await login({ email, password })
      navigate('/projects')
    } catch (err) {
      setFout(err.status === 401 ? 'E-mailadres of wachtwoord klopt niet.' : err.message)
    }
  }

  return (
    <section>
      <h1>Inloggen</h1>
      {fout && <p role="alert">{fout}</p>}
      <form onSubmit={submit}>
        <p>
          <label htmlFor="email">E-mailadres</label><br />
          <input id="email" type="email" required autoComplete="username" value={email} onChange={e => setEmail(e.target.value)} />
        </p>
        <p>
          <label htmlFor="password">Wachtwoord</label><br />
          <input id="password" type="password" required autoComplete="current-password" value={password} onChange={e => setPassword(e.target.value)} />
        </p>
        <button type="submit">Inloggen</button>
      </form>
    </section>
  )
}
