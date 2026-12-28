import { expect, test, vi } from 'vitest'
import { render, screen, fireEvent } from '@testing-library/react'
import { Auth } from '../src/hooks/useAuthentication'
import { CandidateProfile } from '../src/pages/CandidateProfile'
import { CompanyProfile } from '../src/pages/CompanyProfile'

test.each([[CandidateProfile,'Full name'],[CompanyProfile,'Company name']])('recovers from a failed load for %s', async (Page,label)=>{
  const get = vi.fn().mockRejectedValueOnce(new Error()).mockResolvedValue({data:{skills:[],version:'1'}})
  render(<Auth.Provider value={{api:{get}}}><Page/></Auth.Provider>)
  expect(await screen.findByRole('alert')).toBeTruthy()
  fireEvent.click(screen.getByText('Retry'))
  expect(await screen.findByLabelText(label)).toBeTruthy()
  expect(screen.getByText(/MB/)).toBeTruthy()
})

test('stale profile retains edits and requires confirmation',async()=>{
  const get = vi.fn().mockResolvedValueOnce({data:{version:'1',fullName:'Earlier'}})
    .mockResolvedValue({data:{version:'2',fullName:'Current'}})
  const put = vi.fn().mockRejectedValueOnce({requiresConfirmation:true})
    .mockResolvedValue({data:{version:'3',fullName:'Draft'}})
  render(<Auth.Provider value={{api:{get,put}}}><CandidateProfile/></Auth.Provider>)
  const input = await screen.findByLabelText('Full name')
  fireEvent.change(input,{target:{value:'Draft'}})
  fireEvent.click(screen.getByText('Save profile'))
  expect(await screen.findByText(/Full name — Current/)).toBeTruthy()
  expect(input.value).toBe('Draft')
  expect(put).toHaveBeenCalledTimes(1)
  fireEvent.click(screen.getByText('Confirm changes'))
  expect(await screen.findByText('Profile saved.')).toBeTruthy()
  expect(put.mock.calls[1][2].itemVersion).toBe('2')
})
