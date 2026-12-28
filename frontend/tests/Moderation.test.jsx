import {render,screen,fireEvent} from '@testing-library/react'
import {MemoryRouter} from 'react-router'
import {test,expect,vi} from 'vitest'
import {useAuthentication} from '../src/hooks/useAuthentication'
vi.mock('../src/hooks/useAuthentication')
import {AdminUsers,AdminDashboard} from '../src/pages/AdminUsers'
import {AdminJobs} from '../src/pages/AdminJobs'
test('admin navigation, retry and protected administrators',async()=>{
  const api={get:vi.fn().mockRejectedValueOnce({}).mockResolvedValue({data:{items:[
    {id:'1',email:'admin@example.invalid',role:'Administrator',state:'Active'},
    {id:'2',email:'user@example.invalid',role:'Candidate',state:'Suspended'}],total:2}})}
  useAuthentication.mockReturnValue({api})
  render(<MemoryRouter><AdminDashboard/><AdminUsers/></MemoryRouter>)
  fireEvent.click(await screen.findByText('Retry'))
  expect(await screen.findByText('Reinstate')).toBeTruthy()
  expect(screen.getAllByText('Delete')).toHaveLength(1)
})
test('moderator can inspect a job',async()=>{
  useAuthentication.mockReturnValue({api:{get:async()=>({data:{items:[{id:'1',title:'Designer',availability:'Closed'}],total:1}})}})
  render(<MemoryRouter><AdminJobs/></MemoryRouter>)
  expect(await screen.findByText('Designer')).toBeTruthy()
})
