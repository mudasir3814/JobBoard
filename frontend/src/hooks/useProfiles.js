import { useState, useEffect, useCallback } from 'react'
import { useAuthentication } from './useAuthentication'
import { fetchProfile, saveProfile, downloadResume } from '../services/profiles'

export function gaps(data,candidate) {
  const fields = candidate ? {fullName:'full name',headline:'headline',skills:'skills',hasResume:'resume'}
    : {name:'company name',description:'description',location:'location'}
  return Object.entries(fields).filter(([key])=>key==='skills'?!data.skills?.length:!data[key]).map(([,label])=>label)
}

export function useProfiles(candidate) {
  const {api} = useAuthentication()
  const [data,setData] = useState(null)
  const [draft,setDraft] = useState({})
  const [busy,setBusy] = useState(false)
  const [error,setError] = useState('')
  const [message,setMessage] = useState('')
  const [conflict,setConflict] = useState(false)
  const [controller] = useState(()=>new AbortController())
  useEffect(()=>()=>controller.abort(),[controller])

  function accept(next) {
    setData(next)
    setDraft({...next,skills:next.skills?.join(', ') || ''})
    setConflict(false)
  }
  const reload = useCallback(async (keep=false)=>{
    setBusy(true)
    setError('')
    try {
      const latest = await fetchProfile(api,candidate)
      if (keep) {
        setData(latest)
        setConflict(true)
        setError('The saved profile changed. Compare the latest values before saving again.')
      } else accept(latest)
    } catch (e) {
      setData(null)
      setError(e.problem?.title || 'Could not load your profile.')
    } finally { setBusy(false) }
  },[api,candidate])
  useEffect(()=>{reload()},[reload])

  async function perform(fields,file) {
    setBusy(true)
    setMessage('')
    setError('')
    try {
      if (!fields && !file) {
        await downloadResume(api,controller.signal)
        return
      }
      const next = await saveProfile(api,candidate,data.version,fields,file)
      if (file) setData(next)
      else accept(next)
      setMessage(file?'File saved.':'Profile saved.')
    } catch (e) {
      if (e.requiresConfirmation) await reload(true)
      else setError(e.problem?.title || 'Unable to complete the request. Please retry.')
    } finally { setBusy(false) }
  }
  return {api,data,draft,setDraft,busy,error,message,conflict,accept,reload,perform}
}
