import {useEffect,useRef,useState} from 'react'
import {Link,useNavigate,useParams} from 'react-router'
import {useAuthentication} from '../hooks/useAuthentication'
import {fetchProfile} from '../services/profiles'
import {categories,getJob,jobTypes,saveJob,today} from '../services/jobManagement'

const labels = {title:'Job title',description:'Description',categoryId:'Category',location:'Location',
  jobType:'Job type',minSalary:'Minimum salary',maxSalary:'Maximum salary',
  requiredSkills:'Required skills',deadlineDate:'Application deadline'}
const blank = {jobType:'full-time'}
function fields(job) {
  if(!job) return blank
  return Object.fromEntries(Object.keys(labels).map(key=>[key,
    key==='requiredSkills'?job[key].join(', '):job[key]]))
}

export function JobEditor() {
  const {api} = useAuthentication()
  const {id} = useParams()
  const navigate = useNavigate()
  const [state,setState] = useState({})
  const [attempt,retry] = useState(0)
  const [draft,setDraft] = useState(blank)
  const [busy,setBusy] = useState(false)
  const [error,setError] = useState('')
  const [errors,setErrors] = useState({})
  const [conflict,setConflict] = useState(false)
  const alert = useRef(null)
  useEffect(()=>{if(error && !Object.keys(errors).length) alert.current?.focus()},[error,errors])
  useEffect(()=>{
    let live=true
    setState({})
    Promise.all([fetchProfile(api,false),categories(api),id?getJob(api,id):null])
      .then(([company,catalog,result])=>{
        if(!live) return
        setState({company,catalog:catalog.data,job:result?.data})
        setDraft(fields(result?.data))
      }).catch(()=>{if(live) setState({failed:true})})
    return ()=>{live=false}
  },[api,id,attempt])
  const {company,catalog,job} = state
  if(state.failed) return <div className="panel"><p role="alert">Unable to load the editor. This posting may be unavailable.</p>
    <button className="refresh" onClick={()=>retry(n=>n+1)}>Retry</button></div>
  if(!company) return <p role="status">Loading editor…</p>
  if(!company.name || !company.location || !company.description)
    return <section className="panel"><h1>Complete your company profile</h1>
      <p>Add a company name, description and location before publishing.</p>
      <Link className="refresh" to="/employer/company">Edit company profile</Link></section>
  if(job && job.availability!=='Open') return <p role="alert">This job is no longer open. <Link to="/employer/jobs">Manage jobs</Link></p>
  if(!catalog.length) return <p role="alert">No categories available. Contact support before publishing.</p>

  async function submit(event) {
    event.preventDefault()
    const terms = {...draft,minSalary:Number(draft.minSalary),maxSalary:Number(draft.maxSalary),
      requiredSkills:draft.requiredSkills.split(',').map(s=>s.trim())}
    const issues = {}
    if(terms.minSalary>terms.maxSalary) issues.maxSalary=['Maximum salary must be at least the minimum.']
    if(terms.requiredSkills.some(s=>!s)) issues.requiredSkills=['Remove empty skills.']
    for(const key of ['title','description','location']) if(!terms[key].trim()) issues[key]=['Enter a value.']
    setErrors(issues)
    if(Object.keys(issues).length) {
      setError('Review the highlighted fields.')
      event.currentTarget.elements[Object.keys(issues)[0]].focus()
      return
    }
    setBusy(true)
    setError('')
    try {
      await saveJob(api,job,terms)
      navigate('/employer/jobs',{replace:true,state:{message:id?'Job updated.':'Job published.'}})
    } catch(e) {
      if(e.requiresConfirmation && id) {
        try {
          const {data} = await getJob(api,id)
          setState({...state,job:data})
          setConflict(true)
          setError('This job changed. Compare your draft with the current posting before confirming.')
        } catch { setState({failed:true}) }
      } else {
        const fields = e.problem?.errors||{}
        setErrors(fields)
        const first = Object.keys(fields)[0]
        if(first) document.getElementById(first[0].toLowerCase()+first.slice(1))?.focus()
        setError(e.problem?.title||'Save could not be confirmed. Check Manage jobs before retrying.')
      }
    } finally { setBusy(false) }
  }

  function field(key,type='text') {
    const issues = errors[key] || errors[key[0].toUpperCase()+key.slice(1)]
    const props={name:key,id:key,value:draft[key]??'',required:true,
      'aria-invalid':!!issues,'aria-describedby':issues?key+'-error':undefined,
      onChange:e=>setDraft({...draft,[key]:e.target.value})}
    return <div className={['title','description','requiredSkills'].includes(key)?'wide':''}>
      <label htmlFor={key}>{labels[key]}</label>
      {key==='categoryId'?<select {...props}><option value="">Select category</option>
        {catalog.map(c=><option key={c.id} value={c.id}>{c.name}</option>)}</select>
        :key==='jobType'?<select {...props}>{Object.entries(jobTypes).map(([v,t])=><option key={v} value={v}>{t}</option>)}</select>
        :key==='description'?<textarea rows="5" {...props}/>
        :<input {...props} type={type} min={type==='date'?today():type==='number'?0:undefined}
          max={type==='number'?'999999999999.99':undefined} step={type==='number'?'0.01':undefined}/>}
      {issues && <p id={key+'-error'} className="text-red-800">{issues.join(' ')}</p>}
    </div>
  }
  return <form className="panel board-form listing-form" onSubmit={submit}>
    <div className="wide"><Link to="/employer/jobs">← Manage jobs</Link>
      <h1>{id?'Edit job':'Create job'}</h1><p>{company.name} · All fields required</p></div>
    {error && <p className="wide" tabIndex={-1} ref={alert} role="alert">{error}</p>}
    {conflict && <section className="wide bg-teal-50 p-4 rounded-xl"><h2>Current posting</h2>
      {Object.entries(fields(job)).map(([key,value])=><p key={key}>{labels[key]} — {key==='categoryId'?job.categoryName:value}</p>)}
      <button type="button" className="refresh" onClick={()=>{setDraft(fields(job));setConflict(false);setError('')}}>Use current values</button>
    </section>}
    {field('title')}{field('categoryId')}{field('location')}{field('description')}
    {field('requiredSkills')}<p className="wide text-sm">Separate skills with commas.</p>
    <h2 className="wide">Monthly salary in PKR</h2>
    {field('minSalary','number')}{field('maxSalary','number')}
    {field('jobType')}{field('deadlineDate','date')}
    <p className="wide text-sm">Applications stay open through the selected date in Pakistan Standard Time (Asia/Karachi).</p>
    <button className="refresh wide" disabled={busy}>{busy?'Saving…':conflict?'Confirm changes':id?'Save changes':'Publish job'}</button>
  </form>
}
