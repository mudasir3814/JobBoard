import {useEffect,useState} from 'react'
import {useAuthentication} from './useAuthentication'

export function useApplications(path,page=1) {
  const {api}=useAuthentication()
  const [result,setResult]=useState({})
  const [revision,setRevision]=useState(0)
  const key=path+'?'+page+'#'+revision
  useEffect(()=>{
    const controller=new AbortController()
    api.get(path,{params:page?{page}:undefined,signal:controller.signal}).then(({data})=>{
      if(!controller.signal.aborted)setResult({key,data})
    }).catch(e=>{
      if(!controller.signal.aborted)setResult({key,error:e.problem?.title||'Unable to load this list. Please retry.'})
    })
    return ()=>controller.abort()
  },[api,key,path,page])
  return {...(result.key===key?result:{}),api,reload:()=>setRevision(r=>r+1)}
}
