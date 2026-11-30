import { createContext, useContext, useEffect, useState } from 'react'
import * as authApi from '../api/auth.js'

const AuthContext = createContext(null)

// Bewaart wie er is ingelogd, zodat elke pagina dat kan gebruiken.
export function AuthProvider({ children }) {
  const [user, setUser] = useState(null) // { email, rollen } of null
  const [laden, setLaden] = useState(true)

  // Vraag de API wie er is ingelogd. Geen geldige cookie geeft 401, dan is er niemand ingelogd.
  async function refreshUser() {
    try {
      setUser(await authApi.getMe())
    } catch {
      setUser(null)
    } finally {
      setLaden(false)
    }
  }

  // Bij het laden of herladen van de pagina: aanmeldstatus ophalen.
  useEffect(() => {
    refreshUser()
  }, [])

  async function login(gegevens) {
    await authApi.login(gegevens)
    await refreshUser()
  }

  async function logout() {
    await authApi.logout()
    setUser(null)
  }

  // Alleen Editor en Admin zien de beheerknoppen. De API controleert dit zelf ook.
  const canEdit = user?.rollen?.some(r => r === 'Editor' || r === 'Admin') ?? false

  return (
    <AuthContext.Provider value={{ user, laden, canEdit, login, logout }}>
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  return useContext(AuthContext)
}
