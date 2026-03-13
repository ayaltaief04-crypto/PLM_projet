import { Component } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  email: string = '';
  motDePasse: string = '';
  erreur: string = '';

  constructor(private authService: AuthService, private router: Router) {}

  onSubmit(): void {
    if (!this.email || !this.motDePasse) {
      this.erreur = 'Veuillez remplir tous les champs.';
      return;
    }

    this.authService.login(this.email, this.motDePasse).subscribe({
      next: (res) => {
        console.log("Données reçues du Backend :", res);
        // ✅ Correction : On passe maintenant les 3 arguments (token, role, userId)
        // res.userId vient de l'objet JSON envoyé par ton nouveau code C#
        this.authService.saveSession(res.token, res.role, res.userId);

        // Redirection basée sur le rôle
        if (res.role == 5) {
          this.router.navigate(['/admin/users']);
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: (err) => {
        this.erreur = err.status === 0 ? 'Serveur injoignable' : 'Identifiants incorrects';
      }
    });
  }
}