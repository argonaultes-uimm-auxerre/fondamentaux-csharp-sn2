## Utilisation de GIT

Avoir un dépôt et plusieurs dépôts distants grâce à la notion de remote.

Cloner en local le dépôt fourni

```bash
git clone ...
```

Dans le dossier nouvellement créé, ajouter une branche qui restera locale à votre dépôt

```bash
git branch localwork
```

Basculer sur la branche localwork

```bash
git checkout localwork
```

Résoudre l'exercice et enregistrer les modifications

```bash
git add introduction/hello.cs
```


```bash
git commit -m "exercice 1 done"
```

Quelques outils complémentaires pour utiliser GIT

* [GitKraken](https://www.gitkraken.com/)
* [SourceTree](https://www.sourcetreeapp.com/)

## Introduction

### Chaine de caractère hello

Le dossier introduction permet de montrer comment créer des applications basées sur un unique fichier. (File-based apps)

```bash
dotnet run hello.cs
```

### Travail avec les nombres et fonctions

créer une fonction qui ne renvoie rien qui déclenche 2 calculs en s'appuyant sur 3 variables a, b, c

`void doSomeCalculations()`

a => 24, b => 12, c => résultat du calcul

Addition et afficher le message suivant : `La somme de a et b est : 36`
Utiliser l'interpolation et stocker le résultat dans c.
Utiliser l'interpolation sans passer par la variable c.

Multiplication et affficher le message suivant : `Le produit de a et b est : `
Utiliser l'interpolation et stocker le résultat dans c.
Utiliser l'interpolation sans passer par la variable c.

Demander à l'utilisateur de saisir 2 nombres entiers via la console et utiliser ces 2 nombres à la place des valeurs initiales a et b.

`Console.ReadLine()`

Réaliser la conversion de la chaine de caractère en entier.

Refactoriser le code pour faire en sorte que la fonction `doSomeCalculations` prenne en paramètre les valeurs à utiliser pour les 2 calculs.

`void doSomeCalculation(int a, int b)`

Pour compléter l'affichage des valeurs min et max, la documentation renseigne sur les [caractéristiques des différents types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types).

Quelle est la valeur la plus petite possible d'un entier non signé ?

`0`

### Travail avec les ruptures de séquence et itérations

Implémenter une solution qui permet de jouer à deviner un nombre généré aléatoirement.

### Regex

Voir [Regex](https://learn.microsoft.com/en-us/dotnet/api/system.text.regularexpressions.regex.match?view=net-10.0).

### Piece of cacke


Un gâteau a été fabriqué à l’occasion d’une grande annonce. Nous ne savons pas laquelle mais des M&Ms de couleur différente ont été disposés selon un cercle sur le gâteau lui-même rond.

Vous devez identifier le nombre maximal de parts qui peuvent être créées et qui sont identiques, c’est à dire avec les mêmes M&Ms dans le même ordre.

Pour vous simplifier la vie, représenter les couleurs par des lettres.

Proposer une solution sous la forme d’une fonction unique appelée solution dans un fichier `solution.cs` avec un paramètre unique représentant la séquence de couleurs inférieur à 200.
Attention le découpage ne doit pas laisser de parts restantes sur le gâteau.
Votre fonction ne doit pas dépasser 32000 caractères.

```cs
string cake = "aaaabbbb";
```

```cs
pieceOfCake('abcabcabcabc')
4
pieceOfCake('abccbaabccba')
2
pieceOfCake('ababababa')
1  
```

## Programmation Orientée Objet

Pour appliquer les quelques principes (encapsulation), créer une application de simulation de course de vaisseaux.

Plusieurs vaisseaux peuvent s'inscrire à une course.

Une course se déroule sur un circuit d'une certaine longueur. La course définit donc le nombre de tours sur ce circuit.

Chaque vaisseau a une couleur, une vitesse max et une latence au démarrage.

On est dans une simulation sans friction, donc une fois la latence terminée, le vaisseau atteint instantanément sa vitesse max.

Votre application doit demander à l'utilisation le nombre de vaisseaux ainsi que ses caractéristiques avant de démarrer la course et de montrer à chaque tour la position des participants et afficher au final le podium.

Implémenter une alternative en lisant un fichier de paramètres des vaisseaux et de la course. Le fichier a pour format le CSV puis le YAML.

Ajouter le support d'héritage afin de factoriser du code entre différentes classes.

Ajouter une classe Vehicle qui permet de déplacer suivant la vitesse de base. Et créer ensuite 2 classes enfants de Vehicle : ShipBoosted, qui multiplie par 1.1 (gain de 10%) sur la vitesse fournie, et ShipSnail, qui multiplie par 0.9 la vitesse fournie (perte de 10%).

```cs
class Race
{
    public void Subscribe(Vehicle ship)
    {
        this.Ships.Add(ship);
    }
}

# code dans le main
var behemoth = new ShipBoosted("behemoth", 10, "blue");
behemoth.Move();
var behemoth2 = new ShipSnail("behemoth2", 10, "red");
```

Pour la création d'applications dans différents formats, voir la [documentation](https://learn.microsoft.com/en-us/visualstudio/get-started/csharp/?view=visualstudio).

Et pour aller plus dans l'utilisation de solutions C# dans VS Code / Codium, utiliser l'extension jakubkozera.csharp-dev-tools

KISS : Keep It Simple and Stupid

### SOLID

**S**ingle Responsability : Une classe doit avoir une seule et unique raison d'être modifiée.

**O**pened to Extension, Closed to Modification (Opened-Closed)


## Suite

Nous créons des applications basées sur un projet (Project-based apps) : `csproj`