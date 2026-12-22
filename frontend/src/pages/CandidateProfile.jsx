import { ProfileEditor } from '../routes/profiles'

export function CandidateProfile() {
  return <ProfileEditor candidate fields={[
    ['fullName','Full name'],['headline','Professional headline'],['skills','Skills'],
    ['education','Education (optional)','area'],['experience','Experience (optional)','area']
  ]}/>
}
