import { Routes } from '@angular/router';

export const studentRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./student.component').then(m => m.StudentComponent),
  },
];
