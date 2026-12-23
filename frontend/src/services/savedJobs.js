export const savedPath='/candidate/saved'
export const saveJob=(api,id)=>api.put(savedPath+'/'+id)
export const removeJob=(api,id)=>api.delete(savedPath+'/'+id)
