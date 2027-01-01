
import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { Workspace } from './pages/workspace/workspace';
import { Login } from './pages/login/login';
import { LiveMap } from './pages/live-map/live-map';
import { officeAuthGuard } from './guards/office-auth.guard';

export const routes: Routes = [
  { path: 'login', component: Login, data: { title: 'Sign in' } },

  { path: 'dashboard', component: Dashboard, canActivate: [officeAuthGuard], data: { title: 'Dashboard' } },
  { path: 'staff', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'staff' } },
  { path: 'patients', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'patients' } },
  { path: 'sites', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'sites' } },
  { path: 'jobs', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'jobs' } },
  { path: 'schedule', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'schedule' } },
  { path: 'history', component: Workspace, canActivate: [officeAuthGuard], data: { page: 'history' } },
  { path: 'map', component: LiveMap, canActivate: [officeAuthGuard], data: { title: 'Live Map' } },


  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: '**', redirectTo: 'login' }
];

