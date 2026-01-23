import { Routes } from '@angular/router';

export const routes: Routes = [
    {
    path: '',
    redirectTo: 'task-list',
    pathMatch: 'full',
  },
  {
    path: 'task-list',
    loadComponent: () =>
      import('./features/task-list/pages/task-list').then((m) => m.TaskList),
  },
];
