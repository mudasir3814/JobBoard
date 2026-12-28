import {savedRoutes} from './savedJobs'
import {moderationRoutes} from './moderation'
import {AdminDashboard} from '../pages/AdminUsers'
import {reviewRoutes} from './applicantReview'
import {reviews} from '../services/applicantReview'
import {applicationRoutes,ApplicationSummary} from './applications'
import {jobRoutes, EmployerSummary} from './jobManagement'
import { CandidateProfile } from '../pages/CandidateProfile'
import { CompanyProfile } from '../pages/CompanyProfile'
import { Dashboard } from './profiles'
import { Routes, Route, Navigate, useLocation } from 'react-router'
import { AuthProvider } from '../auth/AuthContext'
import { home, useAuthentication } from '../hooks/useAuthentication'
import { ProtectedRoute } from './ProtectedRoute'
import { Access } from '../pages/Access'
import { discoveryRoutes } from './jobDiscovery'

function BoardRoutes({check}) {
  const {user} = useAuthentication()
  const location = useLocation()
  return <Routes>
    {discoveryRoutes(check)}
    <Route path="/login" element={<Access/>}/>
    <Route path="/register" element={<Access registerMode/>}/>
    {['Candidate','Employer','Administrator'].map(role =>
      <Route key={role} path={home(role)} element={<ProtectedRoute key={location.key} role={role}/>}>
        {role==="Candidate" && applicationRoutes}
        {role==="Candidate" && savedRoutes}
        {role==="Employer" && jobRoutes}
        {role==="Employer" && reviewRoutes}
        {role==="Administrator" && moderationRoutes}
        {role==="Candidate" && <Route path="profile" element={<CandidateProfile/>}/>}
        {role==="Employer" && <Route path="company" element={<CompanyProfile/>}/>}
        <Route index element={role!=="Administrator"?<><Dashboard role={role}/>{role==="Candidate" && <ApplicationSummary/>}{role==="Employer" && <><EmployerSummary/><ApplicationSummary path={reviews} label="Applicant review"/></>}</>:<AdminDashboard/>}/>
      </Route>)}
    <Route path="*" element={<Navigate replace to="/"/>}/>
  </Routes>
}

export function Application({check}) {
  return <AuthProvider><BoardRoutes check={check}/></AuthProvider>
}
