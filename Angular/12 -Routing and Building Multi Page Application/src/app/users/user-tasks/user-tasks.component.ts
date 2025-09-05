import { Component, computed, DestroyRef, inject, input, OnInit } from '@angular/core';
import { UsersService } from '../users.service';
import { ActivatedRoute, ActivatedRouteSnapshot, ResolveFn, RouterOutlet, RouterStateSnapshot } from '@angular/router';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-user-tasks',
  standalone: true,
  templateUrl: './user-tasks.component.html',
  styleUrl: './user-tasks.component.css',
  imports: [RouterOutlet, RouterLink],
})
export class UserTasksComponent implements OnInit{

  private usersService = inject(UsersService);


  // fetch data from the route
  // userId = input.required<string>();
  // userName = computed(()=> this.usersService.users.find(u=> u.id === this.userId())?.name);

  // Alternative way to fetch data from the route
  userName = input.required<string>();

  // using static data from app.route.ts
  message =  input.required<string>();
  // Activated Route -- As observables and changes
  // ActivatedRoute.snapshot -- work as objects and is reexecuted when rote is reactive
  
  //  ALternative to have dynamic data
  private activatedRoute = inject(ActivatedRoute);
  ngOnInit(): void {
    this.activatedRoute.data.subscribe({
      next: data => data,
    });
  }
}


export const resolveUserName: ResolveFn<string> = (activatedRoute: ActivatedRouteSnapshot, routerState: RouterStateSnapshot) => {
  const usersService = inject(UsersService);
  const userName = usersService.users.find((u) => u.id == activatedRoute.paramMap.get('userId'))
  ?.name || '';
  return userName;
};


export const resolveTitle: ResolveFn<string> = (activatedRoute: ActivatedRouteSnapshot, routerState: RouterStateSnapshot) => {
    return resolveUserName(activatedRoute, routerState) + '\'s Tasks';
};
 