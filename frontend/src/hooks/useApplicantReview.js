import {useState} from 'react'
import {useApplications} from './useApplications'
import {decide,reviews} from '../services/applicantReview'

export function useApplicantReview(id) {
  const result=useApplications(reviews+'/'+encodeURIComponent(id),null)
  const [choice,choose]=useState(null)
  const [busy,setBusy]=useState(false)
  const [failure,setFailure]=useState('')
  async function confirm() {
    setBusy(true)
    setFailure('')
    try {await decide(result.api,result.data,choice)}
    catch(e) {
      setFailure(e.requiresConfirmation?'Application changed. Review the current status before deciding again.':
        e.problem?.title||'Decision could not be confirmed. Check the current status.')
    } finally {
      choose(null)
      setBusy(false)
      result.reload()
    }
  }
  return {...result,choice,choose,busy,failure,confirm}
}
