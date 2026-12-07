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

Le dossier introduction permet de montrer comment créer des applications basées sur un unique fichier. (File-based apps)

```bash
dotnet run hello.cs
```



## Suite

Nous créons des applications basées sur un projet (Project-based apps) : `csproj`