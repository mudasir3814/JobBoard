import {useEffect,useState} from 'react'
import {useAuthentication} from './useAuthentication'
import {discover} from '../services/jobDiscovery'

export function useJobDiscovery(path,query='') {
  const {api}=useAuthentication()
  const [revision,setRevision]=useState(0)
  const [result,setResult]=useState({})
  const key=path+'?'+query+'#'+revision
  useEffect(()=>{
    const controller=new AbortController()
    discover(api,path,query,controller.signal).then(({data})=>{
      if(!controller.signal.aborted) setResult({key,data})
    }).catch(e=>{
      if(!controller.signal.aborted) setResult({key,error:e.response?.status===404?
        'This job is no longer available.':e.problem?.title||'Unable to load jobs. Check your connection.'})
    })
    return ()=>controller.abort()
  },[api,path,query,key])
  return {...(result.key===key?result:{}),retry:()=>setRevision(r=>r+1)}
}
