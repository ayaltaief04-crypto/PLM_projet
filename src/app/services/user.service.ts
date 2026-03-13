import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators'; 
import { User } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class UserService {
  private apiUrl = 'http://localhost:5027/api/Users';

  constructor(private http: HttpClient) {}

  getUsers(): Observable<User[]> {
    return this.http.get<any[]>(this.apiUrl).pipe(
      map(data => data.map(u => {
        // 1. On récupère la valeur brute du rôle
        // On ne met plus "0" par défaut car on attend une string
        const r = u.role !== undefined ? u.role : (u.Role !== undefined ? u.Role : '');
        
        return {
          ...u,
          // Gestion des majuscules/minuscules venant du Backend .NET
          idUtilisateur: u.idUtilisateur || u.IdUtilisateur,
          nom: u.nom || u.Nom,
          email: u.email || u.Email,
          
          // CORRECTION : On ne force plus le Number(). On garde la valeur telle quelle (String)
          role: r, 
          
          actif: u.actif !== undefined ? u.actif : u.Actif
        } as User;
      }))
    );
  }

  createUser(user: User): Observable<User> {
    return this.http.post<User>(this.apiUrl, user);
  }

  updateUser(user: User): Observable<User> {
    // Utilise IdUtilisateur ou idUtilisateur selon ce qui est défini
    const id = user.idUtilisateur || (user as any).IdUtilisateur;
    return this.http.put<User>(`${this.apiUrl}/${id}`, user);
  }

  deleteUser(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}