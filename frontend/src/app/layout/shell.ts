import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../core/auth/auth.service';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header class="topbar">
      <a routerLink="/planner" class="brand"><span aria-hidden="true">🍽️</span> FoodOptimizer</a>

      <nav aria-label="Main">
        <a routerLink="/planner" routerLinkActive="active">Planner</a>
        <a routerLink="/manage" routerLinkActive="active">Manage <span class="badge">Soon</span></a>
      </nav>

      <div class="user">
        <span class="muted">Signed in as <strong>{{ auth.username() }}</strong></span>
        <button type="button" class="btn btn-ghost" (click)="auth.logout()">Sign out</button>
      </div>
    </header>

    <main class="container">
      <router-outlet />
    </main>
  `,
  styles: `
    .topbar {
      display: flex;
      align-items: center;
      gap: 24px;
      padding: 12px 24px;
      background: var(--surface);
      border-bottom: 1px solid var(--border);
      position: sticky;
      top: 0;
      z-index: 10;
    }
    .brand {
      font-weight: 700;
      font-size: 1.1rem;
      color: var(--text);
      text-decoration: none;
    }
    nav {
      display: flex;
      gap: 4px;
      flex: 1;
    }
    nav a {
      padding: 6px 12px;
      border-radius: 8px;
      color: var(--muted);
      text-decoration: none;
      font-weight: 600;
    }
    nav a.active {
      background: var(--primary-soft);
      color: var(--primary);
    }
    .user {
      display: flex;
      align-items: center;
      gap: 12px;
    }
    @media (max-width: 700px) {
      .topbar { flex-wrap: wrap; gap: 8px; }
      .user .muted { display: none; }
    }
  `,
})
export class Shell {
  protected readonly auth = inject(AuthService);
}
