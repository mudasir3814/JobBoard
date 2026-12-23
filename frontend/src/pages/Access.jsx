import { useState, useEffect, useRef } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { ArrowRight } from 'lucide-react'
import { Brand } from '../components/Brand'
import { Skyline } from '../layouts/AppLayout'
import { useAuthentication, home, editor } from '../hooks/useAuthentication'
import { login, register } from '../services/authentication'

export function Access({registerMode}) {
  const {user, api, setSession} = useAuthentication()
  const {state} = useLocation()
  const navigate = useNavigate()
  const [error, setError] = useState('')
  const alert = useRef(null)
  useEffect(()=>{if (error) alert.current?.focus()},[error])
  const [busy, setBusy] = useState(false)
  if (user) {
    const from = state?.from
    const management = user.role === 'Employer' &&
      /^\/employer\/jobs(?:\/new|\/[0-9a-f-]{36}\/edit)?$/i.test(from)
    const application = user.role==='Candidate' && /^\/candidate\/(saved|applications|apply\/[0-9a-f-]{36})$/i.test(from)
    const review = user.role==='Employer' && /^\/employer\/applicants(\/[0-9a-f-]{36})?$/i.test(from)
    const allowed = from && ((user.role==='Administrator' && ['/admin/users','/admin/jobs'].includes(from)) || review || application || management || [home(user.role),editor(user.role)].includes(from))
    return <Navigate replace to={allowed ? state.from : home(user.role)}
      state={{denied:!!state?.from && !allowed}}/>
  }
  const title = registerMode ? 'Create account' : 'Sign in'
  async function submit(event) {
    event.preventDefault()
    const input = Object.fromEntries(new FormData(event.currentTarget))
    setError('')
    setBusy(true)
    try {
      if (registerMode) {
        await register(api,input)
        navigate('/login',{state:{created:true}})
      } else {
        const {data} = await login(api,input)
        setSession(data)
      }
    } catch (e) {
      setError(e.problem?.title || 'Connection failed. Please try again.')
    } finally { setBusy(false) }
  }
  return <main className="wrap py-8">
    <Link to="/"><Brand/></Link>
    <div className="hero grid gap-8 md:grid-cols-2 items-start">
      <div><p className="font-semibold text-teal-900">Job Board / Accounts</p>
        <p className="text-4xl font-bold tracking-tight my-4">{registerMode?'Find your place.':'Welcome back.'}</p>
        <p>One workspace for your professional profile.</p>
        <div className="hidden lg:block"><Skyline/></div>
      </div>
      <form className="panel board-form relative" onSubmit={submit}>
        <h1>{title}</h1>
        {state?.created && <p role="status">Account created. Sign in to continue.</p>}
        {state?.failed && <p role="alert">Signed out locally. Server revocation could not be confirmed.</p>}
        {registerMode && <fieldset><legend>Account type</legend><div className="flex flex-wrap gap-4">
          {['Candidate','Employer'].map(role=><label key={role}><input type="radio" name="role" value={role} defaultChecked={role===(state?.role==='Employer'?'Employer':'Candidate')}/> {role}</label>)}
        </div></fieldset>}
        <label>Email<input name="email" type="email" autoComplete="username" required maxLength={256}/></label>
        <label>Password<input name="password" type="password" autoComplete={registerMode?'new-password':'current-password'} required maxLength={256} minLength={registerMode?8:1}/></label>
        {registerMode && <p className="text-sm">Use 8 or more characters with uppercase, lowercase, a number and a symbol.</p>}
        {error && <p role="alert" tabIndex={-1} ref={alert}>{error}</p>}
        <button className="refresh" disabled={busy}>{busy?'Please wait…':title}<ArrowRight size={17}/></button>
        <Link to={registerMode?'/login':'/register'}>{registerMode?'Sign in':'Create account'}</Link>
      </form>
    </div>
  </main>
}
