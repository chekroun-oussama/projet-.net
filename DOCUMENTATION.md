# Comprendre le projet (partie .NET)

Ce document explique comment le backend est construit, le rôle de chaque fichier et les notions utilisées.

## Sommaire

1. [Le projet en bref](#1-le-projet-en-bref)
2. [Le trajet d'une requête](#2-le-trajet-dune-requête)
3. [La structure des fichiers](#3-la-structure-des-fichiers)
4. [Le démarrage : Program.cs](#4-le-démarrage--programcs)
5. [Les modèles](#5-les-modèles)
6. [La base de données](#6-la-base-de-données)
7. [Les routes](#7-les-routes)
8. [Les calculs](#8-les-calculs)
9. [Tableaux, List et LINQ](#9-tableaux-list-et-linq)
10. [La configuration](#10-la-configuration)
11. [Les tests](#11-les-tests)
12. [Comment le projet a été construit](#12-comment-le-projet-a-été-construit)
13. [Questions possibles](#13-questions-possibles)
14. [Si on vous demande une modification](#14-si-on-vous-demande-une-modification)
15. [Les limites du projet](#15-les-limites-du-projet)

---

## 1. Le projet en bref

C'est une **API web** écrite en C# avec **ASP.NET Core (.NET 10)**. Elle gère des étudiants, des matières et des notes, calcule des moyennes et établit un classement.

- Une **API** reçoit des requêtes HTTP et répond en **JSON**. Elle n'affiche pas de page.
- Les données sont dans **PostgreSQL**, lancé avec Docker.
- **Entity Framework Core** (EF Core) fait le lien entre les classes C# et les tables. C'est un **ORM** : on écrit du C#, il génère le SQL.
- L'interface React (dossier `frontend/`) est un programme séparé qui appelle cette API.

Le projet s'appelle `HelloApi` parce qu'il a commencé comme une API « Hello World ».

## 2. Le trajet d'une requête

```
Navigateur ──HTTP──▶ Endpoints ──▶ AppDbContext (EF Core) ──SQL──▶ PostgreSQL
                         │
                         └──▶ Services/CalculMoyennes (moyennes, classement)
```

Exemple avec `GET /classement` :

1. La route définie dans `ResultatEndpoints.cs` reçoit la requête.
2. Elle lit les étudiants, les notes et les matières avec `AppDbContext`.
3. Elle donne ces trois listes à `CalculMoyennes.Classement`.
4. Le résultat (une liste) est converti automatiquement en JSON.

## 3. La structure des fichiers

| Fichier | Rôle |
|---|---|
| `Program.cs` | Point de départ : configure et lance l'application |
| `HelloApi.csproj` | Fiche du projet : version de .NET et paquets NuGet |
| `Models/Etudiant.cs`, `Matiere.cs`, `Note.cs` | Les trois objets du projet (une classe = une table) |
| `Data/AppDbContext.cs` | La porte d'accès à la base de données |
| `Data/DonneesDemo.cs` | Remplit une base vide avec des exemples |
| `Endpoints/EtudiantEndpoints.cs` | Routes des étudiants |
| `Endpoints/MatiereEndpoints.cs` | Routes des matières |
| `Endpoints/NoteEndpoints.cs` | Routes des notes |
| `Endpoints/ResultatEndpoints.cs` | Routes des moyennes et du classement |
| `Endpoints/Validation.cs` | Vérifie les données reçues |
| `Services/CalculMoyennes.cs` | Toute la logique de calcul |
| `appsettings.json`, `appsettings.Development.json` | Réglages (niveau des journaux) |
| `Properties/launchSettings.json` | Adresse et environnement utilisés par `dotnet run` |
| `docker-compose.yml`, `.env.example` | PostgreSQL dans Docker |
| `requetes.http` | Exemples de requêtes à essayer |
| `tests/HelloApi.Tests/` | Tests unitaires des calculs |

Cette séparation a un but : les **modèles** décrivent les données, les **endpoints** gèrent le HTTP, le **service** fait les calculs.

## 4. Le démarrage : Program.cs

Le fichier se lit de haut en bas.

**a) Préparer l'application**

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
var app = builder.Build();
```

- `builder` rassemble la configuration et les services.
- `AddDbContext` enregistre la base de données pour l'**injection de dépendances** : quand une route demande un `AppDbContext`, ASP.NET le crée et le lui donne. Il y en a un nouveau pour chaque requête (durée de vie *scoped*).
- `UseNpgsql` indique qu'on utilise PostgreSQL.
- La chaîne de connexion nommée `Default` contient l'adresse, la base, l'utilisateur et le mot de passe.

**b) Créer les tables**

```csharp
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (app.Environment.IsDevelopment())
        DonneesDemo.Ajouter(db);
}
```

- Au démarrage il n'y a pas encore de requête, on crée donc un *scope* à la main pour obtenir le `AppDbContext`.
- `EnsureCreated()` crée les tables si la base n'en a aucune. Sinon il ne fait rien.
- En développement, on ajoute les données de démonstration.

**c) Déclarer les routes et lancer**

`app.MapEtudiants()`, `app.MapMatieres()`, etc. sont des **méthodes d'extension** (le mot `this` devant le premier paramètre). Elles permettent de ranger les routes dans plusieurs fichiers. `app.Run()` démarre le serveur web (Kestrel).

## 5. Les modèles

```csharp
public class Note
{
    public int Id { get; set; }
    public int EtudiantId { get; set; }
    public int MatiereId { get; set; }

    [Range(0, 20)]
    public double Valeur { get; set; }

    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}
```

- `{ get; set; }` : une **propriété** que l'on peut lire et modifier.
- `Id` : EF Core le reconnaît comme **clé primaire** grâce à son nom.
- `EtudiantId` et `MatiereId` : **clés étrangères** vers les deux autres tables.
- `[Range]` et `[Required]` sont des **attributs** : des règles de validation.
- `DateOnly` : une date sans heure. Par défaut, celle du jour.

Relations : un étudiant a plusieurs notes, une matière a plusieurs notes, une note appartient à un seul étudiant et à une seule matière.

## 6. La base de données

### AppDbContext

- Chaque `DbSet<T>` représente une table : `Etudiants`, `Matieres`, `Notes`.
- `OnModelCreating` ajoute les règles :
  - `HasIndex(...).IsUnique()` : deux étudiants ne peuvent pas avoir le même matricule, ni deux matières le même nom.
  - `HasOne(...).WithMany().HasForeignKey(...)` : déclare les clés étrangères. Comme elles sont obligatoires, supprimer un étudiant ou une matière supprime aussi ses notes (**suppression en cascade**).

### Les opérations EF Core utilisées

| Code C# | Équivalent SQL |
|---|---|
| `db.Etudiants.ToListAsync()` | `SELECT` |
| `db.Etudiants.FindAsync(id)` | `SELECT ... WHERE Id = id` |
| `.Where(...)`, `.OrderBy(...)` | `WHERE`, `ORDER BY` |
| `.AnyAsync(...)` | `SELECT EXISTS(...)` |
| `db.Etudiants.Add(e)` | `INSERT` |
| modifier une propriété d'un objet lu | `UPDATE` |
| `db.Etudiants.Remove(e)` | `DELETE` |
| `SaveChangesAsync()` | envoie réellement les changements |

`Add`, `Remove` et les modifications restent en mémoire tant que `SaveChangesAsync()` n'est pas appelé.

### Données de démonstration

`DonneesDemo` ne fait rien s'il existe déjà un étudiant ou une matière. Sinon, il ajoute 3 étudiants et 3 matières, enregistre (pour obtenir les identifiants), puis ajoute 9 notes avec deux boucles `for` sur un **tableau de tableaux** `double[][]`.

### Docker

`docker-compose.yml` lance PostgreSQL 17. `ports` relie le port 5432 de la machine à celui du conteneur. Le **volume** `notes-data` conserve les données quand le conteneur s'arrête. Les identifiants viennent du fichier `.env`, qui n'est pas envoyé sur Git.

## 7. Les routes

Le projet utilise les **Minimal API** : une route = une méthode HTTP, une adresse et une fonction.

```csharp
app.MapGet("/etudiants/{id}", async (int id, AppDbContext db) => ...);
```

ASP.NET remplit les paramètres tout seul : `id` vient de l'adresse, un objet comme `Etudiant` vient du JSON envoyé, `AppDbContext` vient de l'injection de dépendances.

| Méthode | Route | Rôle | Fichier |
|---|---|---|---|
| GET | `/` | Répond « Hello World » | `Program.cs` |
| GET, POST | `/etudiants` | Lister, ajouter | `EtudiantEndpoints` |
| GET, PUT, DELETE | `/etudiants/{id}` | Consulter, modifier, supprimer | `EtudiantEndpoints` |
| GET, POST | `/matieres` | Lister, ajouter | `MatiereEndpoints` |
| PUT, DELETE | `/matieres/{id}` | Modifier, supprimer | `MatiereEndpoints` |
| GET | `/etudiants/{id}/notes` | Notes d'un étudiant | `NoteEndpoints` |
| POST | `/notes` | Ajouter une note | `NoteEndpoints` |
| PUT, DELETE | `/notes/{id}` | Modifier, supprimer | `NoteEndpoints` |
| GET | `/etudiants/{id}/moyenne` | Moyennes d'un étudiant | `ResultatEndpoints` |
| GET | `/matieres/{id}/moyenne` | Moyenne d'une matière | `ResultatEndpoints` |
| GET | `/classement` | Classement | `ResultatEndpoints` |
| GET | `/promotion/moyenne` | Moyenne de la promotion | `ResultatEndpoints` |

### Les codes de réponse

| Code | Méthode C# | Signification |
|---|---|---|
| 200 | `Results.Ok` | Réussi |
| 201 | `Results.Created` | Créé |
| 204 | `Results.NoContent` | Supprimé, rien à renvoyer |
| 400 | `Results.BadRequest` | Données invalides |
| 404 | `Results.NotFound` | Introuvable |
| 409 | `Results.Conflict` | Doublon (matricule ou nom) |

### Exemple : ajouter un étudiant (POST)

1. Valider les données, sinon 400.
2. Vérifier que le matricule n'existe pas, sinon 409.
3. Mettre `Id = 0` pour que la base choisisse l'identifiant.
4. `Add` puis `SaveChangesAsync`.
5. Répondre 201 avec l'étudiant créé.

La modification (PUT) suit la même logique, en cherchant d'abord l'étudiant (404 sinon). Pour une note, le PUT ne change que la valeur et la date.

### La validation

`Validation.Erreur` utilise `Validator.TryValidateObject` pour vérifier les attributs du modèle. Elle renvoie le premier message d'erreur, ou `null` si tout est correct. La syntaxe `is string erreur` signifie : « si le résultat n'est pas null, le ranger dans `erreur` ».

### async et await

Lire la base prend du temps. Avec `await`, le serveur peut traiter d'autres requêtes pendant l'attente. Une fonction qui utilise `await` est marquée `async`.

## 8. Les calculs

Tout est dans `Services/CalculMoyennes.cs`. La classe est `static` et ne touche jamais à la base : elle reçoit des données et renvoie un résultat. C'est ce qui la rend facile à tester.

Deux **records** (classes courtes faites pour transporter des données) décrivent les résultats : `MoyenneMatiere` et `LigneClassement`.

### Moyenne(double[] valeurs)

Renvoie la moyenne d'un tableau, arrondie à 2 décimales, ou `null` s'il est vide. Le `?` dans `double?` veut dire « peut être null ».

### ParMatiere(notes, matieres)

1. `GroupBy` regroupe les notes par matière.
2. Pour chaque groupe, on retrouve la matière avec `First`.
3. On met les valeurs dans un tableau et on calcule `Average`.
4. On trie par nom de matière.

### Generale(moyennes)

Moyenne pondérée :

```
moyenne générale = somme(moyenne × coefficient) / somme(coefficients)
```

Avec les données de démonstration, pour Sara : (15×3 + 17×4 + 14×2) / (3+4+2) = 141 / 9 = **15,67**.

### Classement(etudiants, notes, matieres)

1. Pour chaque étudiant, calculer sa moyenne générale.
2. Retirer les étudiants sans note.
3. Trier par moyenne décroissante, puis par nom.
4. Rang = 1 + nombre d'étudiants ayant une meilleure moyenne.

Ainsi deux ex aequo ont le même rang : 1, 2, 2, 4.

### Deux moyennes à ne pas confondre

- `/matieres/{id}/moyenne` : moyenne de **toutes les notes** de la matière.
- `/promotion/moyenne` : moyenne des **moyennes générales** des étudiants.

## 9. Tableaux, List et LINQ

| Notion | Définition | Exemple dans le projet |
|---|---|---|
| Tableau `T[]` | Taille fixe | `double[] valeurs` dans `ParMatiere` et `ResultatEndpoints` |
| `List<T>` | Taille variable (`Add`, `Count`) | `List<Note>`, `List<Etudiant>`, le classement |
| LINQ | Requêtes sur des collections | voir ci-dessous |

| Méthode LINQ | Ce qu'elle fait |
|---|---|
| `Where` | Filtrer |
| `Select` | Transformer chaque élément |
| `OrderBy`, `OrderByDescending`, `ThenBy` | Trier |
| `GroupBy` | Regrouper |
| `Average`, `Sum`, `Count` | Calculer |
| `First`, `FirstOrDefault` | Prendre le premier élément |
| `Any` | Y a-t-il au moins un élément ? |
| `ToList`, `ToArray` | Exécuter la requête et garder le résultat |

Une requête LINQ n'est **exécutée** que lorsqu'on lit son résultat (`ToList`, `Count`, `foreach`...). Sur un `DbSet`, elle est traduite en SQL. Sur une `List`, elle s'exécute en mémoire.

## 10. La configuration

- **`HelloApi.csproj`** : `net10.0` est la version visée. `Nullable` signale les risques de `null`. `ImplicitUsings` ajoute les `using` courants. Le seul paquet est `Npgsql.EntityFrameworkCore.PostgreSQL` (EF Core pour PostgreSQL). Les dossiers `tests` et `frontend` sont exclus de l'API.
- **User secrets** : la chaîne de connexion est enregistrée en dehors du dossier du projet, avec `dotnet user-secrets set`. Le mot de passe n'est donc pas sur GitHub. Ces secrets sont lus en environnement `Development` seulement.
- **`launchSettings.json`** : `dotnet run` utilise http://localhost:5106 et l'environnement `Development`.

Les commandes d'installation sont dans le [README](README.md).

## 11. Les tests

Les tests utilisent **xUnit**. `[Fact]` marque un test, `Assert` vérifie le résultat.

| Test | Ce qu'il vérifie |
|---|---|
| `Moyenne_sans_note_est_null` | Un tableau vide donne `null` |
| `Moyenne_generale_tient_compte_des_coefficients` | (12×3 + 16×1) / 4 = 13 |
| `Classement_gere_les_ex_aequo_et_les_etudiants_sans_note` | Rangs 1, 2, 2, 4 et étudiant sans note absent |

```bash
dotnet test tests/HelloApi.Tests
```

Ces tests n'ont pas besoin de la base de données.

## 12. Comment le projet a été construit

1. API « Hello World ».
2. PostgreSQL avec Docker Compose.
3. Modèles et connexion avec EF Core.
4. Routes des étudiants, des matières, puis des notes.
5. Calcul des moyennes et du classement, puis leurs routes.
6. Données de démonstration et tests.
7. Interface React.

L'historique Git (`git log`) montre ces étapes.

## 13. Questions possibles

**Pourquoi une API et pas une application console ?**
Pour séparer la logique de l'interface : l'interface React, ou un autre programme, peut utiliser la même API.

**Qu'est-ce qu'Entity Framework Core ?**
Un ORM. Il associe les classes aux tables et traduit le LINQ en SQL.

**Qu'est-ce que l'injection de dépendances ?**
Au lieu de créer soi-même un objet (`new AppDbContext(...)`), on le déclare en paramètre et ASP.NET le fournit.

**Différence entre tableau et `List<T>` ?**
Un tableau a une taille fixe. Une liste peut grandir ou diminuer.

**Comment évitez-vous les injections SQL ?**
EF Core envoie les valeurs comme des paramètres, pas collées dans le texte SQL.

**Comment sont gérés les ex aequo ?**
Le rang est 1 + le nombre d'étudiants avec une moyenne strictement supérieure.

**Que se passe-t-il si on supprime un étudiant ?**
Ses notes sont supprimées aussi (cascade).

**Pourquoi la connexion n'est-elle pas dans `appsettings.json` ?**
Ce fichier est sur Git. Le mot de passe serait visible.

**Différence entre `EnsureCreated` et les migrations ?**
`EnsureCreated` crée les tables une fois. Les migrations gardent l'historique des changements et modifient une base existante sans la vider.

**Pourquoi le calcul est-il dans un service ?**
Pour ne pas mélanger HTTP et calculs, réutiliser le code et le tester sans base de données.

## 14. Si on vous demande une modification

**Ajouter une route** (exemple : la meilleure note d'une matière), dans `ResultatEndpoints.MapResultats` :

```csharp
app.MapGet("/matieres/{id}/meilleure-note", async (int id, AppDbContext db) =>
{
    var meilleure = await db.Notes
        .Where(n => n.MatiereId == id)
        .MaxAsync(n => (double?)n.Valeur);   // null s'il n'y a aucune note

    return new { meilleure };
});
```

**Ajouter un champ** (exemple : l'email d'un étudiant) :

1. Ajouter la propriété dans `Models/Etudiant.cs`.
2. La copier dans la route PUT de `EtudiantEndpoints.cs`.
3. Recréer la base : `docker compose down -v` puis `docker compose up -d` (**efface les données**).
4. Ajouter le champ dans `frontend/src/pages/Etudiants.jsx`.

**Changer une règle** (exemple : notes sur 100) : modifier `[Range(0, 20)]` dans `Models/Note.cs`, puis les limites dans `frontend/src/pages/Notes.jsx`.

## 15. Les limites du projet

À connaître si on vous demande « que pourrait-on améliorer ? » :

- Connexion simple : un seul utilisateur, défini dans la configuration (`Utilisateur:NomUtilisateur` et `Utilisateur:MotDePasse`), sans table d'utilisateurs ni rôles. Le mot de passe est comparé tel quel, sans hachage.
- Pas de migrations.
- `/classement` charge toutes les notes en mémoire : suffisant pour une classe, pas pour des milliers d'étudiants.
- Les messages de validation des attributs sont en anglais.
- Les tests couvrent les calculs, pas les routes.
