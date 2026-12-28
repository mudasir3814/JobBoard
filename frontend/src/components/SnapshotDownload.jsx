import {useEffect,useRef,useState} from 'react'
import {Download} from 'lucide-react'
import {useAuthentication} from '../hooks/useAuthentication'
import {downloadSnapshot} from '../services/applicantReview'

export function SnapshotDownload({id}) {
  const {api}=useAuthentication()
  const [busy,setBusy]=useState(false)
  const [error,setError]=useState(false)
  const request=useRef(null)
  useEffect(()=>()=>request.current?.abort(),[id])
  async function download() {
    setBusy(true)
    setError(false)
    request.current=new AbortController()
    try {await downloadSnapshot(api,id,request.current.signal)}
    catch {setError(true)}
    finally {setBusy(false)}
  }
  return <>
    <button className="inline-flex items-center gap-2 cursor-pointer text-teal-800 font-semibold"
      disabled={busy} onClick={download}><Download size={18}/>{busy?'Downloading…':'Download submitted resume'}</button>
    {error && <p role="alert">Resume unavailable. Refresh the record or retry.</p>}
  </>
}
