import { useEffect, useState } from 'react'
import { Link, Navigate, Outlet, useLocation, useNavigate } from 'react-router'
import { Bookmark, FileText, BriefcaseBusiness, LogOut, LayoutDashboard, PencilLine } from 'lucide-react'
import { current, logout } from '../services/authentication'
import { useAuthentication, home, editor } from '../hooks/useAuthentication'
import { Brand } from '../components/Brand'

export function ProtectedRoute({role}) {
  const {user, api, setSession} = useAuthentication()
  const location = useLocation()
  const navigate = useNavigate()
  const [state, setState] = useState('checking')
  useEffect(() => {
    if (!user) return
    let live = true
    current(api).then(({data}) => {
      if (!live) return
      if (data.id !== user.id || data.role !== user.role) setSession(null)
      else setState('ready')
    }).catch(() => live && setState('failed'))
    return () => { live = false }
  }, [api, user, setSession])
  if (!user) return <Navigate replace to="/login" state={{from:location.pathname}}/>
  if (state === 'checking') return <p role="status">Checking access…</p>
  if (state === 'failed') return <main className="wrap panel"><p role="alert">Unable to verify access.</p>
    <button className="refresh" onClick={()=>navigate(location.pathname,{replace:true})}>Retry</button></main>
  if (role !== user.role) return <Navigate replace to={home(user.role)} state={{denied:true}}/>
  async function signOut() {
    setState('leaving')
    let failed = false
    try { await logout(api) } catch { failed = true }
    setSession(null)
    navigate('/login',{replace:true,state:{failed}})
  }
  return <>
    <header className="bg-white"><div className="wrap flex flex-wrap justify-between items-center gap-4 py-5">
      <Link to="/"><Brand/></Link><Link to="/jobs">Browse jobs</Link><button className="inline-flex gap-2 cursor-pointer" disabled={state==='leaving'} onClick={signOut}><LogOut/>Sign out</button>
    </div></header>
    <div className="wrap grid gap-6 md:grid-cols-[210px_minmax(0,1fr)] py-8">
      <nav className="rail" aria-label={role}><strong>{role}</strong>
        <Link to={home(role)}><LayoutDashboard/>Dashboard</Link>
        {role==='Candidate' && <Link to="/candidate/saved"><Bookmark/>Saved jobs</Link>}
        {editor(role) && <Link to={editor(role)}><PencilLine/>{role==='Candidate'?'My profile':'Company profile'}</Link>}
        {role==='Employer' && <Link to="/employer/jobs"><BriefcaseBusiness/>Manage jobs</Link>}
        {role==='Candidate' && <Link to="/candidate/applications"><FileText/>My applications</Link>}
        {role==='Employer' && <Link to="/employer/applicants"><FileText/>Applicants</Link>}
      </nav>
      <main className="space-y-5 min-w-0">{location.state?.denied && <p role="alert">That page is restricted to another role.</p>}<Outlet/></main>
    </div>
  </>
}
