import {ApplicationPage} from '../components/ApplicationItems'
import {JobCard} from '../components/JobCard'
import {useSavedJobs} from '../hooks/useSavedJobs'

export function SavedJobs(){
  const {result,setPage,busy,error,remove}=useSavedJobs()
  return <>
    <h1>Saved jobs</h1>
    {error && <p role="alert">{error}</p>}
    <ApplicationPage result={result} setPage={setPage} label="saved jobs">
      <div className="grid gap-5 lg:grid-cols-2">
        {result.data?.items?.map(({jobId,job})=><div key={jobId} className="space-y-3 min-w-0">
          {job?<JobCard job={job} saved/>:<article className="panel">
            <h2>Unavailable</h2><p>This job is no longer accepting applications.</p>
          </article>}
          <button className="chip" disabled={!!busy} onClick={()=>remove(jobId)}>
            {busy===jobId?'Removing…':'Remove'}</button>
        </div>)}
      </div>
    </ApplicationPage>
  </>
}
