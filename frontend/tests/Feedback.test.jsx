import {test,expect,vi} from 'vitest'
import {render,screen,fireEvent} from '@testing-library/react'
import {ApplicationPage} from '../src/components/ApplicationItems'

test('a timeout replaces loading with a retry before the empty state',()=>{
  const reload=vi.fn()
  const page=result=><ApplicationPage result={{reload,...result}} label="saved jobs"/>
  const view=render(page({}))
  expect(screen.getByRole('status').textContent).toContain('Loading')
  view.rerender(page({error:'Timed out'}))
  expect(screen.getByRole('alert').textContent).toBe('Timed out')
  expect(screen.queryByText('No saved jobs yet.')).toBeNull()
  fireEvent.click(screen.getByRole('button',{name:'Retry'}))
  expect(reload).toHaveBeenCalledOnce()
  view.rerender(page({data:{total:0}}))
  expect(screen.getByText('No saved jobs yet.')).toBeTruthy()
})
