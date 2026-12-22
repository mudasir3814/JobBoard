import {Link,Route} from 'react-router'
import {Apply} from '../pages/Apply'
import {MyApplications} from '../pages/MyApplications'
import {useApplications} from '../hooks/useApplications'
import {mine} from '../services/applications'

export const applicationRoutes=<>
  <Route path="apply/:id" element={<Apply/>}/>
  <Route path="applications" element={<MyApplications/>}/>
</>

export function ApplicationSummary({path=mine,label='My applications'}) {
  const {data,error,reload}=useApplications(path)
  return <section className="panel"><h2>{label}</h2>
    {error?<button className="refresh" onClick={reload}>Retry application count</button>
      :data?<p className="my-3 text-xl">{data.total} applications</p>:<p role="status">Loading applications…</p>}
    <Link className="refresh" to={path===mine?mine:'/employer/applicants'}>View applications</Link>
  </section>
}
