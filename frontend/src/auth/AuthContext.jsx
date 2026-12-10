import { createContext, useContext, useEffect, useState } from 'react'
import * as authApi from '../api/auth.js'

const AuthContext = createContext(null)

export function AuthProvider({ children }) {
  const [user, setUser] = useState(null)
  const [laden, setLaden] = useState(true)

  async function refreshUser() {
    try {
      setUser(await authApi.getMe())
    } catch {
      setUser(null)
    } finally {
      setLaden(false)
    }
  }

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
