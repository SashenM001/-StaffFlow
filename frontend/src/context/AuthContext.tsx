import { createContext, useContext, useState, type ReactNode } from 'react'
import api from '../api/client'
import type { AuthResponse, ApiResponse } from '../types'

interface AuthContextType {
  token: string | null
  user: Omit<AuthResponse, 'token'> | null
  login: (email: string, password: string) => Promise<void>
  logout: () => void
}

const AuthContext = createContext<AuthContextType>(null!)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(localStorage.getItem('token'))
  const [user, setUser] = useState<Omit<AuthResponse, 'token'> | null>(() => {
    const stored = localStorage.getItem('user')
    return stored ? JSON.parse(stored) : null
  })

  async function login(email: string, password: string) {
    const res = await api.post<ApiResponse<AuthResponse>>('/auth/login', { email, password })
    const { token: t, ...userData } = res.data.data!
    setToken(t)
    setUser(userData)
    localStorage.setItem('token', t)
    localStorage.setItem('user', JSON.stringify(userData))
  }

  function logout() {
    setToken(null)
    setUser(null)
    localStorage.removeItem('token')
    localStorage.removeItem('user')
  }

  return <AuthContext.Provider value={{ token, user, login, logout }}>{children}</AuthContext.Provider>
}

export const useAuth = () => useContext(AuthContext)
