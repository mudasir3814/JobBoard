import { useEffect, useMemo, useState } from 'react'
import { Auth } from '../hooks/useAuthentication'
import { sessionClient } from '../services/authentication'

export function AuthProvider({children}) {
  const [session, setSession] = useState(null)
  const api = useMemo(() => sessionClient(session?.accessToken, () =>
    setSession(active => active === session ? null : active)), [session])
  useEffect(() => {
    if (!session) return
    const timer = setTimeout(() => setSession(null), Date.parse(session.expiresAt) - Date.now())
    return () => clearTimeout(timer)
  }, [session])
  return <Auth.Provider value={{api, user:session?.user, setSession}}>{children}</Auth.Provider>
}
