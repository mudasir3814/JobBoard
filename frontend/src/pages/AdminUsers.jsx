import {Link} from 'react-router'
import {useModeration} from '../hooks/useModeration'
import {accounts} from '../services/moderation'
import {ApplicationPage,ConfirmAction} from '../components/ApplicationItems'

export function AdminDashboard() {
  return <section className="panel space-y-5"><h1>Administrator workspace</h1>
    <nav className="flex flex-wrap gap-4"><Link className="refresh" to="/admin/users">Manage accounts</Link>
      <Link className="chip" to="/admin/jobs">Inspect postings</Link></nav>
  </section>
}

export function ModerationList({path,title,children}) {
  const {result,setPage,choice,choose,notice,busy,confirm}=useModeration(path)
  return <>
    <h1>{title}</h1>
    {notice && <p role="status">{notice}</p>}
    <ApplicationPage result={result} setPage={setPage} label={title}>
      {result.data?.items && children(result.data.items,choose)}
    </ApplicationPage>
    {choice && <ConfirmAction title={choice.action+' '+choice.label+'?'} action="Confirm"
      message={choice.message} busy={busy} cancel={()=>choose(null)} confirm={confirm}/>}
  </>
}

export function AdminUsers() {
  return <ModerationList path={accounts} title="Accounts">{(items,choose)=>
    <div className="panel overflow-x-auto"><table className="w-full text-left">
      <thead><tr><th>Account</th><th>State</th><th>Actions</th></tr></thead>
      <tbody>{items.map(({id,email,role,state})=><tr key={id} className="border-t border-slate-200">
        <td className="py-4 pr-2 break-all">{email}<br/>{role}</td><td className="pr-3">{state}</td>
        <td>{role==='Administrator'?'Protected':<div className="flex flex-wrap gap-2">
          <button className="chip" onClick={()=>choose({id,label:email,action:state==='Active'?'Suspend':'Reinstate',
            message:state==='Active'?'Access stops immediately. Active postings will be hidden.':'A new sign-in will be required. Eligible jobs will reopen.'})}>
            {state==='Active'?'Suspend':'Reinstate'}</button>
          <button className="chip text-red-800" onClick={()=>choose({id,label:email,action:'Delete',
            message:'This permanently removes personal information, private files and postings. Only anonymous history remains.'})}>Delete</button>
        </div>}</td>
      </tr>)}</tbody>
    </table></div>}
  </ModerationList>
}
