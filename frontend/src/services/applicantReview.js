export const reviews='/employer/applications'

export function reviewList(job) {
  return job?'/employer/jobs/'+encodeURIComponent(job)+'/applications':reviews
}

export function decide(api,item,status) {
  return api.patch(reviews+'/'+item.id,{status},{itemVersion:item.version})
}

export async function downloadSnapshot(api,id,signal) {
  const {data}=await api.get('/applications/'+id+'/resume',{responseType:'blob',signal})
  if(signal.aborted) return
  const link=document.createElement('a')
  link.href=URL.createObjectURL(data)
  link.download='application-resume.pdf'
  link.click()
  URL.revokeObjectURL(link.href)
}
