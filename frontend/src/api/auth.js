import { apiRequest } from './client.js'

// De Identity-routes van de API. De cookie wordt door de browser bewaard, niet door React.
export const register = gegevens => apiRequest('/auth/register', { method: 'POST', body: gegevens })
export const login = gegevens => apiRequest('/auth/login', { method: 'POST', body: gegevens })
export const logout = () => apiRequest('/auth/logout', { method: 'POST' })
export const getMe = () => apiRequest('/auth/me')
