import {Route} from 'react-router'
import {Applicants} from '../pages/Applicants'
import {ApplicantDetails} from '../pages/ApplicantDetails'

export const reviewRoutes=<>
  <Route path="applicants" element={<Applicants/>}/>
  <Route path="applicants/:id" element={<ApplicantDetails/>}/>
</>
