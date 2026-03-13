import { Component, OnInit } from '@angular/core';
import { UserService } from '../../services/user.service';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-user-management',
  templateUrl: './user-management.component.html',
  styleUrls: ['./user-management.component.scss']
})
export class UserManagementComponent implements OnInit {
  users: User[] = [];
  filteredUsers: User[] = []; // Liste pour l'affichage filtré
  searchTerm: string = '';    // Terme de la barre de recherche
  
  showModal = false;
  isEditMode = false;
  userForm: User = this.resetForm();

  roleOptions = [
    { value: 'Styliste', label: 'Styliste' },
    { value: 'ResponsableMarketing', label: 'Responsable Marketing' },
    { value: 'Ingenieurtextile', label: 'Ingénieur Textile' },
    { value: 'ResponsableAchat', label: 'Responsable Achat' },
    { value: 'ResponsableQualite', label: 'Responsable Qualité' },
    { value: 'Admin', label: 'Admin' }
  ];

  constructor(
    private userService: UserService,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers() {
    this.userService.getUsers().subscribe({
      next: (res) => {
        this.users = res;
        this.filterByRole(); // On applique le filtre après chargement
      },
      error: (err) => console.error('Erreur chargement:', err)
    });
  }

  // --- LOGIQUE DE RECHERCHE ---
  filterByRole() {
    if (!this.searchTerm.trim()) {
      this.filteredUsers = [...this.users];
    } else {
      const term = this.searchTerm.toLowerCase();
      this.filteredUsers = this.users.filter(u => 
        this.getRoleName(u).toLowerCase().includes(term)
      );
    }
  }

  getRoleName(u: any): string {
    const brute = u.role !== undefined ? u.role : u.Role;
    if (brute === undefined || brute === null || Number.isNaN(brute)) {
      return 'Non défini';
    }
    const roleString = String(brute).trim();
    const option = this.roleOptions.find(r => 
      r.value.toLowerCase() === roleString.toLowerCase()
    );
    return option ? option.label : roleString;
  }

  onLogout() {
    if (confirm('Voulez-vous vraiment vous déconnecter ?')) {
      this.authService.logout();
      this.router.navigate(['/login']);
    }
  }

  resetForm(): User {
    return { nom: '', email: '', motDePasse: '', role: '', actif: true };
  }

  openAdd() { 
    this.isEditMode = false; 
    this.userForm = this.resetForm(); 
    this.showModal = true; 
  }

  openEdit(user: User) { 
    this.isEditMode = true; 
    this.userForm = { ...user }; 
    this.showModal = true; 
  }

  save() {
    const request = this.isEditMode 
      ? this.userService.updateUser(this.userForm) 
      : this.userService.createUser(this.userForm);

    request.subscribe(() => { 
      this.showModal = false; 
      this.loadUsers(); 
    });
  }

  delete(id: number) {
    if (confirm('Supprimer cet utilisateur ?')) {
      this.userService.deleteUser(id).subscribe(() => this.loadUsers());
    }
  }
}