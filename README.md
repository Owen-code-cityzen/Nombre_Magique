# 🔮 Nombre magique — deviner un nombre

![C#](https://img.shields.io/badge/C%23-512BD4?logo=csharp&logoColor=white) ![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white) ![Console](https://img.shields.io/badge/Interface-Console-333333)

[Français](#français) · [English](#english) · [Profil GitHub / GitHub profile](https://github.com/Owen-code-cityzen)

## Français

Un petit jeu de console pour pratiquer les conditions et les boucles : il faut retrouver un nombre secret tiré entre 1 et 10.

### Fonctionnalités

- Indique si le nombre secret est supérieur ou inférieur à la proposition.
- Redemande un entier situé entre 1 et 10 lorsque la saisie est invalide ou hors limites.
- Compte les propositions valides jusqu’à la bonne réponse et affiche ce nombre comme score.

### Technologies et prérequis

C# et .NET 8 ; aucune dépendance NuGet externe déclarée. Installer le [SDK .NET 8](https://dotnet.microsoft.com/download/dotnet/8.0) et Git.

### Installation et exécution

```bash
git clone https://github.com/Owen-code-cityzen/Nombre_Magique.git
cd "Nombre_Magique/Nombre_Magique"
dotnet run --project "Nombre_Magique.csproj"
```



### Exemple en console

Extrait illustratif : les valeurs aléatoires et les saisies varient.

```text
Bienvenue dans le jeu du nombre magique!
Veuillez entrer un nombre entre 1 et 10
5
Le nombre magique est supérieur a 5
Veuillez entrer un nombre entre 1 et 10
7
Félicitation,vous avez gagné en 2 essais
Votre score est de 2
```

### Structure du projet

```text
├── Nombre_Magique.sln
├── Nombre_Magique/
│   ├── Nombre_Magique.csproj
│   └── Program.cs
└── README.md
```

### Concepts mis en pratique

Boucles `while`, conditions, méthodes, `Random`, validation et exceptions.

### Perspectives d’amélioration

Ajouter des tests, un mode rejouer et des plages de nombres configurables ; distinguer plus clairement score et nombre de tentatives.

---

## English

A small console game for practising conditionals and loops: guess a secret number drawn from 1 to 10.

### Features

- Indicates whether the secret number is higher or lower than the guess.
- Requests another integer between 1 and 10 when input is invalid or out of range.
- Counts valid guesses until the correct answer and displays that count as the score.

### Technologies and prerequisites

C# and .NET 8; no external NuGet package is declared. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and Git.

### Installation and execution

```bash
git clone https://github.com/Owen-code-cityzen/Nombre_Magique.git
cd "Nombre_Magique/Nombre_Magique"
dotnet run --project "Nombre_Magique.csproj"
```



### Console example

Illustrative excerpt: random values and inputs vary. The program's prompts are in French.

```text
Bienvenue dans le jeu du nombre magique!
Veuillez entrer un nombre entre 1 et 10
5
Le nombre magique est supérieur a 5
Veuillez entrer un nombre entre 1 et 10
7
Félicitation,vous avez gagné en 2 essais
Votre score est de 2
```

### Project structure

```text
├── Nombre_Magique.sln
├── Nombre_Magique/
│   ├── Nombre_Magique.csproj
│   └── Program.cs
└── README.md
```

### Concepts practised

`while` loops, conditionals, methods, `Random`, validation and exceptions.

### Possible improvements

Add tests, replay and configurable number ranges; distinguish score from attempt count more clearly.

---

Projet d’apprentissage par [Owen-code-cityzen](https://github.com/Owen-code-cityzen) · Learning project by [Owen-code-cityzen](https://github.com/Owen-code-cityzen)
