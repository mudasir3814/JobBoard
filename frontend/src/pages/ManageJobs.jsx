import {useEffect,useRef,useState} from 'react'
import {Link,useLocation} from 'react-router'
import {CalendarDays,Users,Plus} from 'lucide-react'
import {useJobManagement} from '../hooks/useJobManagement'
import {changeJob,jobTypes} from '../services/jobManagement'

const currency = new Intl.NumberFormat('en-PK')
const date = new Intl.DateTimeFormat('en-GB',{dateStyle:'medium',timeZone:'Asia/Karachi'})

function ConfirmJob({job,action,cancel,confirm,busy}) {
  const ref=useRef(null)
  useEffect(()=>{
    const dialog=ref.current
    dialog.showModal()
    return ()=>dialog.close()
  },[])
  return <dialog className="panel job-dialog" ref={ref} aria-labelledby="question"
    onCancel={e=>{e.preventDefault();if(!busy)cancel()}}>
    <h2 id="question">{action} {job.title}?</h2>
    <p className="my-4">{action==='Close'?'New applications will stop. The posting will stay in Manage jobs.':
      'The posting will leave Manage jobs. Existing application history will become read-only.'}</p>
    <button autoFocus className="cursor-pointer mr-6" disabled={busy} onClick={cancel}>Cancel</button>
    <button className="refresh" disabled={busy} onClick={confirm}>{busy?'Working…':action+' job'}</button>
  </dialog>
}

export function ManageJobs() {
  const {data,error,api,reload,setPage}=useJobManagement()
  const [pending,setPending]=useState(null)
  const [busy,setBusy]=useState(false)
  const location=useLocation()
  const [notice,setNotice]=useState(location.state?.message)
  const [failure,setFailure]=useState('')
  async function confirm() {
    setBusy(true)
    setNotice('')
    setFailure('')
    try {
      await changeJob(api,pending.job,pending.action)
      setNotice(pending.action==='Close'?'Job closed.':'Job deleted.')
    } catch(e) {
      setFailure(e.requiresConfirmation?'Posting changed. Review the refreshed list and confirm again.':
        e.problem?.title||'Action could not be confirmed. Check the list before retrying.')
    } finally {
      setPending(null)
      setBusy(false)
      reload()
    }
  }
  return <>
    <header className="flex items-center flex-wrap justify-between gap-3">
      <h1 className="text-4xl">Manage jobs</h1>
      <Link className="refresh mt-0" to="/employer/jobs/new"><Plus size={18}/>Create job</Link>
    </header>
    {failure && <p role="alert">{failure}</p>}
    {notice && <p role="status" className="Connected rounded-lg p-3">{notice}</p>}
    {error?<div className="panel"><p role="alert">Unable to load postings.</p><button className="refresh" onClick={reload}>Retry</button></div>
      : !data?<p role="status">Loading postings…</p>
      : !data.total?<section className="panel"><h2>No jobs yet</h2><p>Create a job to start your list.</p></section>
      : <>
        <p>{data.total} postings · Dates in Pakistan Standard Time</p>
        {data.items.map(job=><article key={job.id} className="panel posting">
          <div className="flex flex-wrap justify-between items-start gap-2">
            <div><p className="text-sm text-teal-800 font-semibold">{job.categoryName} · {jobTypes[job.jobType]}</p>
              <h2 className="text-2xl block my-1">{job.title}</h2></div>
            <span className={'badge '+(job.availability==='Open'?'Connected':'')}>{job.availability}</span>
          </div>
          <p>{job.location} · PKR {currency.format(job.minSalary)} – {currency.format(job.maxSalary)} / month</p>
          <div className="flex flex-wrap gap-4 py-4 text-sm">
            <Link className="underline" to={'/employer/applicants?jobId='+job.id}><span><Users/>{job.applicantCount} {job.applicantCount===1?'applicant':'applicants'}</span></Link>
            <span><CalendarDays/>Deadline {date.format(new Date(job.deadlineDate))}</span>
            <span>Posted {date.format(new Date(job.postedAt))}</span>
          </div>
          <details><summary className="cursor-pointer">Job details</summary>
            <p className="whitespace-pre-wrap my-3">{job.description}</p><p>Skills · {job.requiredSkills.join(', ')}</p></details>
          <div className="mt-5 pt-4 border-t border-slate-200 flex gap-6 font-semibold">
            {job.availability==='Open' && <><Link to={job.id+'/edit'}>Edit</Link>
              <button onClick={()=>setPending({job,action:'Close'})}>Close</button></>}
            <button className="text-red-800 ml-auto" onClick={()=>setPending({job,action:'Delete'})}>Delete</button>
          </div>
        </article>)}
        {data.total>data.pageSize && <nav aria-label="Posting pages" className="flex justify-between">
          <button disabled={data.page===1} onClick={()=>setPage(data.page-1)}>Previous</button>
          <span>Page {data.page}</span>
          <button disabled={data.page*data.pageSize>=data.total} onClick={()=>setPage(data.page+1)}>Next</button>
        </nav>}
      </>}
    {pending && <ConfirmJob {...pending} busy={busy} cancel={()=>setPending(null)} confirm={confirm}/>}
  </>
}
