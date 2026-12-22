import {useState,useEffect} from 'react'
import {useAuthentication} from './useAuthentication'
import {listJobs} from '../services/jobManagement'

export function useJobManagement() {
  const {api} = useAuthentication()
  const [page,setPage] = useState(1)
  const [revision,setRevision] = useState(0)
  const [result,setResult] = useState({})
  useEffect(()=>{
    let live=true
    setResult({})
    listJobs(api,page).then(({data})=>{
      if(live) setResult({data})
    }).catch(()=>{if(live) setResult({error:true})})
    return ()=>{live=false}
  },[api,page,revision])
  return {...result,api,setPage,reload:()=>setRevision(n=>n+1)}
}
