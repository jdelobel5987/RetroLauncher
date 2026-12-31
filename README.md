# RetroLauncher

RetroLauncher est un lanceur local pour jeux rétro, conçu pour un ancien laptop sous Windows XP SP2 32 bits. Le projet vise une interface simple, rapide et utilisable hors ligne.

## Machine et émulateurs ciblés

- Windows XP Édition familiale SP2, x86, 512 Mo de mémoire (Packard Bell EasyNote W3110).
- Kega Fusion pour Mega Drive et Master System.
- Snes9x 1.52 fix4 pour Super Nintendo.
- VisualBoyAdvance 1.7.2 pour Game Boy, Game Boy Color et Game Boy Advance.

## État du projet

La V1 affiche les trois émulateurs et les ouvre à partir de chemins définis dans un fichier XML. Elle a été lancée sur le laptop XP et les trois émulateurs démarrent.

Les prochaines étapes prévues sont la bibliothèque de jeux depuis une clé USB (V2), puis une interface console optionnelle (V3). Le lancement direct des ROMs reste à valider séparément pour chaque émulateur.

## Dossiers

- `V1_emulator-launcher/` — code source, configuration, exécutable et instructions de la V1.

## Principes

- Aucun téléchargement de jeux, aucun service cloud et aucune connexion Internet requise.
- Les ROMs et BIOS ne sont pas fournis ; utiliser uniquement les fichiers pour lesquels on dispose des droits nécessaires.
- La compatibilité et les performances se valident sur le laptop XP réel.