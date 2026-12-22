import { expect, test } from 'vitest'
import { render, screen } from '@testing-library/react'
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
