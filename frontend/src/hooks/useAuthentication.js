import { createContext, useContext } from 'react'

export const Auth = createContext(null)
export const useAuthentication = () => useContext(Auth)
export const home = role => ({Candidate:'/candidate', Employer:'/employer', Administrator:'/admin'})[role]
export const editor = role => ({Candidate:'/candidate/profile', Employer:'/employer/company'})[role]
