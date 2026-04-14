# Formation C#

Ce dépôt contient une collection de projets d'exemple et d'exercices C#.
Chaque sous-dossier représente un projet Visual Studio / .NET organisé avec une solution et un projet.

## Contenu

- `AsyncAwait/` : exemples d'utilisation de `async` et `await`
- `AsyncDelegate/` : exemples de délégués asynchrones
- `boucle_for/`, `boucle_while/` : boucles et structures de contrôle
- `delegates/` : utilisation des délégués
- `generateur_de_phrases_aleatoires/` : génération de phrases aléatoires
- `generateur_mot_de_passe/` : générateur de mot de passe
- `jeu_de_maths/` : jeu de calcul mental
- `jeu_du_pendu/` : jeu du pendu
- `nombre_magique/` : jeu du nombre magique
- `nouvautes_cs9/` : nouveautés C# 9
- `premier_programme/` : premier programme C# simple
- `programme_collections/` : exemples de collections
- `programme_DateTime/` : manipulation de dates et heures
- `programme_fichiers/` : lecture/écriture de fichiers
- `programme_json/` : travail avec JSON
- `programme_poo/` : exemples de POO
- `programme_reseau/` : exemples réseau
- `projet_pizza/`, `projet_pizza2/` : petits projets de commande de pizza

## Environnement

- Projet initialisé en `.NET 6.0`
- Testé avec succès sur `.NET 10.0`

> Si vous clonez le dépôt, ouvrez la solution souhaitée dans votre IDE, puis laissez l'IDE restaurer les paquets NuGet.

## Lancement

1. Ouvrez le dossier du projet ou la solution dans Visual Studio, Visual Studio Code ou Rider.
2. Exécutez `dotnet restore` si nécessaire.
3. Lancez `dotnet build` puis `dotnet run` dans le dossier du projet ciblé.

## Exemple

Pour lancer `jeu_du_pendu` depuis la racine :

```powershell
cd jeu_du_pendu\jeu_du_pendu
dotnet restore
dotnet run
```

## Remarques

- Le dépôt contient un `.gitignore` racine pour ignorer `bin/`, `obj/`, `.vs/`, `.vscode/` et autres fichiers temporaires.
- Chaque projet est indépendant, donc vous pouvez ouvrir et exécuter un seul sous-dossier sans affecter les autres.
