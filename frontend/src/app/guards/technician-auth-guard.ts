import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';

export const technicianAuthGuard: CanActivateFn = () => {
  const router = inject(Router);
  const token = sessionStorage.getItem('token');
  const savedUser = sessionStorage.getItem('user');

  if (!token || !savedUser) {
    return router.createUrlTree(['/login']);
  }

  try {
    const user = JSON.parse(savedUser) as { role?: string };

    if (user.role === 'field_staff') {
      return true;
    }
  } catch {
    // Invalid session data is cleared below.
  }

  sessionStorage.removeItem('token');
  sessionStorage.removeItem('user');

  return router.createUrlTree(['/login']);
};