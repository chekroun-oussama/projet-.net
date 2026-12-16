# Gestion de notes d'étudiants

API web ASP.NET Core (.NET 10) pour gérer des étudiants, des matières et des notes, calculer les moyennes et établir un classement. Les données sont stockées dans PostgreSQL, exécuté avec Docker.

> **État actuel :** seule l'API « Hello World » existe. Ce document décrit le plan à suivre.

## 1. Objectifs

- Ajouter, consulter, modifier et supprimer des étudiants, des matières et des notes.
- Calculer la moyenne d'un étudiant, d'une matière et de la promotion.
- Classer les étudiants par moyenne.
- Mettre en pratique les tableaux, `List<T>` et LINQ.

## 2. Technologies

| Élément | Choix |
|---|---|
| Langage et framework | C#, ASP.NET Core Minimal API (.NET 10) |
| Base de données | PostgreSQL dans Docker |
| Accès aux données | Entity Framework Core avec le fournisseur Npgsql |

## 3. Modèle de données

| Table | Champs | Règles |
|---|---|---|
| `Etudiants` | Id, Matricule, Nom, Prenom | Matricule unique |
| `Matieres` | Id, Nom, Coefficient | Nom unique, coefficient > 0 |
| `Notes` | Id, EtudiantId, MatiereId, Valeur, Date | Valeur entre 0 et 20 |

Un étudiant a plusieurs notes, et chaque note concerne une seule matière.

## 4. Règles de calcul

- **Moyenne d'une matière pour un étudiant :** moyenne simple de ses notes dans cette matière.
- **Moyenne générale :** somme des (moyenne matière × coefficient) divisée par la somme des coefficients des matières notées.
- **Classement :** par moyenne générale décroissante. Les ex aequo ont le même rang (1, 2, 2, 4).
- **Étudiant sans note :** pas de moyenne, et il n'apparaît pas dans le classement.

## 5. Utilisation des notions C#

| Notion | Où elle sert |
|---|---|
| Tableaux (`double[]`) | Les notes d'un étudiant passées à la fonction de calcul (moyenne, min, max) |
| `List<T>` | Les listes d'étudiants, de notes et le classement en mémoire |
| LINQ | `Where`, `GroupBy`, `Select`, `Average`, `Sum`, `OrderByDescending` |

La logique de calcul sera placée dans un service séparé de la base de données, pour pouvoir la tester seule.

## 6. Structure prévue

```
├── Program.cs              # Configuration et démarrage
├── Models/                 # Etudiant, Matiere, Note
├── Data/                   # AppDbContext et migrations
├── Services/               # Calcul des moyennes et classement
├── Endpoints/              # Routes de l'API
├── docker-compose.yml      # PostgreSQL
└── .env.example            # Variables à copier dans .env
```

## 7. Routes prévues

| Méthode | Route | Rôle |
|---|---|---|
| GET, POST | `/etudiants` | Lister, ajouter |
| GET, PUT, DELETE | `/etudiants/{id}` | Consulter, modifier, supprimer |
| GET, POST | `/matieres` | Lister, ajouter |
| PUT, DELETE | `/matieres/{id}` | Modifier, supprimer |
| POST | `/notes` | Ajouter une note |
| PUT, DELETE | `/notes/{id}` | Modifier, supprimer |
| GET | `/etudiants/{id}/notes` | Notes d'un étudiant |
| GET | `/etudiants/{id}/moyenne` | Moyenne par matière et générale |
| GET | `/matieres/{id}/moyenne` | Moyenne d'une matière |
| GET | `/classement` | Classement de la promotion |

## 8. Base de données avec Docker

- Image officielle `postgres`, avec une version fixée.
- Port exposé : `5432` sur la machine (à changer, par exemple en `5433`, s'il est déjà occupé).
- Volume Docker pour conserver les données après un redémarrage.
- Identifiants dans un fichier `.env`, non versionné. La chaîne de connexion de l'API est fournie par les *user secrets* de .NET, pour qu'aucun mot de passe ne soit dans Git.

## 9. Étapes

- [ ] **1. Base de données :** écrire `docker-compose.yml` et `.env.example`, ajouter `.env` à `.gitignore`, démarrer PostgreSQL.
- [ ] **2. Connexion :** installer les paquets EF Core et Npgsql, créer `AppDbContext`, configurer la chaîne de connexion.
- [ ] **3. Modèles :** créer les trois classes et la première migration.
- [ ] **4. CRUD :** routes des étudiants, des matières et des notes, avec validation des données.
- [ ] **5. Calculs :** service des moyennes et du classement (tableaux, `List<T>`, LINQ).
- [ ] **6. Données de démonstration :** quelques étudiants, matières et notes.
- [ ] **7. Tests :** tests unitaires des calculs (ex aequo, étudiant sans note), puis essai de chaque route.
- [ ] **8. Documentation :** instructions d'installation et de lancement dans ce fichier.
