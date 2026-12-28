import {test,expect,vi} from 'vitest'
import {render,screen,fireEvent} from '@testing-library/react'
import {MemoryRouter} from 'react-router'
import {Auth} from '../src/hooks/useAuthentication'
import {ApplicantDetails} from '../src/pages/ApplicantDetails'
import {Applicants} from '../src/pages/Applicants'

const row={id:'id',title:'Artist',status:'Pending',submittedAt:'2026-12-22',version:'1',
  coverLetter:'My letter',candidate:{fullName:'Graduate',skills:['Art']}}
function mount(page,api){
  render(<MemoryRouter><Auth.Provider value={{api}}>{page}</Auth.Provider></MemoryRouter>)
}
test.each(['Hired','Rejected','Withdrawn','Pending'])('no decisions on terminal or locked %s',async status=>{
  mount(<ApplicantDetails/>,{get:async()=>({data:{...row,status,readOnly:status==='Pending'}})})
  expect(await screen.findByText('My letter')).toBeTruthy()
  expect(screen.queryByText('Shortlist')).toBeNull()
})
test('anonymous rows have no review links',async()=>{
  mount(<Applicants/>,{get:async()=>({data:{total:1,items:[{historyRef:'opaque',status:'Hired',applicationDate:'2026-12-21'}]}})})
  expect(await screen.findByText(/opaque/)).toBeTruthy()
  expect(screen.queryByText('Review applicant')).toBeNull()
})
test('stale decision reloads, removes controls and never automatically retries',async()=>{
  HTMLDialogElement.prototype.showModal=function(){this.open=true}
  HTMLDialogElement.prototype.close=function(){this.open=false}
  const api={get:vi.fn().mockResolvedValueOnce({data:row}).mockResolvedValue({data:{...row,status:'Withdrawn'}}),
    patch:vi.fn().mockRejectedValue({requiresConfirmation:true})}
  mount(<ApplicantDetails/>,api)
  fireEvent.click(await screen.findByText('Shortlist'))
  fireEvent.click(screen.getByText('Confirm decision'))
  expect(await screen.findByText('Withdrawn')).toBeTruthy()
  expect(screen.getByRole('alert')).toBeTruthy()
  expect(api.patch).toHaveBeenCalledTimes(1)
})
