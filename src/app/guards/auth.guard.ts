import { Injectable } from '@angular/core';
import { CanActivate, Router, ActivatedRouteSnapshot } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private auth: AuthService, private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot): boolean {
    if (!this.auth.isLoggedIn()) {
      this.router.navigate(['/login']);
      return false;
    }

    const role = this.auth.getRole();
    // Si la route contient 'admin' et que le rôle n'est pas 4, on bloque
    if (route.routeConfig?.path?.includes('admin') && role !== '5') {
      this.router.navigate(['/dashboard']);
      return false;
    }

    return true;
  }
}
