# Trajet RH — Suivi horodaté des dossiers de candidature

Application autonome permettant au service RH de sélectionner un dossier de
candidature individuel et de faire évoluer son état via un menu déroulant
(**En cours d'étude**, **Entretien planifié**, **Acceptée**, **Refusée**).
Chaque changement est **horodaté** et conservé dans un historique complet,
pour garder une trace fidèle de l'évolution du dossier.

- **Backend** : ASP.NET Core 8.0 Web API + Entity Framework Core (SQLite) + JWT
- **Frontend** : Vue 3 + Vite + Vue Router + Axios — identité visuelle dédiée (ardoise/indigo/ambre, typographie Lora + Inter + JetBrains Mono)

## Structure du projet

```
trajet-rh/
├── backend/
│   ├── Controllers/
│   │   ├── AuthController.cs         # POST /api/auth/login
│   │   └── CandidaturesController.cs # liste, détail + historique, changement d'état
│   ├── Models/
│   │   ├── Candidature.cs
│   │   ├── HistoriqueStatut.cs       # ligne d'historique horodatée
│   │   ├── StatutCandidature.cs
│   │   └── Utilisateur.cs
│   ├── Data/                         # DbContext + données de démonstration
│   ├── DTOs/
│   ├── Services/                     # hachage mot de passe, génération JWT
│   └── Program.cs
└── frontend/
    └── src/
        ├── views/
        │   ├── Connexion.vue
        │   ├── ListeDossiers.vue
        │   └── DetailDossier.vue     # sélection individuelle + changement d'état + chronologie
        ├── components/
        │   └── StatutBadge.vue
        └── services/
```

## Fonctionnalités

- Connexion RH / Admin (JWT)
- Liste de tous les dossiers de candidature avec leur état actuel
- **Page dossier individuel** :
  - Informations du candidat (nom, contact, poste, date de dépôt)
  - Menu déroulant pour choisir le nouvel état parmi : *En cours d'étude*, *Entretien planifié*, *Acceptée*, *Refusée*
  - **Chronologie complète et horodatée** de tous les changements d'état passés (date, heure, ancien état → nouvel état, et qui a fait le changement)
- Chaque changement d'état crée automatiquement une nouvelle ligne d'historique côté backend (`HistoriqueStatut`), jamais écrasée — la trace complète est conservée en base de données

## Prérequis

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)

## 1. Lancer le backend

```bash
cd backend
dotnet restore
dotnet run
```

API sur **http://localhost:5240** (Swagger : `http://localhost:5240/swagger`).

> 4 dossiers de démonstration avec un historique déjà riche (plusieurs changements d'état horodatés) sont chargés automatiquement au démarrage.

## 2. Lancer le frontend

Dans un **second terminal** :

```bash
cd frontend
npm install
npm run dev
```

Frontend sur **http://localhost:5177**

## 3. Tester

1. Ouvrez http://localhost:5177 → redirigé vers `/connexion`.
2. Connectez-vous :

   | Rôle  | Email               | Mot de passe |
   |-------|----------------------|--------------|
   | RH    | rh@technova.tn        | RH@2026      |
   | Admin | admin@technova.tn     | Admin@2026   |

3. Cliquez sur un dossier (ex. "Mehdi Gharbi" — déjà 3 étapes dans son historique).
4. Consultez la **chronologie** à droite : chaque étape passée, avec date/heure précise et l'auteur du changement.
5. À gauche, choisissez un nouvel état dans le menu déroulant → **"Enregistrer l'évolution"**.
6. Une nouvelle ligne apparaît immédiatement en haut de la chronologie, horodatée à l'instant présent.

## Notes techniques

- **Ports dédiés** : `5240` (API) et `5177` (frontend), différents des autres projets du dépôt.
- **Traçabilité** (`Controllers/CandidaturesController.ChangerStatut`) : à chaque changement, l'ancien état, le nouvel état, la date/heure exacte (`DateTime.UtcNow`) et le nom de l'utilisateur RH connecté (extrait du token JWT) sont enregistrés dans une nouvelle ligne de la table `HistoriqueStatuts` — l'historique n'est jamais écrasé, seulement complété.
- **Authentification** : JWT, mots de passe hachés en PBKDF2/SHA-256. Seuls les rôles RH et Admin peuvent consulter et modifier les dossiers (`[Authorize(Roles = "RH,Admin")]`).
