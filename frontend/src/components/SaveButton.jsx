import {useState} from 'react'
import {Bookmark,BookmarkCheck} from 'lucide-react'
import {useAuthentication} from '../hooks/useAuthentication'
import {saveJob} from '../services/savedJobs'

export function SaveButton({id}){
  const {user,api}=useAuthentication()
  const [state,setState]=useState({})
  if(user?.role!=='Candidate')return null
  const key=user.id+'/'+id
  const {busy,saved,error}=state.key===key?state:{}
  async function save(){
    setState({key,busy:true})
    try {
      await saveJob(api,id)
      setState({key,saved:true})
    } catch(e) {
      setState({key,error:e.problem?.title||'Could not save this job. Try again.'})
    }
  }
  return <div className="relative z-10 mt-3 w-fit">
    <button type="button" className="chip inline-flex gap-2 items-center" disabled={busy||saved} onClick={save}>
      {saved?<BookmarkCheck size={17}/>:<Bookmark size={17}/>}{busy?'Saving…':saved?'Saved':'Save job'}
    </button>
    {error && <p role="alert">{error}</p>}
  </div>
}
