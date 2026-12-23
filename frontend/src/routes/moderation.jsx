import {Route} from 'react-router'
import {AdminUsers} from '../pages/AdminUsers'
import {AdminJobs} from '../pages/AdminJobs'
export const moderationRoutes=<>
  <Route path="users" element={<AdminUsers/>}/>
  <Route path="jobs" element={<AdminJobs/>}/>
</>
