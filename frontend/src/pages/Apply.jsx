import {useState} from 'react'
import {Link,useParams} from 'react-router'
import {useAuthentication} from '../hooks/useAuthentication'
import {useJobDiscovery} from '../hooks/useJobDiscovery'
import {gaps} from '../hooks/useProfiles'
import {submitApplication,mine} from '../services/applications'

export function Apply() {
  const {id}=useParams()
  const {api}=useAuthentication()
  const job=useJobDiscovery('/jobs/'+id)
  const profile=useJobDiscovery('/candidate/profile')
  const [alternate,setAlternate]=useState(false)
  const [error,setError]=useState('')
  const [busy,setBusy]=useState(false)
  const [receipt,setReceipt]=useState(null)
  if(receipt) return <section className="panel">
    <h1>Application submitted</h1><p role="status">{receipt.title} · {receipt.status}</p>
    <Link className="refresh" to={mine}>View my applications</Link></section>
  if(job.error||profile.error) return <div className="panel"><p role="alert">{job.error||profile.error}</p>
    <button className="refresh" onClick={()=>{job.retry();profile.retry()}}>Retry</button></div>
  if(!job.data||!profile.data) return <p role="status">Checking job and profile…</p>
  const missing=gaps(profile.data,true)
  if(missing.length) return <section className="panel"><h1>Complete your profile</h1>
    <p>Add {missing.join(', ')} before applying.</p><Link className="refresh" to="/candidate/profile">Edit profile</Link></section>

  async function submit(event) {
    event.preventDefault()
    const form=new FormData(event.currentTarget)
    const letter=form.get('coverLetter')
    const file=alternate?form.get('resume'):null
    if(!letter.trim()) return setError('Write a cover letter.')
    if(file && (file.size>5000000 || !file.size || !/\.pdf$/i.test(file.name))) return setError('Choose a PDF up to 5 MB.')
    setBusy(true)
    setError('')
    try {
      const {data}=await submitApplication(api,id,letter,file)
      setReceipt(data)
    } catch(e) {
      setError(e.problem?.title||'Submission could not be confirmed. Check your history before retrying.')
    } finally {setBusy(false)}
  }

  return <form className="panel board-form" onSubmit={submit}>
    <h1>Apply for {job.data.title}</h1><p>{job.data.companyName}</p>
    <label>Cover letter<textarea name="coverLetter" rows="8" required/></label>
    <fieldset className="grid gap-3 min-w-0"><legend className="mb-2">Resume</legend>
      <label><input type="radio" name="choice" checked={!alternate} onChange={()=>setAlternate(false)}/> Use my profile resume</label>
      <label><input type="radio" name="choice" checked={alternate} onChange={()=>setAlternate(true)}/> Use another PDF</label>
      {alternate && <label>Application PDF up to 5 MB<input type="file" accept=".pdf" name="resume" required/></label>}
    </fieldset>
    <p>The employer receives a private copy. Later profile changes leave that copy unchanged.</p>
    {error && <div role="alert">{error} <Link to={mine}>Check my applications</Link></div>}
    <button className="refresh" disabled={busy}>{busy?'Submitting…':'Submit application'}</button>
  </form>
}
