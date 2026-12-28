import { expect, test, vi } from 'vitest'
import { render, screen, fireEvent } from '@testing-library/react'
import { MemoryRouter } from 'react-router'
import { Application } from '../src/routes/authentication'

const validPassword = ['Test', 'Only', '9!'].join('')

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

test.each(['Candidate','Employer'])('validates %s registration against the password policy',async role=>{
  mock.post.mockReset()
  render(<MemoryRouter initialEntries={['/register']}><Application/></MemoryRouter>)
  const email=screen.getByLabelText('Email')
  const password=screen.getByLabelText('Password')
  if (role==='Employer') fireEvent.click(screen.getByRole('radio',{name:'Employer'}))

  fireEvent.change(email,{target:{value:'not-an-email'}})
  fireEvent.blur(email)
  expect(screen.getByText('Enter a valid email address.')).toBeTruthy()
  expect(email.getAttribute('aria-invalid')).toBe('true')

  fireEvent.change(password,{target:{value:'short'}})
  fireEvent.blur(password)
  expect(password.getAttribute('aria-invalid')).toBe('true')
  expect(screen.getByText('At least 8 characters').parentElement.textContent).toContain('Required')

  fireEvent.click(screen.getByRole('button',{name:'Create account'}))
  expect(mock.post).not.toHaveBeenCalled()

  fireEvent.change(email,{target:{value:'valid@example.invalid'}})
  fireEvent.change(password,{target:{value:validPassword}})
  expect(password.getAttribute('aria-invalid')).toBe('false')
  expect(screen.getAllByText('Met')).toHaveLength(6)

  mock.post.mockResolvedValueOnce({data:{}})
  fireEvent.click(screen.getByRole('button',{name:'Create account'}))
  expect(await screen.findByText('Account created. Sign in to continue.')).toBeTruthy()
  expect(mock.post).toHaveBeenCalledWith('/auth/register',{
    email:'valid@example.invalid',password:validPassword,role
  })
})

test('shows required-field feedback before sending a registration request',()=>{
  mock.post.mockReset()
  render(<MemoryRouter initialEntries={['/register']}><Application/></MemoryRouter>)
  const email=screen.getByLabelText('Email')
  const password=screen.getByLabelText('Password')
  fireEvent.click(screen.getByRole('button',{name:'Create account'}))

  expect(screen.getByText('Enter your email address.')).toBeTruthy()
  expect(screen.getByText('Enter your password.')).toBeTruthy()
  expect(email.getAttribute('aria-invalid')).toBe('true')
  expect(password.getAttribute('aria-invalid')).toBe('true')
  expect(mock.post).not.toHaveBeenCalled()
})

test('maps backend Identity field errors to the matching registration input',async()=>{
  mock.post.mockReset().mockRejectedValueOnce({problem:{
    code:'invalid_registration',
    title:'Check your email and password requirements.',
    errors:{Password:['Passwords must have at least one digit.']}
  }})
  render(<MemoryRouter initialEntries={['/register']}><Application/></MemoryRouter>)
  const email=screen.getByLabelText('Email')
  const password=screen.getByLabelText('Password')
  fireEvent.change(email,{target:{value:'valid@example.invalid'}})
  fireEvent.change(password,{target:{value:validPassword}})
  fireEvent.click(screen.getByRole('button',{name:'Create account'}))

  expect(await screen.findByText('Passwords must have at least one digit.')).toBeTruthy()
  expect(email.getAttribute('aria-invalid')).toBe('false')
  expect(password.getAttribute('aria-invalid')).toBe('true')
})

test('shows duplicate email registration on the email field',async()=>{
  mock.post.mockReset().mockRejectedValueOnce({problem:{
    code:'duplicate',title:'An account already uses this email.'
  }})
  render(<MemoryRouter initialEntries={['/register']}><Application/></MemoryRouter>)
  fireEvent.click(screen.getByRole('radio',{name:'Employer'}))
  const email=screen.getByLabelText('Email')
  const password=screen.getByLabelText('Password')
  fireEvent.change(email,{target:{value:'taken@example.invalid'}})
  fireEvent.change(password,{target:{value:validPassword}})
  fireEvent.click(screen.getByRole('button',{name:'Create account'}))

  expect(await screen.findByText('An account already uses this email.')).toBeTruthy()
  expect(email.getAttribute('aria-invalid')).toBe('true')
  expect(password.getAttribute('aria-invalid')).toBe('false')
})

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
