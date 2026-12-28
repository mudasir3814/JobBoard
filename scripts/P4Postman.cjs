const fs=require('node:fs'),newman=require('newman')
const env=process.env
if(env.VITE_API_BASE_URL!=='https://127.0.0.1:18443/api/v1') throw Error('Use isolated P4 only')
const run=crypto.randomUUID().replaceAll('-','').slice(0,12)
const config={run,baseUrl:env.VITE_API_BASE_URL,deadline:new Date(Date.now()+29*3600000).toISOString().slice(0,10)}
for(const who of ['candidate','employer','foreign','admin']){
 const key={candidate:'Candidate',employer:'Employer',foreign:'Employer',admin:'Administrator'}[who]
 config[who+'Email']=who==='admin'?env.Seed__Administrator__Email:who+run+'@example.invalid'
 config[who+'Password']=env['Seed__'+key+'__Password']
}
;(async()=>{
 const b=await require('playwright-core').chromium.launch({channel:'msedge'})
 const p=await b.newPage()
 for(const file of ['profile','alternate','replacement']){
   await p.setContent('<h1>Demo '+file+'</h1>')
   const bytes=await p.pdf({path:'.local/p4/'+file+'.pdf'})
   if(file==='alternate')config.alternateBase64=bytes.toString('base64')
 }
 await p.screenshot({path:'.local/p4/logo.png',clip:{x:0,y:0,width:90,height:90}})
 await b.close()
 newman.run({collection:require('../docs/pndc/JobBoard.postman_collection.json'),workingDir:process.cwd()+'/.local/p4',
 environment:{values:Object.entries(config).map(([key,value])=>({key,value,enabled:true}))},reporters:[]},(err,s)=>{
 if(err)throw Error('runner error')
 console.log(s.run.stats.requests,s.run.stats.assertions)
 for(const f of s.run.failures.slice(0,10))console.log(f.source?.name,f.error.name)
 if(s.run.failures.length)process.exitCode=1
 })
})()
