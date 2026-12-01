import { Routes } from '@angular/router';
import { authGuard, guestGuard } from './core/auth/auth.guards';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    title: 'Sign in · FoodOptimizer',
    loadComponent: () => import('./features/login/login').then((m) => m.Login),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/shell').then((m) => m.Shell),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'planner' },
      {
        path: 'planner',
        title: 'Planner · FoodOptimizer',
        loadComponent: () => import('./features/planner/planner').then((m) => m.Planner),
      },
      {
        path: 'manage',
        title: 'Manage · FoodOptimizer',
        loadComponent: () => import('./features/manage/manage').then((m) => m.Manage),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
