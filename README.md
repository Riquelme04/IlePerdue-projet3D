# Île Perdue — Projet 3D (Unity)

Jeu 3D réalisé avec Unity dans le cadre du projet final du cours de jeux vidéo. Le joueur contrôle un personnage animé sur une île, doit récupérer des pièces de radio tout en évitant les dangers (sanglier, sable mouvant), avant d'atteindre l'objectif de la partie.

> Ce README décrit l'état de la branche `develop`.

---

## Fonctionnalités actuelles

### Joueur
- Personnage 3D animé (marche, course, rotation) avec contrôleur dédié (`ControleurPersonnageAnime3D`).
- Caméra qui suit le joueur.
- Système de vies avec **invincibilité temporaire** (1,5 s) après chaque dégât et **réapparition** à un point défini.

### Ennemi : sanglier (Boar)
- Modèle 3D animé avec **sons**.
- **Zone de patrouille** : le sanglier suit un trajet défini dans la scène (`Trajet_Ennemi`).
- **Dégâts** : un contact avec le joueur retire une vie.

### Zone dangereuse : sable mouvant
- Zones de sable animées (`Sable_Mouvant1`, `Sable_Mouvant2`) dont la texture bouge.
- Quand le joueur y entre : il perd une vie et est téléporté au point de réapparition (`ZoneReaparition`).

### Collectibles : pièces de radio
- Pièces de radio à ramasser dans l'île (`Pieces_Radio`).
- Effet visuel (rotation, lumière clignotante) et **son de collecte**.
- Chaque pièce ramassée fait avancer le score vers l'objectif de la partie.

### Terrain et environnement
- Île avec **village**, **forêt / jungle**, **lac**, océan, plages avec palmiers, pont et **tour radio**.

### Interface (HUD)
- **Score** des pièces collectées (ex. : `Score : 2/3`), mis à jour en temps réel.
- **Vies** restantes (ex. : `Vies : 2`), mises à jour en temps réel.
- **Écran de victoire** lorsque l'objectif de pièces est atteint.
- **Écran de défaite** lorsque le joueur n'a plus de vies.
- Bouton de redémarrage via `GestionJeu.RecommencerPartie()`.

---

## Règles du jeu

| Élément | Valeur actuelle |
|---|---|
| Vies au départ | 3 (`Vies Initiales` dans `Gestionnaire_Jeu`) |
| Objectif | 3 pièces (`Objectif Batteries` dans `Gestionnaire_Jeu`) |
| Dégâts du sanglier | 1 vie par contact |
| Dégâts du sable mouvant | 1 vie par passage (réglable dans l'Inspector) |
| Invincibilité après un coup | 1,5 s |

La victoire se déclenche quand l'objectif est atteint. Si une porte de sortie est assignée dans `Gestionnaire_Jeu`, elle s'active à ce moment-là.

---

## Scripts principaux (`Assets/Scripts`)

| Script | Rôle |
|---|---|
| `GestionJeu` | Cerveau de la partie : vies, score, victoire/défaite, mise à jour de l'interface, redémarrage. Accessible partout via `GestionJeu.Instance`. |
| `VieRobot3D` | Sur le joueur : reçoit les dégâts, gère l'invincibilité et la réapparition. Les vies elles-mêmes sont comptées dans `GestionJeu`. |
| `ControleurPersonnageAnime3D` | Déplacement et animations du joueur. Désactivé à la défaite. |
| `EnnemiDegats3D` | Sur l'ennemi : retire des vies au joueur au contact. |
| `EnnemiPatrouille…` | Déplacement du sanglier le long de son trajet. |
| `ZoneDangereuse3D` | Sable mouvant : retire des vies et téléporte le joueur. |
| `SableMouvant` | Animation de la texture du sable. |
| `BatterieRamassable` / `CollectePieceRadio` | Ramassage des pièces de radio. |
| `RotationPieceRadio`, `LumiereClignotante` | Effets visuels des pièces. |
| `AudioJeu` | Sons du jeu (collecte, ambiance, etc.). |
| `CameraSui…` | Caméra qui suit le joueur. |

---

## Organisation de la scène (`IslandScene`)

- `Terrain`, `Ocean`, `Palmiers_Plages`, `Pont`, `jungle`, `Village`, `Zone_Tour_Radio` : décor.
- `Pieces_Radio` : collectibles.
- `Boar` + `Trajet_Ennemi` : ennemi et son parcours.
- `Zone_Dangereuse` : sables mouvants.
- `ZoneReaparition` : point où le joueur revient après un dégât.
- `Gestionnaire_Jeu` : objet portant `GestionJeu` et `AudioJeu`.
- `Interface` : textes du score et des vies, panneaux de victoire et de défaite (ces deux panneaux sont désactivés au départ, c'est normal).

---

## Lancer le projet

1. Cloner le dépôt et ouvrir le dossier avec **Unity 6** (version exacte : _à compléter_).
2. Ouvrir la scène `Assets/Scenes/IslandScene`.
3. Appuyer sur Play.

---

## Convention Git

- `main` : version stable.
- `develop` : intégration du travail de l'équipe.
- `task/...` : une branche par tâche, fusionnée dans `develop`.

---

## Problèmes connus

- Avertissement dans la Console : l'animation `Walk` du sanglier doit être marquée **Legacy** (composant *Animation*), et le clip par défaut n'est pas trouvé dans la liste. Sans impact sur les vies ou le score.

---

## Équipe

Jonathan, Diego, Dusly et Mounir
