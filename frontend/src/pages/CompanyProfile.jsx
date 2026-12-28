import { ProfileEditor } from '../routes/profiles'

export function CompanyProfile() {
  return <ProfileEditor fields={[
    ['name','Company name'],['description','Description','area'],
    ['location','Location'],['website','Website (optional)','url']
  ]}/>
}
