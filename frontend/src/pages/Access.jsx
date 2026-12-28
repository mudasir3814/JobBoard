import { useState, useEffect, useRef } from 'react'
import { Link, Navigate, useLocation, useNavigate } from 'react-router'
import { ArrowRight } from 'lucide-react'
import { Brand } from '../components/Brand'
import { Skyline } from '../layouts/AppLayout'
import { useAuthentication, home, editor } from '../hooks/useAuthentication'
import { login, register } from '../services/authentication'

const passwordRequirements = [
  {label:'At least 8 characters', test:value=>value.length>=8},
  {label:'At least one uppercase letter', test:value=>/\p{Lu}/u.test(value)},
  {label:'At least one lowercase letter', test:value=>/\p{Ll}/u.test(value)},
  {label:'At least one digit', test:value=>/\p{Nd}/u.test(value)},
  {label:'At least one non-alphanumeric character', test:value=>/[^\p{L}\p{N}]/u.test(value)},
  {label:'At least one unique character', test:value=>new Set(value).size>=1}
]

function emailIssues(value,input) {
  if (!value.trim()) return ['Enter your email address.']
  if (value.length>256) return ['Email must be 256 characters or fewer.']
  if (input?.validity.typeMismatch) return ['Enter a valid email address.']
  return []
}

function registrationProblem(error) {
  const problem=error?.problem
  const fields={email:[],password:[],role:[]}
  const other=[]
  for (const [name, messages] of Object.entries(problem?.errors ?? {})) {
    const key=name.toLowerCase()
    const target=Object.hasOwn(fields,key) ? key : null
    const values=Array.isArray(messages) ? messages : [String(messages)]
    if (target) fields[target].push(...values)
    else other.push(...values)
  }
  if (problem?.code==='duplicate')
    fields.email.push(problem.title || 'An account already uses this email.')
  if (problem?.code==='invalid_role')
    fields.role.push(problem.title || 'Choose Candidate or Employer.')

  const hasFieldErrors=Object.values(fields).some(messages=>messages.length>0)
  const summary=other.length ? other.join(' ')
    : hasFieldErrors ? 'Please correct the highlighted fields.'
    : problem?.code==='invalid_registration'
      ? 'Registration was rejected. Check your email and the password requirements.'
      : problem?.title || 'Unable to create the account. Check your connection and try again.'
  return {fields,summary}
}

export function Access({registerMode}) {
  const {user, api, setSession} = useAuthentication()
  const {state} = useLocation()
  const navigate = useNavigate()
  const [formError, setFormError] = useState('')
  const [serverErrors, setServerErrors] = useState({})
  const [submitted, setSubmitted] = useState(false)
  const [touched, setTouched] = useState({})
  const [fields, setFields] = useState({
    email:'',
    password:'',
    role:state?.role==='Employer' ? 'Employer' : 'Candidate'
  })
  const alert = useRef(null)
  const emailInput = useRef(null)
  const [busy, setBusy] = useState(false)
  const emailLocalErrors=registerMode && (submitted || touched.email)
    ? emailIssues(fields.email,emailInput.current) : []
  const emailErrors=[...(serverErrors.email ?? []),...emailLocalErrors]
  const passwordChecks=passwordRequirements.map(rule=>({...rule,met:rule.test(fields.password)}))
  const passwordInvalid=registerMode && (submitted || touched.password) &&
    (!fields.password || fields.password.length>256 || passwordChecks.some(rule=>!rule.met))
  const passwordErrors=[...(serverErrors.password ?? [])]
  if (registerMode && (submitted || touched.password)) {
    if (!fields.password) passwordErrors.push('Enter your password.')
    else if (fields.password.length>256) passwordErrors.push('Password must be 256 characters or fewer.')
  }
  const roleErrors=serverErrors.role ?? []
  const hasLocalErrors=registerMode && submitted &&
    (emailIssues(fields.email,emailInput.current).length>0 || passwordInvalid)
  const summaryError=formError || (hasLocalErrors ? 'Please correct the highlighted fields.' : '')
  useEffect(()=>{if (summaryError) alert.current?.focus()},[summaryError])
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
  function updateField(name,value) {
    setFields(current=>({...current,[name]:value}))
    setTouched(current=>({...current,[name]:true}))
    setServerErrors(current=>({...current,[name]:[]}))
    setFormError('')
  }
  async function submit(event) {
    event.preventDefault()
    setFormError('')
    setServerErrors({})
    if (registerMode) {
      setSubmitted(true)
      const emailInvalid=emailIssues(fields.email,emailInput.current).length>0
      const passwordInvalidNow=!fields.password || fields.password.length>256 ||
        passwordChecks.some(rule=>!rule.met)
      if (emailInvalid || passwordInvalidNow) return
    }
    const input = registerMode
      ? {email:fields.email,password:fields.password,role:fields.role}
      : Object.fromEntries(new FormData(event.currentTarget))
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
      if (registerMode) {
        const feedback=registrationProblem(e)
        setServerErrors(feedback.fields)
        setFormError(feedback.summary)
      } else setFormError(e.problem?.title || 'Connection failed. Please try again.')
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
      <form className="panel board-form relative" onSubmit={submit} noValidate={registerMode}>
        <h1>{title}</h1>
        {state?.created && <p role="status">Account created. Sign in to continue.</p>}
        {state?.failed && <p role="alert">Signed out locally. Server revocation could not be confirmed.</p>}
        {registerMode && <fieldset aria-describedby={roleErrors.length ? 'role-error' : undefined}>
          <legend>Account type</legend>
          <div className="flex flex-wrap gap-4">
            {['Candidate','Employer'].map(role=><label key={role}>
              <input type="radio" name="role" value={role} checked={fields.role===role}
                aria-invalid={roleErrors.length>0}
                onChange={event=>updateField('role',event.target.value)}/> {role}
            </label>)}
          </div>
          {roleErrors.length>0 && <ul id="role-error" className="field-errors" aria-live="polite">
            {roleErrors.map((message,index)=><li key={index}>{message}</li>)}
          </ul>}
        </fieldset>}
        <label>Email
          <input ref={emailInput} name="email" type="email" autoComplete="username" required maxLength={256}
            value={fields.email} aria-invalid={emailErrors.length>0}
            aria-describedby={registerMode ? `email-help${emailErrors.length ? ' email-error' : ''}` : undefined}
            onChange={event=>updateField('email',event.target.value)}
            onBlur={()=>setTouched(current=>({...current,email:true}))}/>
        </label>
        {registerMode && <p id="email-help" className="text-sm">Use a valid email address up to 256 characters.</p>}
        {emailErrors.length>0 && <ul id="email-error" className="field-errors" aria-live="polite">
          {emailErrors.map((message,index)=><li key={index}>{message}</li>)}
        </ul>}
        <label>Password
          <input name="password" type="password"
            autoComplete={registerMode?'new-password':'current-password'} required maxLength={256}
            minLength={registerMode?8:1} value={fields.password}
            aria-invalid={passwordErrors.length>0 || passwordInvalid}
            aria-describedby={registerMode
              ? `password-help password-requirements${passwordErrors.length ? ' password-error' : ''}`
              : undefined}
            onChange={event=>updateField('password',event.target.value)}
            onBlur={()=>setTouched(current=>({...current,password:true}))}/>
        </label>
        {registerMode && <>
          <p id="password-help" className="text-sm">Create a password that meets each requirement:</p>
          <ul id="password-requirements" aria-label="Password requirements" className="password-requirements">
          {passwordChecks.map(({label,met})=>{
            const stateName=!fields.password && !touched.password && !submitted ? 'neutral' : met ? 'met' : 'required'
            return <li key={label} className="password-rule" data-state={stateName}>
              <span>{label}</span>
              <strong>{stateName==='met' ? 'Met' : stateName==='required' ? 'Required' : 'Not checked'}</strong>
            </li>
          })}
          </ul>
        </>}
        {passwordErrors.length>0 && <ul id="password-error" className="field-errors" aria-live="polite">
          {passwordErrors.map((message,index)=><li key={index}>{message}</li>)}
        </ul>}
        {summaryError && <p role="alert" tabIndex={-1} ref={alert}>{summaryError}</p>}
        <button className="refresh" disabled={busy}>{busy?'Please wait…':title}<ArrowRight size={17}/></button>
        <Link to={registerMode?'/login':'/register'}>{registerMode?'Sign in':'Create account'}</Link>
      </form>
    </div>
  </main>
}
