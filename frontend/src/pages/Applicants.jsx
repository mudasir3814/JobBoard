import {Link,useSearchParams} from 'react-router'
import {useApplications} from '../hooks/useApplications'
import {reviewList} from '../services/applicantReview'
import {HistoryRow,ApplicationPage} from '../components/ApplicationItems'

export function Applicants() {
  const [params,setParams]=useSearchParams()
  const job=params.get('jobId')
  const page=Number(params.get('page'))||1
  const result=useApplications(reviewList(job),page)
  function setPage(n) {
    setParams({...Object.fromEntries(params),page:n})
  }
  return <>
    <h1 className="text-4xl">Applicants</h1>
    <div className="flex gap-4 flex-wrap">
      <Link className="underline" to="/employer/jobs">Choose a posting</Link>
      {job && <Link className="underline" to="/employer/applicants">All applications</Link>}
    </div>
    {result.data && <p>{result.data.total} applications · {job?'Selected posting':'All postings, including archives'}</p>}
    <ApplicationPage result={result} setPage={setPage}>
      {result.data?.items.map(item=><HistoryRow key={item.id||item.historyRef} item={item}>
        <p className="font-semibold">{item.fullName}</p>
        <Link className="refresh" state={{back:params.toString()}} to={'/employer/applicants/'+item.id}>Review applicant</Link>
      </HistoryRow>)}
    </ApplicationPage>
  </>
}
