import {test,expect,vi} from 'vitest'
import {render,screen,fireEvent} from '@testing-library/react'
import {MemoryRouter} from 'react-router'
import {Auth} from '../src/hooks/useAuthentication'
import {Apply} from '../src/pages/Apply'
import {MyApplications} from '../src/pages/MyApplications'

export function mount(element,api) {
  render(<MemoryRouter><Auth.Provider value={{api}}>{element}</Auth.Provider></MemoryRouter>)
}

test('interrupted submission links to history and retains letter',async()=>{
  const api={get:async()=>({data:{title:'Artist',skills:['Art'],fullName:'Fixture',headline:'Design',hasResume:true}}),
    post:vi.fn().mockRejectedValue(Error())}
  mount(<Apply/>,api)
  const field=await screen.findByLabelText('Cover letter')
  fireEvent.change(field,{target:{value:'Sample'}})
  fireEvent.click(screen.getByText('Submit application'))
  expect(await screen.findByRole('alert')).toBeTruthy()
  expect(field.value).toBe('Sample')
  expect(screen.getByText('Check my applications').getAttribute('href')).toBe('/candidate/applications')
})

test('history retries and protects anonymous entries',async()=>{
  const api={get:vi.fn().mockRejectedValueOnce(Error()).mockResolvedValue({data:{items:[
    {historyRef:'ref',applicationDate:'2026-12-22',status:'Pending'}],total:1,page:1,pageSize:12}})}
  mount(<MyApplications/>,api)
  fireEvent.click(await screen.findByText('Retry'))
  expect(await screen.findByText(/ref/)).toBeTruthy()
  expect(screen.queryByText('Withdraw')).toBeNull()
})
