import {Link,useLocation,useParams} from 'react-router'
import {useApplicantReview} from '../hooks/useApplicantReview'
import {ConfirmAction,HistoryRow} from '../components/ApplicationItems'
import {SnapshotDownload} from '../components/SnapshotDownload'

const actions={Pending:'Return to pending',Shortlisted:'Shortlist',Hired:'Hire',Rejected:'Reject'}

export function ApplicantDetails() {
  const {id}=useParams()
  const {state}=useLocation()
  const {data,error,reload,choice,choose,busy,failure,confirm}=useApplicantReview(id)
  if(error) return <section className="panel"><p role="alert">{error}</p><button className="refresh" onClick={reload}>Retry</button>
    <Link className="ml-4 underline" to="/employer/applicants">All applications</Link></section>
  if(!data) return <p role="status">Loading applicant…</p>
  const candidate=data.candidate
  const eligible=!data.readOnly && ['Pending','Shortlisted'].includes(data.status)
  return <>
    <Link className="underline" to={'/employer/applicants?'+(state?.back||'')}>Back to applicants</Link>
    <h1 className="text-4xl wrap-anywhere">{candidate?.fullName||'Applicant'}</h1>
    {failure && <p role="alert">{failure}</p>}
    <HistoryRow item={data}>
      {candidate && <>
        <p className="text-xl text-teal-800">{candidate.headline}</p>
        <ul className="flex gap-2 flex-wrap">{candidate.skills.map((skill,i)=><li className="chip" key={i}>{skill}</li>)}</ul>
        {candidate.education && <p className="whitespace-pre-wrap">Education · {candidate.education}</p>}
        {candidate.experience && <p className="whitespace-pre-wrap">Experience · {candidate.experience}</p>}
      </>}
      <h2>Cover letter</h2><p className="whitespace-pre-wrap">{data.coverLetter}</p>
      {data.resumeAvailable && <SnapshotDownload id={data.id}/>}
    </HistoryRow>
    {eligible && <section className="panel"><h2>Update status</h2>
      <div className="flex flex-wrap gap-3">{Object.entries(actions).filter(([value])=>value!==data.status)
        .map(([value,label])=><button className="refresh" key={value} onClick={()=>choose(value)}>{label}</button>)}</div>
    </section>}
    {choice && <ConfirmAction title={'Change status to '+choice+'?'}
      message={['Rejected','Hired'].includes(choice)?'This decision is final.':'The candidate will see the updated status.'}
      action="Confirm decision" cancel={()=>choose(null)} busy={busy} confirm={confirm}/>}
  </>
}
