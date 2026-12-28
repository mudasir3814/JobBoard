export const mine='/candidate/applications'

export function submitApplication(api,id,letter,resume) {
  const form=new FormData()
  form.append('coverLetter',letter.trim())
  if(resume) form.append('resume',resume)
  return api.post('/jobs/'+id+'/applications',form)
}

export function withdraw(api,item) {
  return api.post(mine+'/'+item.id+'/withdraw',null,{itemVersion:item.version})
}
