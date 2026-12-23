import {SaveButton} from './SaveButton'
import {Link,useLocation} from 'react-router'
import {MapPin,CalendarDays,ArrowUpRight} from 'lucide-react'
import {useAuthentication} from '../hooks/useAuthentication'
import {date,salary} from '../services/jobDiscovery'
import {jobTypes} from '../services/jobManagement'

export function Company({job}) {
  const {api}=useAuthentication()
  return <div className="flex items-center gap-3">
    {job.logoUrl?<img className="size-11 rounded-xl object-contain" alt="" src={new URL(job.logoUrl,api.defaults.baseURL).href}/>:
      <span aria-hidden="true" className="monogram">{job.companyName.split(' ').map(s=>s[0]).join('').slice(0,2)}</span>}
    <div><strong>{job.companyName}</strong><p className="text-sm text-slate-600">{job.categoryName}</p></div>
  </div>
}

export function JobCard({job,saved=false}) {
  const location=useLocation()
  return <article className="panel vacancy">
    <Company job={job}/>
    <h3><Link to={'/jobs/'+job.id} state={{back:location.pathname+location.search}}>{job.title}<ArrowUpRight aria-hidden="true"/></Link></h3>
    <div className="flex flex-wrap items-center gap-3 text-sm">
      <span className="badge Connected">{jobTypes[job.jobType]}</span>
      <span className="inline-flex gap-1"><MapPin size={17}/>{job.location}</span>
    </div>
    <strong className="block my-4">{salary(job)}</strong>
    <div className="mt-auto border-t border-slate-200 pt-3 flex flex-wrap justify-between gap-2 text-xs text-slate-600">
      <span>Posted {date.format(new Date(job.postedAt))}</span>
      <span className="inline-flex gap-1"><CalendarDays size={15}/>Closes {date.format(new Date(job.deadlineDate))}</span>
    </div>
    {!saved && <SaveButton id={job.id}/>}
  </article>
}

export function LoadState({result}) {
  return result.error?<div role="alert">{result.error} <button className="underline" onClick={result.retry}>Retry</button></div>
    :<p role="status" className="panel motion-safe:animate-pulse">Loading opportunities…</p>
}
