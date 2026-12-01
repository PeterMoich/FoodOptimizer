import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { API } from '../api/food-api';
import { AuthResponse } from '../api/models';
import { SessionStore } from './session-store';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly session = inject(SessionStore);

  readonly username = this.session.username;

  login(username: string, password: string): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(API.login, { username, password })
      .pipe(tap((response) => this.session.set(response)));
  }

  register(username: string, password: string): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(API.register, { username, password })
      .pipe(tap((response) => this.session.set(response)));
  }

  logout(): void {
    this.session.clear();
    void this.router.navigate(['/login']);
  }
}
