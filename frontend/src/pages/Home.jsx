import {Link,useLocation,useNavigate,useParams} from 'react-router'
import {ArrowRight,Search,MapPin,Layers} from 'lucide-react'
import {Skyline,ServiceStatus} from '../layouts/AppLayout'
import {useAuthentication} from '../hooks/useAuthentication'
import {useJobDiscovery} from '../hooks/useJobDiscovery'
import {Company,JobCard,LoadState} from '../components/JobCard'
import {parameters,salary,date} from '../services/jobDiscovery'
import {jobTypes} from '../services/jobManagement'

import {SaveButton} from '../components/SaveButton'

export function Home({check}) {
  const navigate=useNavigate()
  const {user}=useAuthentication()
  const catalog=useJobDiscovery('/categories')
  const recent=useJobDiscovery('/jobs','pageSize=6')
  function search(e) {
    e.preventDefault()
    navigate('/jobs?'+parameters(Object.fromEntries(new FormData(e.currentTarget))))
  }
  return <>
    <section className="hero intro">
      <p className="eyebrow">Careers across Pakistan</p>
      <h1>Find your next<br/><span>opportunity.</span></h1>
      <Skyline/>
      <form className="quick-search" onSubmit={search}>
        <label><Search/><input name="q" aria-label="Keywords" placeholder="Job title, company or keyword"/></label>
        <label><MapPin/><input name="location" aria-label="Location" placeholder="City"/></label>
        <button className="action">Search jobs <ArrowRight/></button>
      </form>
    </section>
    <section aria-label="Categories" className="flex flex-wrap items-center gap-2 mb-12">
      <h2 className="mr-2"><Layers size={18}/>Categories</h2>
      {catalog.data?catalog.data.map(c=><Link className="chip" key={c.id} to={'/jobs?categoryId='+c.id}>{c.name}</Link>):<LoadState result={catalog}/>}
    </section>
    <section><div className="section-line"><h2>Recently posted</h2><Link to="/jobs">All jobs →</Link></div>
      {!recent.data?<LoadState result={recent}/>:recent.data.total?
        <div className="card-grid">{recent.data.items.map(job=><JobCard key={job.id} job={job}/>)}</div>:<p>No open jobs right now.</p>}
    </section>
    {!user && <section className="join"><h2>Get started with Job Board</h2>
      <Link className="action" to="/register" state={{role:'Candidate'}}>Create a candidate profile</Link>
      <Link to="/register" state={{role:'Employer'}}>Register as an employer →</Link></section>}
    <details className="mt-8"><summary>Service status</summary><ServiceStatus check={check}/></details>
  </>
}

export function JobDetail() {
  const {user}=useAuthentication()
  const {id}=useParams()
  const {state}=useLocation()
  const result=useJobDiscovery('/jobs/'+encodeURIComponent(id))
  const job=result.data
  return <div className="max-w-3xl mx-auto py-9">
    <Link className="font-semibold" to={state?.back?.startsWith('/jobs?')?state.back:'/jobs'}>← Back to jobs</Link>
    {!job?<LoadState result={result}/>:<article className="panel mt-6 space-y-5">
      <Company job={job}/><SaveButton id={job.id}/><span className="badge Connected">{job.availability}</span>
      <h1>{job.title}</h1><p>{job.location} · {jobTypes[job.jobType]}</p>
      <p className="text-xl font-bold text-teal-800">{salary(job)}</p>
      <p>Posted {date.format(new Date(job.postedAt))} · Deadline {date.format(new Date(job.deadlineDate))} (Pakistan Standard Time)</p>
      <h2>About this role</h2><p className="whitespace-pre-wrap leading-7">{job.description}</p>
      <h2>Required skills</h2><ul className="flex flex-wrap gap-2">{job.requiredSkills.map((skill,i)=><li key={i} className="chip">{skill}</li>)}</ul>
      {(!user || user.role==='Candidate') && <Link className="action" to={'/candidate/apply/'+job.id}>{user?'Apply now':'Sign in to apply'}</Link>}
    </article>}
  </div>
}
