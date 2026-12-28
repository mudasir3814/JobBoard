import {useRef} from 'react'
import {SlidersHorizontal,X} from 'lucide-react'
import {jobTypes} from '../services/jobManagement'
import {useJobDiscovery} from '../hooks/useJobDiscovery'
import {LoadState} from './JobCard'

export function SearchPanel({values,update}) {
  const catalog=useJobDiscovery('/categories')
  const panel=useRef(null)
  const trigger=useRef(null)
  function close() {
    panel.current.classList.remove('revealed')
    trigger.current.setAttribute('aria-expanded','false')
    trigger.current.focus()
  }
  function submit(e) {
    e.preventDefault()
    update(Object.fromEntries(new FormData(e.currentTarget)))
    if(panel.current.classList.contains('revealed')) close()
  }
  return <>
    <button ref={trigger} aria-controls="job-filters" aria-expanded="false" className="mobile-toggle action" onClick={()=>{
      trigger.current.setAttribute('aria-expanded','true')
      panel.current.classList.add('revealed')
      panel.current.querySelector('button').focus()
    }}><SlidersHorizontal/>Filters</button>
    <aside id="job-filters" ref={panel} className="filters panel" aria-label="Job filters" onKeyDown={e=>{
      if(!panel.current.classList.contains('revealed') || !window.matchMedia('(max-width:860px)').matches) return
      if(e.key==='Escape') close()
      if(e.key==='Tab') {
        const first=panel.current.querySelector('button')
        const last=panel.current.querySelector('form button.action')
        if((e.shiftKey && e.target===first) || (!e.shiftKey && e.target===last)) {
          e.preventDefault()
          ;(e.shiftKey?last:first).focus()
        }
      }
    }}>
      <div className="flex items-center justify-between"><h2><SlidersHorizontal size={18}/>Filters</h2>
        <button className="mobile-toggle" aria-label="Close filters" onClick={close}><X/></button></div>
      <form className="board-form mt-4" onSubmit={submit} key={JSON.stringify(values)}>
        <label>Location<input name="location" placeholder="City" defaultValue={values.location}/></label>
        {catalog.data?<label>Category<select name="categoryId" defaultValue={values.categoryId||''}>
          <option value="">All categories</option>{catalog.data.map(c=><option key={c.id} value={c.id}>{c.name}</option>)}
        </select></label>:<LoadState result={catalog}/>}
        <label>Job type<select name="jobType" defaultValue={values.jobType||''}>
          <option value="">All types</option>{Object.entries(jobTypes).map(([key,label])=><option key={key} value={key}>{label}</option>)}
        </select></label>
        <fieldset><legend>Monthly salary · PKR</legend><div className="grid grid-cols-2 gap-2">
          {['min','max'].map(key=><input key={key} type="number" min="0" step="0.01" max="999999999999.99"
            aria-label={key==='min'?'Minimum salary':'Maximum salary'} placeholder={key==='min'?'Min':'Max'}
            name={key+'Salary'} defaultValue={values[key+'Salary']}/>)}
        </div></fieldset>
        <label>Posted from<input type="date" name="postedFrom" defaultValue={values.postedFrom}/></label>
        <label>Posted to<input type="date" name="postedTo" defaultValue={values.postedTo}/></label>
        <button className="action">Apply filters</button>
      </form>
    </aside>
  </>
}
