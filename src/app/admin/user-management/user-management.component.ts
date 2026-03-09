import { Component, OnInit } from '@angular/core';
import { UserService } from '../../services/user.service';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-user-management',
  templateUrl: './user-management.component.html',
  styleUrls: ['./user-management.component.scss']
})
export class UserManagementComponent implements OnInit {
  users: User[] = [];
  // Vos nouveaux rôles mis à jour
  roles = ['Designer', 'Responsable Marketing', 'Ingénieur Textile', 'Responsable Qualité', 'Admin', 'Responsable Achat'];
  
  showModal = false;
  isEditMode = false;
  userForm: User = this.resetForm();

  constructor(private userService: UserService) {}

  ngOnInit(): void {
  // On remplit manuellement la liste pour voir le résultat sans le backend
  this.users = [
    { idUtilisateur: 1, nom: 'Ahmed Ben Salah', email: 'ahmed@plm.tn', role: 4, actif: true },
    { idUtilisateur: 2, nom: 'Sonia Marketing', email: 'sonia@plm.tn', role: 1, actif: true },
    { idUtilisateur: 3, nom: 'Walid Achat', email: 'walid@plm.tn', role: 5, actif: false }
  ];

  // Garde la ligne suivante commentée tant que ton serveur .NET n'est pas lancé
  // this.loadUsers(); 
}

  loadUsers() { this.userService.getUsers().subscribe(res => this.users = res); }

  resetForm(): User { return { nom: '', email: '', motDePasse: '', role: 0, actif: true }; }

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
    if (this.isEditMode) {
      this.userService.updateUser(this.userForm).subscribe(() => { this.showModal = false; this.loadUsers(); });
    } else {
      this.userService.createUser(this.userForm).subscribe(() => { this.showModal = false; this.loadUsers(); });
    }
  }

  delete(id: number) {
    if (confirm('Supprimer cet utilisateur ?')) {
      this.userService.deleteUser(id).subscribe(() => this.loadUsers());
    }
  }
}
