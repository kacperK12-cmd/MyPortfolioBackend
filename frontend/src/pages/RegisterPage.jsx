import { useState } from 'react'
import { Link } from 'react-router'
import { register } from '../api/auth.js'

export default function RegisterPage() {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fout, setFout] = useState('')
  const [gelukt, setGelukt] = useState(false)

  async function submit(e) {
    e.preventDefault()
    setFout('')
    try {
      await register({ email, password })
      setGelukt(true)
    } catch (err) {
      setFout(err.message)
    }
  }

  if (gelukt) {
    return (
      <section>
        <h1>Registreren</h1>
        <p role="status">Je account is aangemaakt met de rol Gast. <Link to="/login">Log nu in</Link>.</p>
      </section>
    )
  }

  return (
    <section>
      <h1>Registreren</h1>
      {fout && <p role="alert">{fout}</p>}
      <form onSubmit={submit}>
        <p>
          <label htmlFor="email">E-mailadres</label><br />
          <input id="email" type="email" required autoComplete="username" value={email} onChange={e => setEmail(e.target.value)} />
        </p>
        <p>
          <label htmlFor="password">Wachtwoord</label><br />
          <input id="password" type="password" required autoComplete="new-password" value={password} onChange={e => setPassword(e.target.value)} />
          <br /><small>Minimaal 6 tekens, met een hoofdletter, een kleine letter, een cijfer en een leesteken.</small>
        </p>
        <button type="submit">Account maken</button>
      </form>
    </section>
  )
}
