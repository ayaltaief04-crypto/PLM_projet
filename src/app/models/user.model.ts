export interface User {
  idUtilisateur?: number; // ? car optionnel lors de la création
  nom: string;
  email: string;
  motDePasse?: string;
  role: number; // Index de l'enum (0, 1, 2...)
  actif: boolean;
}