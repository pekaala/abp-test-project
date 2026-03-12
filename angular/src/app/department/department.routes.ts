import { Routes } from '@angular/router';

export const departmentRoutes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () => import('./department.component').then(m => m.DepartmentComponent),
  },
];
