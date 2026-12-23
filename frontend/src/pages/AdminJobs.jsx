import {ModerationList} from './AdminUsers'
import {postings} from '../services/moderation'
import {salary} from '../services/jobDiscovery'

export function AdminJobs() {
  return <ModerationList path={postings} title="Job moderation">{(items,choose)=>items.map(job=>
    <article className="panel space-y-3 break-words" key={job.id}>
      <span className="badge">{job.availability}</span><h2>{job.title}</h2>
      <p>{job.companyName} · {job.location}</p><p>Owner {job.employerId}</p>
      <p>{job.categoryName} · {job.jobType} · {salary(job)} · Deadline {job.deadlineDate}</p>
      <p className="whitespace-pre-wrap">{job.description}</p><p>{job.requiredSkills?.join(', ')}</p>
      <button className="chip" onClick={()=>choose({id:job.id,label:job.title,action:'Remove',
        message:'This permanently removes the listing. Existing applications become read-only.'})}>Remove</button>
    </article>)}
  </ModerationList>
}
