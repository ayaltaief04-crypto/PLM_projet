import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

interface LoginResponse {
  token: string;
  role?: string;
  email?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5027/api/Auth'; // <-- port correct

  constructor(private http: HttpClient) {}

  // Méthode de login
  login(email: string, motDePasse: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/login`, { email, motDePasse });
  }

  // Stocke le token JWT
  saveToken(token: string) {
    localStorage.setItem('token', token);
  }

  // Récupère le token JWT
  getToken(): string | null {
    return localStorage.getItem('token');
  }

  // Vérifie si l'utilisateur est connecté
  isLoggedIn(): boolean {
    return !!this.getToken();
  }

  // Déconnexion
  logout() {
    localStorage.removeItem('token');
  }
}