import {SnapshotDownload} from '../components/SnapshotDownload'
import {useState} from 'react'
import {Link} from 'react-router'
import {useApplications} from '../hooks/useApplications'
import {mine,withdraw} from '../services/applications'
import {HistoryRow,ApplicationPage,ConfirmAction} from '../components/ApplicationItems'

export function MyApplications() {
  const [page,setPage]=useState(1)
  const result=useApplications(mine,page)
  const [selected,select]=useState(null)
  const [busy,setBusy]=useState(false)
  const [error,setError]=useState('')
  async function confirm() {
    setBusy(true)
    setError('')
    try {await withdraw(result.api,selected)}
    catch(e) {setError(e.problem?.title||'Withdrawal could not be confirmed. Review the updated status.')}
    finally {setBusy(false);select(null);result.reload()}
  }
  return <>
    <h1 className="text-4xl">My applications</h1>
    <Link className="underline" to="/jobs">Browse open jobs</Link>
    {error && <p role="alert">{error}</p>}
    <ApplicationPage result={result} setPage={setPage}>
      {result.data?.items.map(item=><HistoryRow key={item.id||item.historyRef} item={item}>
        <div className="flex flex-wrap gap-4 items-center font-semibold">
          <SnapshotDownload id={item.id}/>
          {item.availability==='Open' && <Link className="underline" to={'/jobs/'+item.jobId}>View job and company</Link>}
          {!item.readOnly && item.status==='Pending' && <button className="cursor-pointer text-red-800" onClick={()=>select(item)}>Withdraw</button>}
        </div>
      </HistoryRow>)}
    </ApplicationPage>
    {selected && <ConfirmAction title={'Withdraw from '+selected.title+'?'} action="Confirm withdrawal"
      message="Withdrawal is final. You cannot apply for this job again." busy={busy} cancel={()=>select(null)} confirm={confirm}/>}
  </>
}
