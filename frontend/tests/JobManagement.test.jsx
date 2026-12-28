import {test,expect,vi} from 'vitest'
import {render,screen,fireEvent} from '@testing-library/react'
import {MemoryRouter} from 'react-router'
import {Auth} from '../src/hooks/useAuthentication'
import {ManageJobs} from '../src/pages/ManageJobs'
import {JobEditor} from '../src/pages/JobEditor'

function mount(page,api) {
  render(<MemoryRouter><Auth.Provider value={{api}}>{page}</Auth.Provider></MemoryRouter>)
}

test('empty list recovers after a network error',async()=>{
  const get=vi.fn().mockRejectedValueOnce(Error()).mockResolvedValue({data:{items:[],total:0,page:1,pageSize:12}})
  mount(<ManageJobs/>,{get})
  fireEvent.click(await screen.findByText('Retry'))
  expect(await screen.findByText('No jobs yet')).toBeTruthy()
})

test('editor loads categories and four job types',async()=>{
  const get=async path=>({data:path==='/categories'?[{id:'cat',name:'Design'}]:{name:'Studio',description:'Art',location:'City'}})
  mount(<JobEditor/>,{get})
  expect(await screen.findByText('Design')).toBeTruthy()
  expect(screen.getByLabelText('Job type').options.length).toBe(4)
})

test('an incomplete company gets a repair link',async()=>{
  const get=async path=>({data:path==='/categories'?[]:{}})
  mount(<JobEditor/>,{get})
  expect((await screen.findByText('Edit company profile')).getAttribute('href')).toBe('/employer/company')
})

test('shows real counts and confirms a versioned close before refreshing',async()=>{
  // jsdom lacks the native dialog methods. Live Chrome exercises the actual modal.
  HTMLDialogElement.prototype.showModal=function(){this.open=true}
  HTMLDialogElement.prototype.close=function(){this.open=false}
  const job={id:'item',title:'Designer',jobType:'remote',categoryName:'Design',location:'City',
    minSalary:0,maxSalary:0,requiredSkills:['UI'],applicantCount:2,version:'7',
    postedAt:'2026-12-22T00:00:00Z',deadlineDate:'2030-01-01',availability:'Open'}
  const page = item=>({data:{items:[item],page:1,total:1,pageSize:12}})
  const get=vi.fn().mockResolvedValueOnce(page(job)).mockResolvedValue(page({...job,availability:'Closed'}))
  const post=vi.fn().mockResolvedValue({})
  mount(<ManageJobs/>,{get,post})
  expect(await screen.findByText('2 applicants')).toBeTruthy()
  fireEvent.click(screen.getByText('Close'))
  expect(post).not.toHaveBeenCalled()
  fireEvent.click(screen.getByText('Close job'))
  expect(await screen.findByText('Closed')).toBeTruthy()
  expect(post).toHaveBeenCalledWith('/employer/jobs/item/close',null,{itemVersion:'7'})
  expect(screen.queryByText('Edit')).toBeNull()
})
