import {test,expect,vi} from 'vitest'
import {render,screen,fireEvent} from '@testing-library/react'
import {MemoryRouter} from 'react-router'
import {Application} from '../src/routes/authentication'

const api=vi.hoisted(()=>({get:vi.fn()}))
vi.mock('../src/services/authentication',()=>({sessionClient:()=>api}))
const job={id:'sample',title:'Designer',categoryName:'Design',companyName:'Studio',location:'Lahore',
  jobType:'remote',minSalary:0,maxSalary:100,deadlineDate:'2030-01-01',postedAt:'2026-01-02T00:00:00Z',
  requiredSkills:['Research'],description:'User studies',availability:'Open'}
const page={items:[job],page:1,pageSize:12,total:1}
function mount(path) {
  render(<MemoryRouter initialEntries={[path]}><Application check={async()=>true}/></MemoryRouter>)
}
test.each(['/','/jobs','/jobs/sample'])('public navigation %s',async path=>{
  api.get.mockImplementation(async url=>({data:url==='/categories'?[]:url==='/jobs'?page:job}))
  mount(path)
  expect(await screen.findByText('Designer')).toBeTruthy()
})
test('retry, empty state and clear keep keyword',async()=>{
  let failed=false
  api.get.mockImplementation(async url=>{
    if(url==='/categories')return {data:[]}
    if(!failed){failed=true;throw Error()}
    return {data:{...page,total:0,items:[]}}
  })
  mount('/jobs?q=design&location=City&page=2')
  expect(screen.getAllByRole('status')).toHaveLength(2)
  fireEvent.click(await screen.findByText('Retry'))
  expect(await screen.findByText('No matching jobs')).toBeTruthy()
  fireEvent.click(screen.getByText('Clear filters'))
  expect(screen.getByLabelText('Keywords').value).toBe('design')
  expect(screen.getByLabelText('Location').value).toBe('')
})

test('late responses cannot replace a newer search',async()=>{
  let finish
  api.get.mockImplementation((url,config)=>{
    if(url==='/categories')return Promise.resolve({data:[]})
    if(config.params.get('q')==='new')return Promise.resolve({data:page})
    return new Promise(resolve=>{finish=resolve})
  })
  mount('/jobs?page=2')
  fireEvent.change(screen.getByLabelText('Keywords'),{target:{value:'new'}})
  fireEvent.click(screen.getByText('Search'))
  expect(await screen.findByText('Designer')).toBeTruthy()
  expect(api.get.mock.calls.at(-1)[1].params.has('page')).toBe(false)
  finish({data:{...page,items:[],total:0}})
  await new Promise(resolve=>setTimeout(resolve,0))
  expect(screen.getByText('Designer')).toBeTruthy()
})

test('category and salary entries combine with the keyword on page one',async()=>{
  const get=api.get.mockImplementation(async url=>({data:url==='/categories'?[{id:'cat',name:'Art'}]:page}))
  mount('/jobs?q=pen&page=4')
  await screen.findByText('Art')
  fireEvent.change(screen.getByLabelText('Category'),{target:{value:'cat'}})
  fireEvent.change(screen.getByLabelText('Minimum salary'),{target:{value:'0'}})
  fireEvent.click(screen.getByText('Apply filters'))
  await screen.findByText('Category selected ×')
  const query=get.mock.calls.at(-1)[1].params
  expect(Object.fromEntries(query)).toEqual({q:'pen',categoryId:'cat',minSalary:'0'})
})
