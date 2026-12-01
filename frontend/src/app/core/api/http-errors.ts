import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

/** Turns an API error (RFC 7807 problem details) into a short message for the user. */
export function describeHttpError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) {
    return 'Something went wrong. Please try again.';
  }

  if (error.status === 0) {
    return 'Cannot reach the API. Check that the backend is running on https://localhost:7215.';
  }

  if (error.status === 429) {
    return 'Too many attempts. Please wait a minute and try again.';
  }

  const problem = (error.error ?? {}) as ProblemDetails;
  const firstValidationError = problem.errors ? Object.values(problem.errors).flat()[0] : undefined;

  return firstValidationError ?? problem.detail ?? problem.title ?? `Request failed (${error.status}).`;
}
