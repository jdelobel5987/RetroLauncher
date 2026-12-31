# RetroLauncher

Petit lanceur WinForms hors ligne pour Windows XP SP2 x86. La première version ouvre les émulateurs configurés ; elle ne parcourt pas encore de ROMs.

## Cible

- Machine de référence indiquée dans le cahier des charges : Packard Bell EasyNote W3110, Windows XP Familial SP2 32 bits, 512 Mo RAM.
- Emulateurs fournis par l'utilisateur : Kega Fusion, Snes9x 1.52 fix4 et VisualBoyAdvance 1.7.2.
- Le programme vise les API .NET Framework 2.0 et ne demande pas de connexion reseau.

## Etat de compatibilite

| Point | Etat | A faire sur le laptop |
| --- | --- | --- |
| Windows XP SP2 x86 | Cible du code | Compiler/lancer sur XP SP2 reel |
| .NET Framework 2.0 | API ciblée | Vérifier le runtime déja installé |
| Emulateurs | Versions déclarées par l'utilisateur | Renseigner leur chemin exact |
| CLI de lancement ROM | Non validée | Laisser les arguments vides en V1 ; tester chaque version avant d'ajouter des arguments |
| Rzsolution, GPU et pilotes | A vérifier | Relever sur l'exemplaire réel |
| Utilisation hors ligne | Prévue | Valider le déploiement sans reseau |

Les caractéristiques du W3110 recopiées du plan sont des données déclarées ou historiques, pas toutes des mesures de cette machine. GPU, résolution, runtime installé et comportement des émulateurs restent à observer localement.

## Compilation hors ligne

Executer `build-xp.bat` dans ce dossier. Le script préfère le compilateur .NET Framework 4 s'il existe, mais lui passe explicitement les bibliotheques .NET Framework 2.0 ; sinon il utilise le compilateur .NET Framework 2.0. Il produit `RetroLauncherV1.exe` en x86. Le runtime .NET Framework 2.0 doit être présent sur le laptop cible. Si absent, préparer un installateur Microsoft hors ligne compatible XP SP2 sur une machine connectée et vérifier son origine avant transfert. Aucun runtime n'est inclus ici.

La compilation a été réalisée sur le poste de developpement avec le compilateur .NET Framework 4.0 en ciblant les assemblies .NET Framework 2.0. Cela confirme la génération de l'exécutable, pas son fonctionnement sur le laptop XP.

## Configuration et lancement

1. Ouvrir `RetroLauncher.xml` dans un éditeur texte.
2. Renseigner `executable` pour chaque emulateur (par exemple le chemin complet vers son `.exe`).
3. Garder `arguments` vide pour l'instant : V1 ouvre simplement l'émulateur. La syntaxe de lancement direct des ROMs n'est pas encore vérifiée.
4. Copier `RetroLauncher.exe` et `RetroLauncher.xml` dans le même dossier sur le laptop.
5. Lancer l'exécutable, choisir une ligne avec les flèches et appuyer sur Entrée ou cliquer sur Lancer.

Le programme ne modifie ni Windows, ni les ROMs, ni les sauvegardes. Une erreur de chemin pour un émulateur n'empêche pas l'ouverture des autres.

## Etapes suivantes

La fenêtre de base constitue le prototype V1. La validation sur le W3110, la mesure mémoire, la confirmation des chemins d'installation et le test individuel des trois émulateurs nécessitent l'accès à cette machine. La bibliothéque USB et les ROMs directes appartiennent a la V2.