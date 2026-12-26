# Architecte IA - Générateur Interactif de Diagrammes (Blazor Auto & Gemini)

Une application web interactive développée avec **.NET / Blazor Auto** et l'API **Google Gemini** permettant de transformer des descriptions en langage naturel en diagrammes d'architecture et de processus modifiables en temps réel.

![alt text](image.png)

---

## Aperçu des fonctionnalités

* **Génération Text-to-Diagram par IA :** Création automatique de diagrammes de flux (*Flowchart*), de séquence (*Sequence*), de bases de données (*ERD*) et de classes (*Class Diagram*) via le modèle `gemini-3.5-flash-lite`.
* **Édition et rendu en temps réel :** Modification directe du code généré avec mise à jour instantanée du rendu vectoriel grâce à **Mermaid.js**.
* **Exemples en un clic :** Scénarios pré-configurés pour tester rapidement différents cas d'usage techniques.
* **Exportation 100 % côté client :** Téléchargement des schémas au format vectoriel (**SVG**) ou image haute résolution (**PNG** via rendu `<canvas>`).

---

## Architecture Technique

Ce projet démontre la mise en œuvre des bonnes pratiques d'une solution **Blazor Web App en mode de rendu hybride (`InteractiveAuto`)** découpée en trois projets :

1. **`DiagramAI.Server` (ASP.NET Core) :**
   * Héberge les composants initiaux (SSR) et expose une API REST sécurisée (`DiagramController`).
   * Gère la communication serveur-à-serveur avec l'API Google AI Studio afin de ne jamais exposer la clé API côté client.
2. **`DiagramAI.Client` (Blazor WebAssembly) :**
   * Exécute l'interface utilisateur interactive (Bootstrap 5) directement dans le navigateur pour une fluidité sans latence.
   * Pilote le rendu des graphiques et la génération des fichiers d'export via **JavaScript Interop (`IJSRuntime`)**.
3. **`DiagramAI.Shared` :**
   * Contient les DTOs (`DiagramRequest`, `DiagramResponse`) et l'abstraction `IDiagramService`.
   * Permet l'injection de dépendances polymorphe (`ServerDiagramService` côté serveur vs `ClientDiagramService` côté WebAssembly) pour un basculement transparent lors du cycle de vie Blazor Auto.

---

## Stack Technique

* **Framework :** .NET / Blazor Web App (`InteractiveAuto`)
* **Intelligence Artificielle :** API REST Google Gemini (`gemini-3.5-flash-lite`) via `HttpClient` natif (zéro dépendance tierce)
* **Frontend & Visualisation :** Bootstrap 5, Mermaid.js v11, HTML5 Canvas API
* **Architecture :** Clean Service Abstraction, ASP.NET Core Web API Controllers

---

## Installation et Configuration Locale

### Prérequis
* [.NET SDK](https://microsoft.com) (version 8.0 ou supérieure)
* Une clé API gratuite générée depuis [Google AI Studio](https://google.com)

### Étapes de lancement
1. **Cloner le dépôt :**
   ```bash
   git clone https://github.com
   cd DiagramAI
   ```

2. **Configurer la clé API Gemini :**
   Dans le projet `DiagramAI.Server`, créez ou modifiez le fichier `appsettings.Development.json` (ignoré par Git) et ajoutez votre clé :
   ```json
   {
     "Gemini": {
       "ApiKey": "VOTRE_CLE_API_GEMINI"
     }
   }
   ```

3. **Démarrer l'application :**
   ```bash
   dotnet run --project DiagramAI.Server
   ```
   Ouvrez ensuite votre navigateur à l'adresse locale indiquée dans le terminal et accédez à `/diagram-generator`.

---

## Pistes d'évolution
* Ajout d'un mode sombre synchronisé entre Bootstrap et le thème Mermaid.
* Sauvegarde de l'historique des diagrammes dans le `localStorage` du navigateur.
* Génération de diagrammes à partir de l'upload d'un fichier de code source C# existant.
