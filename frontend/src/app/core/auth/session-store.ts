import { Injectable, computed, signal } from '@angular/core';
import { AuthResponse } from '../api/models';

const STORAGE_KEY = 'foodoptimizer.session';

/**
 * Holds the signed-in session in a signal, backed by localStorage.
 * Kept separate from AuthService (which uses HttpClient) so the HTTP interceptor
 * can read the token without a circular dependency.
 */
@Injectable({ providedIn: 'root' })
export class SessionStore {
  private readonly session = signal<AuthResponse | null>(readStoredSession());

  readonly username = computed(() => this.session()?.username ?? null);
  readonly token = computed(() => (this.isAuthenticated() ? this.session()!.token : null));

  isAuthenticated(): boolean {
    const current = this.session();
    return current !== null && new Date(current.expiresAtUtc).getTime() > Date.now();
  }

  set(session: AuthResponse): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    this.session.set(session);
  }

  clear(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
  }
}

function readStoredSession(): AuthResponse | null {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? (JSON.parse(raw) as AuthResponse) : null;
  } catch {
    return null;
  }
}
