export const accounts='/admin/users'
export const postings='/admin/jobs'
export function moderate(api,path,{id,action}) {
  const url=path+'/'+id
  return ['Delete','Remove'].includes(action)?api.delete(url):api.post(url+'/'+action.toLowerCase())
}
