# 🚗 Location Voiture

**Louez la voiture qui vous convient !**

Location Voiture est une agence de location de véhicules. Ce projet est son application web de gestion et sa vitrine publique. Il est développé en **ASP.NET Core MVC (.NET 10)** avec **Entity Framework Core** et **SQL Server LocalDB**, dans le cadre du TP ASP.NET MVC (Séance 2).

## Fonctionnalités

- **Vitrine publique** (page d'accueil) : catalogue dynamique des véhicules chargé depuis la base de données, avec la catégorie, le tarif journalier et un badge de disponibilité (✓ Disponible / ✕ En location).
- **Gestion des catégories** : CRUD complet avec téléversement d'une photo stockée sur le disque (`wwwroot/uploads/categories/category_{Id}.ext`).
- **Gestion de la flotte** : CRUD complet des voitures, chacune rattachée à une catégorie (relation 1-N).

## Architecture

| Couche | Contenu |
|---|---|
| `Models/` | `CategoryVoiture` et `Voiture` (Data Annotations, relation 1-N) |
| `Data/` | `ApplicationDbContext` (tables `CategoriesVoitures` et `Voitures`) |
| `Repositories/` | Pattern Repository : `ICategoryVoitureRepository`, `IVoitureRepository` et leurs implémentations |
| `Controllers/` | `HomeController` (vitrine), `CategoryVoitureController`, `VoitureController` |
| `Views/` | Vues Razor + Bootstrap 5, thème repris du TP1 |
| `Migrations/` | `InitialCreateCategory`, `AddVoitureEntityAndRelation` |

Les contrôleurs n'accèdent jamais directement au `DbContext` : ils passent par les repositories, injectés via le conteneur d'injection de dépendances (`AddScoped`).

## Lancer le projet

1. Ouvrir `LocationVoitures.slnx` dans Visual Studio 2022.
2. Créer la base de données dans la console du gestionnaire de package :
   ```
   Update-Database
   ```
   ou en ligne de commande : `dotnet ef database update`
3. Lancer l'application (Ctrl+F5).

La chaîne de connexion se trouve dans `appsettings.json` (`(localdb)\mssqllocaldb`, base `LocationVoituresDb`).

## Captures d'écran

### Page d'accueil
![Page d'accueil](docs/screenshots/accueil.jpg)

### Catalogue dynamique
![Catalogue](docs/screenshots/catalogue.jpg)

### Gestion des catégories
![Catégories](docs/screenshots/categories.jpg)

### Gestion de la flotte
![Flotte](docs/screenshots/flotte.jpg)
