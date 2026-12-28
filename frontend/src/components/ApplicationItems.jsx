import {useEffect,useRef} from 'react'
import {date} from '../services/jobDiscovery'

export function Status({value}) {
  const tone=['Hired','Shortlisted'].includes(value)?'Connected':value==='Rejected'?'Unavailable':''
  return <span className={'badge '+tone}>{value}</span>
}

export function HistoryRow({item,children}) {
  if(item.historyRef) return <article className="panel space-y-2">
    <h2>Anonymous history</h2><p>Reference {item.historyRef}</p>
    <p>{item.applicationDate}</p><Status value={item.status}/>
  </article>
  return <article className="panel space-y-3">
    <div className="flex flex-wrap gap-3 justify-between"><h2 className="block">{item.title}</h2><Status value={item.status}/></div>
    <p>Submitted {date.format(new Date(item.submittedAt))}{item.availability && ' · '+item.availability}</p>
    {item.readOnly && <p className="font-semibold">Read-only history</p>}
    {children}
  </article>
}

export function ApplicationPage({result,setPage,children,label="applications"}) {
  const {data,error,reload}=result
  if(error) return <section className="panel"><p role="alert">{error}</p><button className="refresh" onClick={reload}>Retry</button></section>
  if(!data) return <div role="status">Loading {label}…<div aria-hidden="true" className="mt-3 h-24 rounded-xl bg-slate-200 motion-safe:animate-pulse"/></div>
  if(!data.total) return <p className="panel">No {label} yet.</p>
  return <>
    {children}
    {data.total>data.pageSize && <nav className="flex flex-wrap gap-3 justify-between" aria-label={label==="applications"?"Applications":label}>
      <button className="chip" disabled={data.page===1} onClick={()=>setPage(data.page-1)}>Previous</button>
      <span>Page {data.page}</span>
      <button className="chip" disabled={data.page*data.pageSize>=data.total} onClick={()=>setPage(data.page+1)}>Next</button>
    </nav>}
  </>
}

export function ConfirmAction({title,message,action,busy,cancel,confirm}) {
  const ref=useRef(null)
  useEffect(()=>{
    const dialog=ref.current
    dialog.showModal()
    return ()=>dialog.close()
  },[])
  return <dialog ref={ref} className="panel job-dialog" aria-labelledby="confirm-title"
    onCancel={e=>{e.preventDefault();if(!busy)cancel()}}>
    <h2 id="confirm-title">{title}</h2><p className="my-4">{message}</p>
    <button className="mr-4 cursor-pointer" autoFocus disabled={busy} onClick={cancel}>Cancel</button>
    <button className="refresh" disabled={busy} onClick={confirm}>{busy?'Saving…':action}</button>
  </dialog>
}
