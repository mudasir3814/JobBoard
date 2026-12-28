export function discover(api,path,query,signal) {
  return api.get(path,{params:new URLSearchParams(query),signal})
}

export function parameters(values) {
  const params=new URLSearchParams()
  for(const [key,value] of Object.entries(values)) {
    if(value!=null && String(value).trim()) params.set(key,String(value).trim())
  }
  return params
}

export const money=new Intl.NumberFormat('en-PK',{maximumFractionDigits:2})
export const date=new Intl.DateTimeFormat('en-GB',{timeZone:'Asia/Karachi',dateStyle:'medium'})
export const salary=job=>'PKR '+money.format(job.minSalary)+' – '+money.format(job.maxSalary)+' / month'
