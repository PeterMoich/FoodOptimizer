import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionStore } from './session-store';

/** Only signed-in users may enter. */
export const authGuard: CanActivateFn = () =>
  inject(SessionStore).isAuthenticated() ? true : inject(Router).createUrlTree(['/login']);

/** Signed-in users skip the login page. */
export const guestGuard: CanActivateFn = () =>
  inject(SessionStore).isAuthenticated() ? inject(Router).createUrlTree(['/planner']) : true;
