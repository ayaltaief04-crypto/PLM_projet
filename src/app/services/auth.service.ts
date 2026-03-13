import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private apiUrl = 'http://localhost:5027/api/Auth';

  constructor(private http: HttpClient) {}

  login(email: string, motDePasse: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, { email, motDePasse });
  }

  // ✅ VÉRIFIE BIEN CETTE LIGNE : il doit y avoir 3 paramètres
  saveSession(token: string, role: any, userId: any) {
    localStorage.setItem('token', token);
    
    if (role !== undefined && role !== null) {
      localStorage.setItem('userRole', role.toString());
    }

    if (userId !== undefined && userId !== null) {
      localStorage.setItem('userId', userId.toString());
    }
  }

  getToken() { return localStorage.getItem('token'); }
  getRole() { return localStorage.getItem('userRole'); }
  isLoggedIn(): boolean { return !!this.getToken(); }

  logout() {
    localStorage.clear();
  }
}