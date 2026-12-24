
import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { Workspace } from './pages/workspace/workspace';
import { Login } from './pages/login/login';
import { Technician } from './pages/technician/technician';
import { JobDetails } from './pages/technician/job-details';

export const routes: Routes = [
  { path: 'login', component: Login, data: { title: 'Sign in' } },
  { path: 'dashboard', component: Dashboard, data: { title: 'Dashboard' } },
  { path: 'staff', component: Workspace, data: { page: 'staff' } },
  { path: 'patients', component: Workspace, data: { page: 'patients' } },
  { path: 'sites', component: Workspace, data: { page: 'sites' } },
  { path: 'jobs', component: Workspace, data: { page: 'jobs' } },
  { path: 'schedule', component: Workspace, data: { page: 'schedule' } },
  { path: 'history', component: Workspace, data: { page: 'history' } },

  {
  path: 'technician/jobs/:id',
  component: JobDetails,
  data: { title: 'Job Details' }
  },

  {
    path: 'technician',
    component: Technician,
    data: { title: 'Technician Portal' }
  },
  
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
