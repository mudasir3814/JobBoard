import { expect, test, vi } from 'vitest'
import { render, screen, fireEvent } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { Application } from '../src/routes/authentication'

test.each(['/candidate','/employer','/admin'])('protects %s', async path => {
  render(<MemoryRouter initialEntries={[path]}><Application /></MemoryRouter>)
  expect(await screen.findByRole('heading', {name:'Sign in'})).toBeTruthy()
})
test('registration offers only ordinary roles', () => {
  render(<MemoryRouter initialEntries={['/register']}><Application /></MemoryRouter>)
  expect(screen.getAllByRole('radio').map(x => x.value)).toEqual(['Candidate','Employer'])
})

const mock = vi.hoisted(()=>({get:vi.fn(),post:vi.fn()}))
vi.mock('../src/services/authentication',async original=>({
  ...await original(),sessionClient:()=>mock
}))

test.each(['Candidate','Employer','Administrator'])('handles denial, login, wrong route and sign out for %s',async role=>{
  const user = {role,id:'fixture'}
  const from = role==='Candidate'?'/employer/company':'/candidate/profile'
  mock.get.mockResolvedValue({data:user})
  mock.post.mockReset().mockRejectedValueOnce({problem:{title:'Check credentials'}})
    .mockResolvedValueOnce({data:{user,expiresAt:new Date(Date.now()+60000).toISOString()}})
    .mockResolvedValueOnce({})
  render(<MemoryRouter initialEntries={[from]}><Application/></MemoryRouter>)
  await screen.findByRole('button',{name:'Sign in'})
  fireEvent.change(screen.getByLabelText('Email'),{target:{value:'fixture@example.invalid'}})
  fireEvent.change(screen.getByLabelText('Password'),{target:{value:crypto.randomUUID()}})
  fireEvent.submit(screen.getByLabelText('Email').form)
  expect(await screen.findByText('Check credentials')).toBeTruthy()
  fireEvent.submit(screen.getByLabelText('Email').form)
  expect(mock.post).toHaveBeenCalledTimes(2)
  expect(await screen.findByText(role+' workspace')).toBeTruthy()
  expect(screen.getByRole('alert').textContent).toContain('restricted')
  fireEvent.click(screen.getByRole('button',{name:'Sign out'}))
  expect(await screen.findByRole('heading',{name:'Sign in'})).toBeTruthy()
  expect(mock.post).toHaveBeenLastCalledWith('/auth/logout')
})
