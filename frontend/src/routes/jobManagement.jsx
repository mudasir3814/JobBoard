import {Route, Link} from 'react-router'
import {BriefcaseBusiness, Plus} from 'lucide-react'
import {JobEditor} from '../pages/JobEditor'
import {ManageJobs} from '../pages/ManageJobs'
import {useJobManagement} from '../hooks/useJobManagement'

export const jobRoutes = <>
  <Route path="jobs" element={<ManageJobs/>}/>
  <Route path="jobs/new" element={<JobEditor/>}/>
  <Route path="jobs/:id/edit" element={<JobEditor/>}/>
</>

export function EmployerSummary() {
  const {data,error,reload} = useJobManagement()
  return <section className="panel">
    <h2><BriefcaseBusiness aria-hidden="true"/>Job postings</h2>
    {data ? <p className="mt-4"><strong className="text-3xl">{data.total}</strong> managed postings</p>
      : error ? <button className="refresh" onClick={reload}>Retry job count</button>
      : <p role="status">Loading jobs…</p>}
    <div className="flex gap-4 flex-wrap items-baseline">
      <Link className="refresh" to="/employer/jobs">Manage jobs</Link>
      <Link className="inline-flex gap-1 font-semibold" to="/employer/jobs/new"><Plus/>Create job</Link>
    </div>
  </section>
}
