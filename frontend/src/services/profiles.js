export const path = candidate => candidate ? '/candidate/profile' : '/employer/company'
export async function fetchProfile(api,candidate) {
  try { return (await api.get(path(candidate))).data }
  catch (e) {
    if (!candidate && e.response?.status === 404) return {}
    throw e
  }
}

export async function saveProfile(api,candidate,version,fields,file) {
  let url = path(candidate)
  let body = fields
  if (file) {
    url += candidate ? '/resume' : '/logo'
    body = new FormData()
    body.append('file',file)
  }
  return (await api.put(url,body,{itemVersion:version})).data
}

export async function downloadResume(api,signal) {
  const {data} = await api.get('/candidate/profile/resume',{responseType:'blob',signal})
  if (signal.aborted) return
  const link = document.createElement('a')
  link.href = URL.createObjectURL(data)
  link.download = 'resume.pdf'
  link.click()
  URL.revokeObjectURL(link.href)
}
