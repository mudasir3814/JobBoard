import {useState} from 'react'
import {useApplications} from './useApplications'
import {moderate} from '../services/moderation'

export function useModeration(path) {
  const [page,setPage]=useState(1)
  const result=useApplications(path,page)
  const [choice,choose]=useState(null)
  const [busy,setBusy]=useState(false)
  const [notice,setNotice]=useState('')
  async function confirm(){
    setBusy(true)
    try {
      await moderate(result.api,path,choice)
      setNotice('Change saved.')
    } catch(e) {
      setNotice(e.problem?.title||'Change failed. Review the current state and try again.')
    } finally {
      setBusy(false)
      choose(null)
      result.reload()
    }
  }
  return {result,setPage,choice,choose,notice,busy,confirm}
}
