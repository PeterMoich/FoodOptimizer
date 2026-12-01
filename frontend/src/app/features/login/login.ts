import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs';
import { describeHttpError } from '../../core/api/http-errors';
import { AuthService } from '../../core/auth/auth.service';

type Mode = 'login' | 'register';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly mode = signal<Mode>('login');
  protected readonly busy = signal(false);
  protected readonly error = signal<string | null>(null);
    protected readonly showPassword = signal(false);

  protected readonly form = this.fb.group({
    username: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(50)]],
    password: ['', [Validators.required]],
  });

  protected toggleMode(): void {
    const next: Mode = this.mode() === 'login' ? 'register' : 'login';
    this.mode.set(next);
    this.error.set(null);

    const password = this.form.controls.password;
    password.setValidators(
      next === 'register' ? [Validators.required, Validators.minLength(8)] : [Validators.required],
    );
    password.updateValueAndValidity();
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { username, password } = this.form.getRawValue();
    const request$ =
      this.mode() === 'login'
        ? this.auth.login(username.trim(), password)
        : this.auth.register(username.trim(), password);

    this.busy.set(true);
    this.error.set(null);

    request$.pipe(finalize(() => this.busy.set(false))).subscribe({
      next: () => void this.router.navigate(['/planner']),
      error: (err: unknown) => this.error.set(describeHttpError(err)),
    });
  }
}
