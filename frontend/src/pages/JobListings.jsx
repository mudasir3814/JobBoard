import {useSearchParams} from 'react-router'
import {Search} from 'lucide-react'
import {useJobDiscovery} from '../hooks/useJobDiscovery'
import {parameters} from '../services/jobDiscovery'
import {JobCard,LoadState} from '../components/JobCard'
import {SearchPanel} from '../components/SearchPanel'

const names={categoryId:'Category',location:'Location',jobType:'Type',minSalary:'Min PKR',maxSalary:'Max PKR',postedFrom:'From',postedTo:'Through'}

export function JobListings() {
  const [params,setParams]=useSearchParams()
  const values=Object.fromEntries(params)
  const result=useJobDiscovery('/jobs',params.toString())
  const {data}=result
  function update(changes) {
    setParams(parameters({...values,page:null,...changes}))
  }
  function clear() {setParams(parameters({q:values.q}))}
  return <>
    <div className="section-line mt-8"><h1>Browse jobs</h1></div>
    <form className="quick-search mb-6" key={values.q} onSubmit={e=>{
      e.preventDefault()
      update({q:new FormData(e.currentTarget).get('q')})
    }}>
      <label><Search/><input name="q" aria-label="Keywords" defaultValue={values.q} placeholder="Job title, company or keyword"/></label>
      <button className="action">Search</button>
    </form>
    <div className="listing-layout">
      <SearchPanel values={values} update={update}/>
      <section className="min-w-0">
        <div className="flex flex-wrap items-center gap-4 mb-4">
          <strong aria-live="polite" data-total={data?.total}>{data && data.total+' jobs'}</strong>
          <button className="underline text-teal-800" onClick={clear}>Clear filters</button>
          <label className="ml-auto">Sort by <select value={values.sort||'newest'} onChange={e=>update({sort:e.target.value})}>
            <option value="newest">Newest first</option><option value="salary">Highest salary</option>
            <option value="deadline">Nearest deadline</option>
          </select></label>
        </div>
        <div className="flex gap-2 flex-wrap mb-3">{Object.entries(names).map(([key,name])=>values[key] &&
          <button className="chip" key={key} onClick={()=>update({[key]:null})}>
            {name}{key==='categoryId'?' selected':' · '+values[key]} ×</button>)}</div>
        {!data?<LoadState result={result}/>:!data.total?<div className="panel">
          <h2>No matching jobs</h2><p>Try another keyword or clear your filters.</p>
          <button className="refresh" onClick={()=>setParams({})}>Reset search</button></div>:<>
          <div className="card-grid">{data.items.map(job=><JobCard key={job.id} job={job}/>)}</div>
          <nav aria-label="Results pages" className="flex flex-wrap justify-between gap-2 items-center mt-6">
            <button className="chip" disabled={data.page===1} onClick={()=>update({page:data.page-1})}>Previous</button>
            <span>Page {data.page} of {Math.ceil(data.total/data.pageSize)}</span>
            <button className="chip" disabled={data.page*data.pageSize>=data.total} onClick={()=>update({page:data.page+1})}>Next</button>
          </nav>
        </>}
      </section>
    </div>
  </>
}
