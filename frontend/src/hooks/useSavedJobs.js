import {useState} from 'react'
import {useApplications} from './useApplications'
import {savedPath,removeJob} from '../services/savedJobs'

export function useSavedJobs(){
  const [page,setPage]=useState(1)
  const result=useApplications(savedPath,page)
  const [busy,setBusy]=useState(null)
  const [error,setError]=useState('')
  async function remove(id){
    setBusy(id)
    setError('')
    try {
      await removeJob(result.api,id)
      result.reload()
    } catch(e) {
      setError(e.problem?.title||'Unable to remove this saved job. Please retry.')
      if(e.response?.status===404) result.reload()
    } finally {
      setBusy(null)
    }
  }
  return {result,setPage,busy,error,remove}
}
