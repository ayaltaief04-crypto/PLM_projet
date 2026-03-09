import { Component } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router'; // 1. AJOUTER L'IMPORT DU ROUTER

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  email: string = '';
  motDePasse: string = '';
  erreur: string = '';

  // 2. AJOUTER LE ROUTER DANS LE CONSTRUCTEUR
  constructor(
    private authService: AuthService, 
    private router: Router
  ) {}

  onSubmit(): void {
    this.erreur = '';

    if (!this.email || !this.motDePasse) {
      this.erreur = 'Veuillez remplir tous les champs.';
      return;
    }

    this.authService.login(this.email, this.motDePasse).subscribe({
      next: (res) => {
        console.log('Connexion réussie', res);

        // 3. STOCKER LE TOKEN (Indispensable pour rester connecté)
        if (res.token) {
          localStorage.setItem('token', res.token);
        }

        // 4. REDIRIGER L'UTILISATEUR (Vers ton dashboard ou accueil)
        this.router.navigate(['/dashboard']); 
      },
      error: (err) => {
        console.error('Erreur de connexion:', err);
        
        // Gestion plus précise de l'erreur
        if (err.status === 0) {
          this.erreur = 'Le serveur est hors ligne ou erreur CORS.';
        } else {
          this.erreur = 'Email ou mot de passe incorrect.';
        }
      }
    });
  }
}