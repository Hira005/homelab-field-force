import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { Workspace } from './pages/workspace/workspace';

export const routes: Routes = [
  { path: '', component: Dashboard, data: { title: 'Dashboard' } },
  { path: 'staff', component: Workspace, data: { page: 'staff' } },
  { path: 'patients', component: Workspace, data: { page: 'patients' } },
  { path: 'sites', component: Workspace, data: { page: 'sites' } },
  { path: 'jobs', component: Workspace, data: { page: 'jobs' } },
  { path: 'schedule', component: Workspace, data: { page: 'schedule' } },
  { path: 'history', component: Workspace, data: { page: 'history' } },
  { path: '**', redirectTo: '' }
];
