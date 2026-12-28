const jobs = '/employer/jobs'

export const listJobs = (api,page) => api.get(jobs,{params:{page}})
export const getJob = (api,id) => api.get(jobs+'/'+id)
export const categories = api => api.get('/categories')
export const saveJob = (api,job,terms) => job
  ? api.put(jobs+'/'+job.id,terms,{itemVersion:job.version})
  : api.post(jobs,terms)
export function changeJob(api,job,action) {
  const path = jobs+'/'+job.id
  const options = {itemVersion:job.version}
  return action==='Close' ? api.post(path+'/close',null,options) : api.delete(path,options)
}

export function today() {
  return new Intl.DateTimeFormat('sv-SE',{timeZone:'Asia/Karachi'}).format(new Date())
}

export const jobTypes = {'full-time':'Full-time','part-time':'Part-time',internship:'Internship',remote:'Remote'}
