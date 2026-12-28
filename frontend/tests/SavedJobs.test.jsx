import {render,screen,fireEvent} from '@testing-library/react'
import {MemoryRouter} from 'react-router'
import {test,expect,vi} from 'vitest'
import {useAuthentication} from '../src/hooks/useAuthentication'
vi.mock('../src/hooks/useAuthentication')
import {SavedJobs} from '../src/pages/SavedJobs'
import {SaveButton} from '../src/components/SaveButton'
test('retry, unavailable removal and empty state',async()=>{
  const api={get:vi.fn().mockRejectedValueOnce({}).mockResolvedValueOnce({data:{total:1,items:[{jobId:'one',availability:'Unavailable'}]}})
    .mockResolvedValue({data:{total:0,items:[]}}),delete:vi.fn().mockResolvedValue({})}
  useAuthentication.mockReturnValue({api,user:{role:'Candidate'}})
  render(<MemoryRouter><SavedJobs/></MemoryRouter>)
  fireEvent.click(await screen.findByText('Retry'))
  expect(await screen.findByText('Unavailable')).toBeTruthy()
  fireEvent.click(screen.getByText('Remove'))
  expect(await screen.findByText('No saved jobs yet.')).toBeTruthy()
  expect(api.delete).toHaveBeenCalledWith('/candidate/saved/one')
})
test('save controls are private and retry safely',async()=>{
  const api={put:vi.fn().mockRejectedValueOnce({}).mockResolvedValue({})}
  useAuthentication.mockReturnValue({api,user:{role:'Employer'}})
  const view=render(<SaveButton id="one"/>)
  expect(screen.queryByText('Save job')).toBeNull()
  useAuthentication.mockReturnValue({api,user:{role:'Candidate'}})
  view.rerender(<SaveButton id="one"/>)
  fireEvent.click(screen.getByText('Save job'))
  await screen.findByRole('alert')
  fireEvent.click(screen.getByText('Save job'))
  expect(await screen.findByText('Saved')).toBeTruthy()
})
