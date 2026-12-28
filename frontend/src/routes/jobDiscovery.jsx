import {Link,Outlet,Route} from 'react-router'
import {Brand} from '../components/Brand'
import {home,useAuthentication} from '../hooks/useAuthentication'
import {Home,JobDetail} from '../pages/Home'
import {JobListings} from '../pages/JobListings'
import '../assets/discovery.css'

function PublicLayout() {
  const {user}=useAuthentication()
  return <div className="discovery">
    <a className="sr-only focus:not-sr-only" href="#content">Skip to results</a>
    <header className="public-bar"><nav className="wrap flex flex-wrap items-center gap-5 py-5">
      <Link to="/" className="mr-auto"><Brand/></Link>
      <Link to="/jobs">Browse jobs</Link>
      {user?<Link className="action" to={home(user.role)}>Dashboard</Link>:<>
        <Link to="/login">Sign in</Link><Link className="action" to="/register">Register</Link></>}
    </nav></header>
    <main id="content" className="wrap"><Outlet/></main>
    <footer className="wrap flex items-center flex-wrap justify-between gap-4 py-9 mt-10 border-t border-slate-300">
      <Link to="/"><Brand/></Link><Link to="/jobs">Browse jobs</Link>
      <span className="text-sm">Pakistan · Monthly salaries in PKR</span>
    </footer>
  </div>
}

export function discoveryRoutes(check) {
  return <Route element={<PublicLayout/>}>
    <Route index element={<Home check={check}/>}/>
    <Route path="jobs" element={<JobListings/>}/>
    <Route path="jobs/:id" element={<JobDetail/>}/>
  </Route>
}
