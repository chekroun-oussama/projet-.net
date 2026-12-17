# Gestion de notes d'étudiants

API web ASP.NET Core (.NET 10) pour gérer des étudiants, des matières et des notes, calculer les moyennes et établir un classement. Les données sont stockées dans PostgreSQL, exécuté avec Docker.

> **État actuel :** le backend et l'interface web sont terminés.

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
| Tableaux (`double[]`) | Les notes passées aux fonctions de calcul de moyenne |
| `List<T>` | Les listes d'étudiants, de notes et le classement en mémoire |
| LINQ | `Where`, `GroupBy`, `Select`, `Average`, `Sum`, `OrderByDescending` |

La logique de calcul sera placée dans un service séparé de la base de données, pour pouvoir la tester seule.

## 6. Structure prévue

```
├── Program.cs              # Configuration et démarrage
├── Models/                 # Etudiant, Matiere, Note
├── Data/                   # AppDbContext et données de démonstration
├── Services/               # Calcul des moyennes et classement
├── Endpoints/              # Routes de l'API
├── tests/                  # Tests des calculs
├── frontend/               # Interface React (Vite)
├── requetes.http           # Exemples de requêtes
├── docker-compose.yml      # PostgreSQL
└── .env.example            # Variables à copier dans .env
```

## 7. Routes prévues

| Méthode | Route | Rôle |
|---|---|---|
| POST | `/login` | Se connecter, renvoie un jeton (seule route ouverte avec `/`) |
| GET | `/moi` | Nom de l'utilisateur connecté |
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
| GET | `/promotion/moyenne` | Moyenne de la promotion |

Toutes les routes sauf `/` et `/login` demandent l'en-tête `Authorization: Bearer <jeton>`, sinon l'API répond `401`.

**Pagination :** `/etudiants`, `/matieres`, `/etudiants/{id}/notes` et `/classement` acceptent `?page=1&taille=10` (taille entre 1 et 100, 10 par défaut). La réponse devient alors :

```json
{ "elements": [ ... ], "total": 25, "page": 1, "taille": 10, "nombrePages": 3 }
```

Sans `page`, la route renvoie toute la liste (utilisé par les listes déroulantes). Dans le classement, les rangs sont calculés sur toute la promotion avant le découpage en pages.

## 8. Base de données avec Docker

- Image officielle `postgres`, avec une version fixée.
- Port exposé : `5432` sur la machine (à changer, par exemple en `5433`, s'il est déjà occupé).
- Volume Docker pour conserver les données après un redémarrage.
- Identifiants dans un fichier `.env`, non versionné. La chaîne de connexion de l'API est fournie par les *user secrets* de .NET, pour qu'aucun mot de passe ne soit dans Git.

## 9. Étapes

- [x] **1. Base de données :** écrire `docker-compose.yml` et `.env.example`, ajouter `.env` à `.gitignore`, démarrer PostgreSQL.
- [x] **2. Connexion :** installer les paquets EF Core et Npgsql, créer `AppDbContext`, configurer la chaîne de connexion.
- [x] **3. Modèles :** créer les trois classes et les tables.
- [x] **4. CRUD :** routes des étudiants, des matières et des notes, avec validation des données.
- [x] **5. Calculs :** service des moyennes et du classement (tableaux, `List<T>`, LINQ).
- [x] **6. Données de démonstration :** quelques étudiants, matières et notes.
- [x] **7. Tests :** tests unitaires des calculs (ex aequo, étudiant sans note), puis essai de chaque route.
- [x] **8. Documentation :** instructions d'installation et de lancement dans ce fichier.
- [x] **9. Connexion utilisateur :** route `/login` qui renvoie un jeton, routes protégées, page de connexion dans l'interface.
- [x] **10. Pagination :** paramètres `page` et `taille` sur les listes, boutons Précédent / Suivant dans l'interface.

## 10. Installation et lancement

Il faut le SDK .NET 10 et Docker Desktop.

```bash
# 1. Configurer et démarrer PostgreSQL
cp .env.example .env        # puis choisir un mot de passe dans .env
docker compose up -d

# 2. Donner la chaîne de connexion à l'API (même mot de passe que dans .env)
dotnet user-secrets set ConnectionStrings:Default "Host=localhost;Port=5432;Database=notesdb;Username=notes;Password=VOTRE_MOT_DE_PASSE" --project HelloApi.csproj

# 2 bis. Choisir le mot de passe de connexion de l'utilisateur "admin"
dotnet user-secrets set Utilisateur:MotDePasse "VOTRE_MOT_DE_PASSE_ADMIN" --project HelloApi.csproj

# 3. Lancer l'API sur http://localhost:5106
dotnet run --project HelloApi.csproj

# Lancer les tests
dotnet test tests/HelloApi.Tests
```

Au premier démarrage, les tables sont créées et, en mode développement, des données de démonstration sont ajoutées.

Le projet n'utilise pas de migrations. Après une modification des modèles, il faut recréer la base avec `docker compose down -v` puis `docker compose up -d` (**cela efface toutes les données**).

## 11. Interface web

Il faut Node.js. L'API doit être lancée (étape 3 ci-dessus), puis, dans un deuxième terminal :

```bash
cd frontend
npm install
npm run dev
```

Ouvrir ensuite http://localhost:5173 et se connecter avec `admin` et le mot de passe choisi à l'étape 2 bis. Le jeton est gardé dans le navigateur (`localStorage`) pendant une heure ; le bouton « Se déconnecter » le supprime. L'interface a quatre onglets : Étudiants, Matières, Notes et Classement.
