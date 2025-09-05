import { CanMatchFn, RedirectCommand, Router, Routes } from '@angular/router';
import { NoTaskComponent } from './tasks/no-task/no-task.component';
import {
    resolveTitle,
  resolveUserName,
  UserTasksComponent,
} from './users/user-tasks/user-tasks.component';
import { NotFoundComponent } from './not-found/not-found.component';
import { UserRoutes } from './users/users.route';
import { inject } from '@angular/core';


const dummyCanMatch: CanMatchFn = (route, segments) => {
    const router = inject(Router);
    const ShouldGetAccess = Math.random();
    if(ShouldGetAccess) {
        return true;
    }
    return new RedirectCommand(router.parseUrl('/unauthorized'));
};


export const routes: Routes = [
  { path: '', component: NoTaskComponent , title: 'No task Selected'},
  // {path: '', redirectTo: '/users/u1', pathMatch:'full'},
  {
    path: 'users/:userId',
    component: UserTasksComponent,
    children: UserRoutes,
    // Adding Guards
    canMatch: [dummyCanMatch],
    // For static Data
    data: {
      message: 'Hello'!,
    },
    // For Dynamic Data
    resolve: {
      userName: resolveUserName,
    },
    // Setting Dynamic Title
    title: resolveTitle
  },
  {
    path: '**',
    component: NotFoundComponent,
  },
];
