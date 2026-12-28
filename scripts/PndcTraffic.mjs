// Synthetic loopback demo only. Trust the isolated public certificate.
import https from 'node:https'
import {readFileSync} from 'node:fs'
import {X509Certificate, randomUUID} from 'node:crypto'
const ca=new X509Certificate(readFileSync(process.env.P3_HOME+'/tls/server/server.crt')).toString()
let headers={}
function call(method,path,body='',extra={}){
  return new Promise((resolve,reject)=>{
    const req=https.request('https://127.0.0.1:17443/api/v1/'+path,{ca,method,headers:{...headers,...extra}},res=>{
      const chunks=[]
      res.on('data',x=>chunks.push(x))
      res.on('end',()=>resolve({code:res.statusCode,data:Buffer.concat(chunks),etag:res.headers.etag}))
    })
    req.on('error',reject)
    req.end(body)
  })
}
const account={email:randomUUID()+'@example.invalid',password:randomUUID()+'Aa1!'}
const auth=(path,fields)=>call('POST','auth/'+path,JSON.stringify(fields),{'Content-Type':'application/json'})
if((await auth('register',{...account,role:'Candidate'})).code!==201) throw Error('registration')
headers.Authorization='Bearer '+JSON.parse((await auth('login',account)).data).accessToken
const path='candidate/profile/resume'
const {etag}=await call('GET','candidate/profile')
let pdf='%PDF-1.4\n',offsets=''
for(const [i,dict] of ['Catalog /Pages 2 0 R','Pages /Kids [3 0 R] /Count 1','Page /Parent 2 0 R /MediaBox [0 0 100 100] /Resources <<>>'].entries()){
  offsets+=String(pdf.length).padStart(10,'0')+' 00000 n \n'
  pdf+=(i+1)+' 0 obj\n<< /Type /'+dict+' >>\nendobj\n'
}
pdf+='xref\n0 4\n0000000000 65535 f \n'+offsets+'trailer\n<< /Size 4 /Root 1 0 R >>\nstartxref\n'+pdf.length+'\n%%EOF'
const body='--demo\r\nContent-Disposition: form-data; name="file"; filename="sample.pdf"\r\nContent-Type: application/pdf\r\n\r\n'+pdf+'\r\n--demo--\r\n'
const upload=await call('PUT',path,body,{'If-Match':etag,'Content-Type':'multipart/form-data; boundary=demo'})
if(upload.code!==200) throw Error('upload '+upload.code)
if((await call('GET',path)).data.toString()!==pdf) throw Error('download')
console.log('Synthetic upload and retrieval matched')
if(process.argv.includes('--outage')){
  const docker=(action)=>execFileSync('docker',['compose','-p','jobboard-p3-isolated','-f','compose.pndc.yaml',action,'resume'])
  const {execFileSync}=await import('node:child_process')
  docker('pause')
  try {
    const replies=await Promise.all(Array.from({length:28},()=>call('GET',path)))
    console.log('5xx',replies.filter(r=>r.code===500).length)
    await new Promise(r=>setTimeout(r,65000))
  } finally { docker('unpause') }
  if((await call('GET',path)).data.toString()!==pdf) throw Error('recovery')
  console.log('Recovered')
}
