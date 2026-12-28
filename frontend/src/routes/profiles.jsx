import { Link } from 'react-router'
import { CircleCheck, FileUp } from 'lucide-react'
import { useEffect, useRef, useState } from 'react'
import { editor } from '../hooks/useAuthentication'
import { gaps, useProfiles } from '../hooks/useProfiles'

function Completion({candidate,data}) {
  const missing = gaps(data,candidate)
  return <p className="my-3 text-teal-900 flex items-center gap-2">{missing.length
    ? 'To complete your profile, add ' + missing.join(', ') + '.'
    : <><CircleCheck aria-hidden="true"/>Profile complete</>}</p>
}

export function Dashboard({role}) {
  const candidate = role==='Candidate'
  const {data,error,reload} = useProfiles(candidate)
  return <section className="panel"><h1>{role} workspace</h1>
    {error ? <><p role="alert">{error}</p><button className="refresh" onClick={()=>reload()}>Retry</button></>
      : data ? <Completion data={data} candidate={candidate}/> : <p role="status">Loading profile…</p>}
    <Link className="refresh" to={editor(role)}>Edit profile</Link>
  </section>
}

export function ProfileEditor({candidate=false,fields}) {
  const {api,data,draft,setDraft,busy,error,message,conflict,accept,reload,perform} = useProfiles(candidate)
  const [file,setFile] = useState(null)
  const alert = useRef(null)
  useEffect(()=>{if (error) alert.current?.focus()},[error])
  function save(event) {
    event.preventDefault()
    const values = Object.fromEntries(new FormData(event.currentTarget))
    if (candidate) values.skills = values.skills.trim() ? values.skills.split(',').map(x=>x.trim()) : []
    perform(values)
  }
  const hasFile = candidate ? data?.hasResume : data?.logoUrl
  return <>
    <h1 className="text-4xl">{candidate?'My profile':'Company profile'}</h1>
    {error && <div role="alert" tabIndex={-1} ref={alert}>{error}
      {!data && <button className="refresh" onClick={()=>reload()}>Retry</button>}</div>}
    {message && <p role="status" className="Connected rounded-xl p-4">{message}</p>}
    {!data && !error && <p role="status">Loading profile…</p>}
    {data && <>
      {conflict && <section className="panel"><h2>Latest saved values</h2>
        {fields.map(([key,label])=><p key={key}>{label} — {String(data[key] || 'Empty')}</p>)}
        <button className="refresh" onClick={()=>accept(data)}>Use saved values</button></section>}
      <form className="panel board-form" onSubmit={save}>
        <Completion data={data} candidate={candidate}/>
        <p>{candidate?'Save a draft at any time. Separate skills with commas.':'Company name, description and location are required.'}</p>
        {fields.map(([key,label,type])=>{
          const props = {name:key,required:!candidate && key!=='website',value:draft[key]??'',
            onChange:e=>setDraft({...draft,[key]:e.target.value})}
          return <label key={key}>{label}{type==='area'?<textarea rows={3} {...props}/>:<input type={type||'text'} {...props}/>}</label>
        })}
        <button className="refresh" disabled={busy}>{busy?'Please wait…':conflict?'Confirm changes':'Save profile'}</button>
      </form>
      <section className="panel board-form">
        <h2><FileUp aria-hidden="true"/>{candidate?'Resume':'Company logo (optional)'}</h2>
        {!hasFile && <p>No file uploaded.</p>}
        {hasFile && (candidate ? <button className="underline justify-self-start cursor-pointer" disabled={busy} onClick={()=>perform()}>Download resume</button>
          : <img alt="Company logo" className="max-h-28" src={new URL(data.logoUrl,api.defaults.baseURL).href+'?v='+data.version}/>)}
        <label>{candidate?'PDF up to 5 MB':'PNG, JPG, JPEG or WebP up to 2 MB, maximum 4096 × 4096'}
          <input type="file" accept={candidate?'.pdf':'.png,.jpg,.jpeg,.webp'} disabled={busy||!data.version}
            onChange={e=>setFile(e.target.files[0])}/></label>
        {!data.version && <p>Save the company profile first.</p>}
        <button className="refresh" disabled={busy||!file||conflict} onClick={()=>perform(null,file)}>{hasFile?'Replace file':'Upload file'}</button>
      </section>
    </>}
  </>
}
