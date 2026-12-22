import { useEffect, useState } from 'react'
import { Activity, ArrowUpRight, CheckCircle2, CircleAlert, Inbox, Layers, RefreshCw, Server } from 'lucide-react'
import { Brand } from '../components/Brand'

export function Skyline() {
  return <svg viewBox="0 0 420 250" aria-hidden="true" className="skyline">
    <defs>
      <pattern id="windows" width="15" height="16" patternUnits="userSpaceOnUse">
        <rect width="5" height="7" fill="#8ce1cd"/>
      </pattern>
    </defs>
    <circle cx="268" cy="110" r="82" fill="#ffe09b"/>
    <path fill="#6ebbad" d="M0 250V182H61V154H107V119H155V195H240V154H400V250Z"/>
    <path fill="#247c76" d="M66 250V130L144 95V250M217 250V118L291 140V250M310 250V80L395 45V250"/>
    <path fill="#113944" d="M148 250V65L225 35V250M276 250V169L345 144V250"/>
    <path fill="url(#windows)" d="M165 250V80H214V250M321 135V91H379V135M78 242V146H132V242M287 240V181H333V240"/>
    <path fill="none" stroke="#12373b" strokeWidth="3" strokeLinecap="round" d="M68 54q10 0 15 9q4-9 15-9m-56 28q7 0 10 6q3-6 10-6"/>
  </svg>
}

export function ServiceStatus({ check }) {
  const [state, setState] = useState('Checking')
  const [announcement, announce] = useState('')
  const pending = state === 'Checking'
  const failed = state === 'Unavailable'
  async function refresh() {
    setState('Checking')
    announce('')
    try { setState(await check() ? 'Connected' : 'Unavailable') }
    catch { setState('Unavailable') }
  }
  useEffect(() => { refresh() }, [check])
  useEffect(() => {
    if (!announcement) return
    const timer = setTimeout(() => announce(''), 3000)
    return () => clearTimeout(timer)
  }, [announcement])

  return <section id="connection" className="panel" aria-labelledby="status-title">
    <h2 id="status-title"><Server aria-hidden="true" size={19}/> Service status</h2>
    <div className="flex flex-wrap items-center justify-between gap-3 pt-6">
      <span>API &amp; database</span>
      <span className={'badge ' + state} role="status">
        {failed ? <CircleAlert size={16}/> : pending ? <Activity size={16}/> : <CheckCircle2 size={16}/>}
        {state}
      </span>
    </div>
    {pending && <div className="mt-4 h-2 rounded bg-slate-100 motion-safe:animate-pulse"/>}
    {failed && <p role="alert" className="mt-3 text-sm text-red-800">Connection failed. Check your local services and try again.</p>}
    <button className="refresh" disabled={pending} onClick={async () => {
      await refresh()
      announce('Connection check finished')
    }}><RefreshCw size={16} aria-hidden="true"/>{failed ? 'Retry' : 'Check again'}</button>
    <div aria-live="polite">{announcement && <div className="toast">{announcement}</div>}</div>
  </section>
}

export function AppLayout({ check, access }) {
  return <>
    <a className="sr-only focus:not-sr-only" href="#main">Skip to content</a>
    <header className="bg-white border-b border-slate-200">
      <div className="wrap flex flex-wrap items-center justify-between gap-4 py-5">
        <Brand/>
        <nav aria-label="Workspace"><a href="#connection" className="flex items-center gap-2 text-sm font-semibold">
          <Activity size={18} aria-hidden="true"/> Service status <ArrowUpRight size={15} aria-hidden="true"/>
        </a></nav>{access}
      </div>
    </header>
    <main id="main" className="wrap">
      <section className="hero">
        <div className="relative z-10">
          <p className="flex items-center gap-2 font-semibold text-teal-800"><Layers size={18} aria-hidden="true"/> Workspace</p>
          <h1>Job Board</h1>
          <p className="max-w-sm leading-7">A shared space for candidates and employers. This preview shows the platform foundation.</p>
        </div>
        <Skyline/>
      </section>
      <div className="grid gap-5 md:grid-cols-[1.25fr_1fr]">
        <section className="panel">
          <h2><Inbox size={20} aria-hidden="true"/> Workspace activity</h2>
          <div className="py-7 text-center">
            <p className="font-semibold">No activity yet</p>
            <p className="mt-1 text-sm text-slate-600">There are no updates to display.</p>
          </div>
        </section>
        <ServiceStatus check={check}/>
      </div>
    </main>
    <footer className="wrap py-9 text-sm text-slate-600">Job Board &nbsp; / &nbsp; Web Engineering Project</footer>
  </>
}
