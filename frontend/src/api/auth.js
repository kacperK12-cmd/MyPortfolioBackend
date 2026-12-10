import { apiRequest } from './client.js'

export const register = gegevens => apiRequest('/auth/register', { method: 'POST', body: gegevens })
export const login = gegevens => apiRequest('/auth/login', { method: 'POST', body: gegevens })
export const logout = () => apiRequest('/auth/logout', { method: 'POST' })
export const getMe = () => apiRequest('/auth/me')
