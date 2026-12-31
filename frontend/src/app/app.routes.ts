
import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { Workspace } from './pages/workspace/workspace';
import { Login } from './pages/login/login';
import { Technician } from './pages/technician/technician';
import { JobDetails } from './pages/technician/job-details';
import { officeAuthGuard } from './guards/office-auth.guard';
import { technicianAuthGuard } from './guards/technician-auth-guard';

export const routes: Routes = [
  { path: 'login', component: Login, data: { title: 'Sign in' } },

  { path: 'dashboard', component: Dashboard, canActivate: [officeAuthGuard], data: { title: 'Dashboard' } },
  { path: 'staff', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'staff' } },
  { path: 'patients', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'patients' } },
  { path: 'sites', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'sites' } },
  { path: 'jobs', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'jobs' } },
  { path: 'schedule', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'schedule' } },
  { path: 'history', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'history' } },

  {
    path: 'technician',
    component: Technician,
    canActivate: [technicianAuthGuard],
    data: { title: 'Technician Portal' }
  },
  {
    path: 'technician/jobs/:id',
    component: JobDetails,
    canActivate: [technicianAuthGuard],
    data: { title: 'Job Details' }
  },

  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];
