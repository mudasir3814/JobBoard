import {jobRoutes, EmployerSummary} from './jobManagement'
import { CandidateProfile } from '../pages/CandidateProfile'
import { CompanyProfile } from '../pages/CompanyProfile'
import { Dashboard } from './profiles'
import { Routes, Route, Link, Navigate, useLocation } from 'react-router'
import { AuthProvider } from '../auth/AuthContext'
import { home, useAuthentication } from '../hooks/useAuthentication'
import { ProtectedRoute } from './ProtectedRoute'
import { Access } from '../pages/Access'
import { AppLayout } from '../layouts/AppLayout'

function BoardRoutes({check}) {
  const {user} = useAuthentication()
  const location = useLocation()
  return <Routes>
    <Route path="/" element={<AppLayout check={check} access={<Link className="font-bold text-teal-800" to={user?home(user.role):'/login'}>{user?'Dashboard':'Sign in'}</Link>}/>}/>
    <Route path="/login" element={<Access/>}/>
    <Route path="/register" element={<Access registerMode/>}/>
    {['Candidate','Employer','Administrator'].map(role =>
      <Route key={role} path={home(role)} element={<ProtectedRoute key={location.key} role={role}/>}>
        {role==="Employer" && jobRoutes}
        {role==="Candidate" && <Route path="profile" element={<CandidateProfile/>}/>}
        {role==="Employer" && <Route path="company" element={<CompanyProfile/>}/>}
        <Route index element={role!=="Administrator"?<><Dashboard role={role}/>{role==="Employer" && <EmployerSummary/>}</>:<section className="panel"><h1>{role} workspace</h1><p>Signed in as {user?.email}</p></section>}/>
      </Route>)}
    <Route path="*" element={<Navigate replace to="/"/>}/>
  </Routes>
}

export function Application({check}) {
  return <AuthProvider><BoardRoutes check={check}/></AuthProvider>
}
