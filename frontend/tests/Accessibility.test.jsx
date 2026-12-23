import {test,expect} from 'vitest'
import {render,screen} from '@testing-library/react'
import {MemoryRouter} from 'react-router'
import {Application} from '../src/routes/authentication'
import {HistoryRow} from '../src/components/ApplicationItems'

test.each(['/register','/login'])('credential inputs have names and keyboard access on %s',path=>{
  render(<MemoryRouter initialEntries={[path]}><Application/></MemoryRouter>)
  for(const label of ['Email','Password']){
    const field=screen.getByLabelText(label)
    expect(field.tabIndex).toBe(0)
    field.focus()
    expect(document.activeElement).toBe(field)
  }
})

test('frozen decisions and inert titles are readable without color',()=>{
  const title='<b>Example</b>'
  render(<HistoryRow item={{title,submittedAt:'2026-01-01',status:'Pending',readOnly:true}}/>)
  expect(screen.getByText(title)).toBeTruthy()
  expect(screen.getByText('Pending')).toBeTruthy()
  expect(screen.getByText('Read-only history')).toBeTruthy()
})
