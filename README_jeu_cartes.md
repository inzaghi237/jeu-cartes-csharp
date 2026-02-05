# Jeu de Cartes en C# (Type 8 Américain)

## Description

Application console en C# implémentant un jeu de cartes multijoueur avec des règles spéciales similaires au "8 Américain" ou "UNO". Le projet démontre une architecture orientée objet bien structurée avec gestion de la logique de jeu, stratégies automatiques pour les joueurs, et règles de cartes spéciales.

## Objectifs

- Développer un jeu de cartes complet en C# avec POO avancée
- Implémenter une architecture modulaire et extensible
- Gérer la logique de jeu complexe avec règles spéciales
- Utiliser des structures de données appropriées (Stack, List)
- Créer une IA basique pour le jeu automatique des joueurs

## Règles du Jeu

### Principe de Base
- Jeu de 52 cartes classiques (4 couleurs × 13 valeurs)
- 2 à N joueurs
- Objectif : Se débarrasser de toutes ses cartes en premier
- Un joueur doit jouer une carte de même **couleur** ou **valeur** que la carte du dessus du dépôt

### Cartes Spéciales

| Carte | Effet | Description |
|-------|-------|-------------|
| **Valet** | Change couleur | Le joueur choisit la nouvelle couleur à jouer |
| **Dix** | Inverse sens | Change le sens de rotation (horaire ↔ anti-horaire) |
| **Sept** | Piocher 2 | Le joueur suivant pioche 2 cartes (sauf s'il joue un 7) |
| **As** | Passe tour | Le joueur suivant est bloqué pour ce tour |

### Système de Points
Les cartes ont des valeurs en points pour déterminer les scores :
- **As** : 11 points
- **Roi, Dame, Valet** : 2 points chacun
- **Autres cartes** : Valeur nominale (2-10 points)

Le gagnant est celui qui atteint **0 point** en premier (toutes les cartes jouées).

## Architecture du Projet

### Structure des Classes

```
┌─────────────────┐
│    Program.cs   │  ← Point d'entrée
└────────┬────────┘
         │
         ▼
┌─────────────────┐
│ JeuxDePeche.cs  │  ← Contrôleur principal
└────────┬────────┘
         │
         ├─────────────────────────┐
         ▼                         ▼
┌─────────────────┐      ┌──────────────────┐
│ TableDeJeu.cs   │◄─────┤  Joueur.cs       │
└────────┬────────┘      └────────┬─────────┘
         │                        │
         ├──────────┬─────────    │
         ▼          ▼             ▼
┌──────────────┐ ┌──────────┐ ┌──────────┐
│PileDePioche  │ │PileDepot │ │Personne  │
└──────────────┘ └──────────┘ └──────────┘
         │          │
         ▼          ▼
┌──────────────────────────┐
│   PaireDeCartes.cs       │
└──────────────────────────┘
         │
         ▼
┌──────────────────────────┐
│      Carte.cs            │
│  (Valeur + Couleur)      │
└──────────────────────────┘
```

### Description des Classes

#### Modèle de Données
- **`Carte.cs`** : Structure représentant une carte (valeur, couleur)
- **`Couleur.cs`** : Énumération des 4 couleurs (Trèfle, Carreau, Cœur, Pique)
- **`Valeur.cs`** : Énumération des 13 valeurs (As à Roi)

#### Entités
- **`Personne.cs`** : Classe de base (nom, prénom, ID unique via GUID)
- **`Joueur.cs`** : Hérite de Personne, gère la main et l'IA de jeu
  - Main de cartes (`List<Carte>`)
  - Stratégie de jeu automatique
  - Calcul des points
  - Logique de décision (quelle carte jouer)

#### Gestion des Cartes
- **`PaireDeCartes.cs`** : Jeu complet de 52 cartes
  - Génération du paquet
  - Mélange aléatoire
  - Distribution des cartes

- **`PileDePioche.cs`** : Pile de cartes à piocher (`Stack<Carte>`)
  - Pioche de cartes
  - Réinitialisation depuis le dépôt

- **`PileDeDepot.cs`** : Pile de cartes jouées (`Stack<Carte>`)
  - Ajout de cartes jouées
  - Consultation de la carte du dessus
  - Réinitialisation de la pioche

#### Logique de Jeu
- **`TableDeJeu.cs`** : Orchestre la table de jeu
  - Initialisation (pioche, dépôt, distribution)
  - Mise à jour de l'état du jeu
  - Gestion de la réinitialisation

- **`JeuxDePeche.cs`** : Moteur principal du jeu
  - Boucle de jeu principale
  - Gestion du tour par tour
  - Application des règles spéciales
  - Détection de victoire
  - Utilisation de **delegates** pour le sens de jeu

## Technologies & Concepts Utilisés

### Langage & Framework
- **C# 10+** (.NET 6/7)
- **Console Application**

### Concepts de Programmation Orientée Objet
- **Héritage** : `Joueur` hérite de `Personne`
- **Encapsulation** : Propriétés privées avec accesseurs
- **Polymorphisme** : Override de `ToString()`
- **Abstraction** : Séparation des responsabilités

### Structures de Données
- **`List<T>`** : Stockage de la main des joueurs, liste de joueurs
- **`Stack<T>`** : Piles LIFO pour pioche et dépôt (comportement naturel des cartes)
- **`Enum`** : Types énumérés pour Couleur et Valeur

### Fonctionnalités C# Avancées
- **LINQ** : 
  - `Where()` : Filtrage des cartes jouables
  - `OrderBy()` : Mélange aléatoire, tri
  - `Sum()` : Calcul du total de points
  - `Count()` : Comptage de cartes
  - `First()` : Sélection de stratégie

- **Delegates** : Gestion dynamique du sens de jeu
  ```csharp
  delegate void Mydeleg(int p);
  Mydeleg suivant = avancer;  // Pointeur de fonction
  ```

- **GUID** : Identifiants uniques pour chaque joueur
- **Random** : Génération aléatoire (mélange, ordre des joueurs)
- **Exceptions** : `InvalidOperationException` pour pile vide

### Patrons de Conception
- **Separation of Concerns** : Chaque classe a une responsabilité unique
- **Strategy Pattern** : IA de sélection de cartes dans `Joueur`
- **State Pattern** : Gestion de l'état du jeu (actif/terminé)

## Utilisation

### Prérequis
- **.NET SDK 6.0+** ([Télécharger](https://dotnet.microsoft.com/download))
- Visual Studio 2022, VS Code, ou Rider

### Compilation
```bash
dotnet build
```

### Exécution
```bash
dotnet run
```

### Configuration du Jeu
Modifier dans `Program.cs` :
```csharp
// Créer les joueurs
var joueurs = new List<Joueur>
{
    new Joueur("Dupont", "Alice"),
    new Joueur("Martin", "Bob"),
    new Joueur("Durand", "Charlie"),
    new Joueur("Bernard", "Diana")
};

// Lancer le jeu (4 joueurs, 7 cartes chacun)
var jeu = new JeuxDePeche(joueurs, 7);
jeu.Lancer();
```

## Exemple de Partie

```
... L'ordre de passation est le suivant: 
 numéro 1 Alice    numéro 2 Bob    numéro 3 Charlie    numéro 4 Diana
    .......... Début de la partie...........

 - La carte du dessus est Sept de Cœur 

 -=-- Alice a joué Sept de Trèfle 
 -=-- Bob a pioché 2 cartes 
 -=-- Charlie a joué Huit de Trèfle 
 -=-- Diana a joué Valet de Trèfle et a commandé Carreau 
 -=-- Alice a pioché une carte 
 -=-- Bob a joué Dix de Carreau 
 [Sens inversé]
 -=-- Alice a joué As de Carreau 
 -=-- Diana est bloqué pour ce tour 
 -=-- Charlie a joué Roi de Carreau 
 ...


      -=--=---=--- Alice a gagné la partie !!!!
      -=--=---Alice finit avec 0 points !!!!
      -=--=---Bob finit avec 23 points !!!!
      -=--=---Charlie finit avec 15 points !!!!
      -=--=---Diana finit avec 31 points !!!!
```

## Stratégie de l'IA

L'IA implémentée dans `Joueur.cs` suit une stratégie simple mais efficace :

1. **Filtrage** : Identifier les cartes jouables (même couleur/valeur)
2. **Priorisation** : 
   - Jouer les cartes de plus haute valeur en points
   - Ordre de priorité : As (11) > Roi/Dame/Valet (2) > autres
3. **Optimisation Valet** : 
   - Choisir la couleur la plus représentée dans sa main
4. **Fallback** : Si aucune carte jouable → piocher

```csharp
public Carte strategieJeu()
{
    return main.OrderByDescending(c => pointCarte(c)).First();
}
```

## Structure des Fichiers

```
JeuDeCartes/
│
├── Carte.cs              # Structure de carte
├── Couleur.cs            # Énumération des couleurs
├── Valeur.cs             # Énumération des valeurs
├── Personne.cs           # Classe de base
├── Joueur.cs             # Joueur avec IA
├── PaireDeCartes.cs      # Jeu de 52 cartes
├── PileDePioche.cs       # Pile de pioche
├── PileDeDepot.cs        # Pile de dépôt
├── TableDeJeu.cs         # Orchestration de la table
├── JeuxDePeche.cs        # Moteur de jeu principal
├── Program.cs            # Point d'entrée
└── README.md             # Documentation
```

## Fonctionnalités Clés

### 1. Distribution Intelligente
- Mélange aléatoire du paquet
- Distribution équitable entre joueurs
- Ordre de jeu randomisé pour équité

### 2. Gestion Dynamique des Piles
- Réinitialisation automatique de la pioche depuis le dépôt
- Préservation de la dernière carte du dépôt
- Re-mélange lors du transfert

### 3. IA Automatique
- Chaque joueur joue automatiquement
- Stratégie de maximisation des points joués
- Choix intelligent de la couleur pour le Valet

### 4. Règles Spéciales Complexes
- **Chaînage de 7** : Un joueur peut éviter de piocher en jouant un 7
- **Inversion dynamique** : Le sens change à chaque 10
- **Blocage par As** : Passe le tour du joueur suivant

## Extensions Possibles

- [ ] Mode multijoueur réseau (TCP/IP)
- [ ] Interface graphique (WPF, Avalonia)
- [ ] Sauvegarde/chargement de parties
- [ ] Statistiques et historique des parties
- [ ] IA avec différents niveaux de difficulté
- [ ] Support de variantes de règles
- [ ] Mode tournoi
- [ ] Animations et effets sonores

## Concepts Pédagogiques

Ce projet illustre :
- **POO avancée** : Héritage, encapsulation, polymorphisme
- **Collections .NET** : List, Stack, énumérations
- **LINQ** : Requêtes sur collections
- **Delegates** : Programmation fonctionnelle en C#
- **Gestion d'état** : Machines à états pour le jeu
- **Algorithmes** : Stratégies de jeu, mélange de Fisher-Yates
- **Architecture logicielle** : Séparation des responsabilités

## Auteur

**FONE SIMO INZAGHI MERLIN**  


## Licence

Projet réalisé dans un cadre académique.

---

*Jeu de cartes en C# - Démonstration de POO et architecture logicielle*
