# 🏥 GestionInfirmerie

Application web de gestion de l'infirmerie en entreprise, permettant le suivi des **accidents de travail**, **incidents**, et **visites médicales** des employés.

## 📋 Fonctionnalités

- ✅ **Gestion des employés** (CRUD complet)
- 🚑 **Déclaration d'accidents** avec gravité, lieu, arrêt de travail
- ⚠️ **Déclaration d'incidents** (presqu'accidents, conditions dangereuses)
- 💙 **Suivi des visites médicales** (aptitude, médecin traitant, prochaine visite)
- 📊 **Tableau de bord** avec statistiques et graphiques par jour (réservé à l'administrateur)
- 🔐 **Authentification par rôles** (Admin / Infirmier)
- 🌙 **Mode sombre / clair**
- 🤖 **Chatbot d'aide** intégré pour guider les utilisateurs
- 📱 Interface responsive avec Bootstrap 5

## 🛠️ Technologies utilisées

- **Framework** : ASP.NET Core MVC (.NET 10.0)
- **Base de données** : SQL Server (LocalDB) avec Entity Framework Core
- **Authentification** : ASP.NET Core Identity
- **Frontend** : Bootstrap 5, Bootstrap Icons, Chart.js
- **IDE** : Visual Studio 2026

## 🚀 Installation et lancement

### Prérequis

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Visual Studio 2026 (ou VS Code avec l'extension C#)
- SQL Server LocalDB (inclus avec Visual Studio)

### Étapes

1. Cloner le dépôt :
```bash
   git clone https://github.com/TON-NOM-UTILISATEUR/GestionInfirmerie.git
```

2. Ouvrir `GestionInfirmerie.sln` dans Visual Studio.

3. Restaurer les packages NuGet (automatique à l'ouverture, ou manuellement) :
```bash
   dotnet restore
```

4. Appliquer les migrations pour créer la base de données :
```powershell
   Update-Database
```
   *(dans la Console du Gestionnaire de package)*

5. Lancer l'application avec **F5** ou :
```bash
   dotnet run
```

## 🔑 Comptes de test

| Rôle | Email | Mot de passe |
|------|-------|---------------|
| Admin | admin@infirmerie.com | Admin@2026 |
| Infirmier | infirmier@infirmerie.com | Infirmier@2026 |

*(Modifiables dans `Data/SeedData.cs`)*

## 📸 Aperçu

*(Tu peux ajouter des captures d'écran ici plus tard)*

## 👤 Auteur

**Majdi Romdhane**
Étudiant en Licence Informatique - ISSAT Mateur

## 📄 Licence

Projet académique - Tous droits réservés
