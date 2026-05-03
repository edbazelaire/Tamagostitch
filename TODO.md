# Tamago Stitch — To-do list détaillée pour IA Orchestrator

## Objectif du document

Ce document sert de brief opérationnel pour une IA **orchestrator** chargée de piloter le développement de Tamago Stitch.

L’orchestrator devra :

1. Lire cette to-do list.
2. Découper les tâches en lots exécutables.
3. Attribuer les tâches aux sous-agents adaptés : code Unity, game feel, animation, QA, asset generation, intégration.
4. Vérifier que chaque tâche est terminée selon les critères d’acceptation.
5. Lancer ou demander des tests après chaque bloc fonctionnel.

Le projet concerné est un jeu mobile 2D type Tamagotchi, avec une direction artistique cartoon, ronde, colorée, enfantine et lisible.

--

# 1 Amélioration de la lisibilité des états du personnage

## 1.1 État de propreté faible

### Contexte

Le personnage doit communiquer clairement son état sans dépendre uniquement de l’interface utilisateur. Lorsque la statistique de propreté est basse, le joueur doit comprendre visuellement que le personnage est sale ou négligé.

Il existe déjà un système ou une intention de **dirt overlay**. Il faut enrichir ce retour visuel avec des effets plus expressifs et cartoon.

### Objectif

Rendre l’état “propreté très basse” immédiatement compréhensible grâce à plusieurs couches de feedback visuel : saleté, odeurs, mouches et animation éventuelle.

### Tâches à attribuer

#### Agent Unity / Gameplay

- Identifier où est stockée la statistique de propreté.
- Identifier comment les états visuels actuels du personnage sont déclenchés.
- Ajouter un seuil clair pour l’état `CleanlinessVeryLow` ou équivalent.
- Connecter ce seuil aux effets visuels suivants :
  - overlay de saleté ;
  - particules d’odeur ;
  - mouches autour du personnage.
- Prévoir une logique progressive si possible :
  - propreté moyenne basse : saleté légère ;
  - propreté basse : saleté visible + odeur légère ;
  - propreté très basse : saleté forte + odeur + mouches.

#### Agent VFX / Animation 2D

- Créer ou intégrer un effet de particules d’odeur verte.
- Style souhaité : cartoon, arrondi, exagéré, lisible, non réaliste.
- Les particules doivent monter lentement autour du personnage.
- Ajouter quelques variations de taille et d’opacité pour éviter un rendu trop mécanique.
- Créer ou intégrer des mouches animées en boucle.
- Les mouches doivent tourner autour du personnage selon une trajectoire simple et lisible.
- Le mouvement doit être amusant et non dégoûtant de manière réaliste.

#### Agent Assets

Produire ou rechercher les assets nécessaires :

- sprites d’odeur verte cartoon ;
- spritesheet de mouche simple ;
- variantes d’overlay de saleté ;
- éventuellement petites taches ou traces autour du personnage.

Contraintes artistiques :

- style 2D cartoon ;
- formes rondes ;
- couleurs saturées mais douces ;
- lisible sur écran mobile ;
- pas d’effet trop réaliste ou gore.

#### Agent QA

Tester les cas suivants :

- propreté normale : aucun effet parasite affiché ;
- propreté légèrement basse : effet léger si implémenté ;
- propreté très basse : tous les effets attendus sont visibles ;
- retour à une propreté normale : tous les effets disparaissent correctement ;
- changement rapide de valeur : pas de duplication d’effets ou de particules infinies.

### Critères d’acceptation

La tâche est considérée comme terminée si :

- le personnage affiche clairement un état sale lorsque la propreté est très basse ;
- l’overlay de saleté est visible mais ne masque pas complètement le personnage ;
- les particules d’odeur sont visibles, cartoon et non intrusives ;
- les mouches apparaissent uniquement dans les états de propreté très basse ;
- tous les effets disparaissent proprement quand la propreté remonte ;
- l’ensemble reste performant sur mobile.

### Priorité

Haute.

Cette tâche améliore fortement la compréhension immédiate de l’état du personnage.

--

# 2 Réorganisation des animations liées aux états du personnage

## 2.1 Harmoniser les animations d’état

### Contexte

Le personnage peut avoir plusieurs besoins ou états : propreté, faim, fatigue, humeur, énergie, etc. Les animations doivent former un système cohérent plutôt qu’une accumulation de cas isolés.

### Objectif

Mettre en place une organisation claire des animations et effets visuels selon les états internes du personnage.

### Tâches à attribuer

#### Agent Unity / Animation Controller

- Auditer les animations existantes du personnage.
- Identifier les états actuellement disponibles.
- Vérifier comment les transitions entre animations sont déclenchées.
- Proposer une structure claire d’états visuels, par exemple :
  - `IdleNormal` ;
  - `IdleHappy` ;
  - `IdleHungry` ;
  - `IdleTired` ;
  - `IdleDirty` ;
  - `IdleSick` si applicable ;
  - `InteractionPositive` ;
  - `InteractionNegative`.
- S’assurer qu’un état prioritaire peut prendre le dessus sur les autres.
- Éviter les conflits entre plusieurs besoins bas simultanés.

#### Agent Game Design

- Définir une hiérarchie de priorité des états.
- Exemple de priorité possible :
  1. malade ou état critique ;
  2. propreté très basse ;
  3. faim très basse ;
  4. fatigue ;
  5. humeur basse ;
  6. idle normal.
- Définir ce que le joueur doit comprendre pour chaque état.
- Vérifier que chaque état a un langage visuel distinct.

#### Agent QA

- Tester chaque état individuellement.
- Tester les combinaisons d’états.
- Vérifier qu’il n’y a pas de clignotement entre deux animations.
- Vérifier qu’une animation ne reste pas bloquée après changement d’état.

### Critères d’acceptation

- Les animations principales sont organisées dans une logique claire.
- Chaque état important du personnage a une représentation identifiable.
- Les transitions ne sont pas brutales ou incohérentes.
- Les états concurrents sont gérés par une priorité définie.
- Le système est assez modulaire pour ajouter de nouveaux états plus tard.

### Priorité

Haute à moyenne.

À faire après ou en parallèle de l’amélioration de la propreté, car ces systèmes sont liés.

--

# 3 Feedback joueur et game feel général

## 3.1 Ajouter du feedback immédiat aux interactions

### Contexte

Dans un jeu mobile 2D destiné à être tactile et accessible, chaque interaction doit donner une réponse claire. Le joueur doit sentir que ses actions ont un effet.

### Objectif

Renforcer le game feel avec des micro-animations, effets visuels, sons éventuels et réactions du personnage.

### Tâches à attribuer

#### Agent Game Feel

- Lister les interactions principales actuelles :
  - nourrir le personnage ;
  - laver le personnage ;
  - jouer avec le personnage ;
  - ouvrir des éléments interactifs ;
  - déclencher des mini-jeux ;
  - utiliser des objets.
- Pour chaque interaction, définir un feedback attendu :
  - petit squash/stretch ;
  - particules positives ;
  - animation de réaction ;
  - son court ;
  - changement temporaire d’expression ;
  - vibration mobile légère si pertinent.

#### Agent Unity

- Implémenter un système simple de feedback réutilisable.
- Prévoir des méthodes du type :
  - `PlayPositiveFeedback()` ;
  - `PlayNegativeFeedback()` ;
  - `PlayStatIncreaseFeedback(statType)` ;
  - `PlayStatDecreaseFeedback(statType)`.
- Éviter de coder des feedbacks trop spécifiques directement dans chaque interaction.

#### Agent UI / UX

- Vérifier que les feedbacks ne gênent pas la lecture de l’interface.
- Vérifier que le joueur comprend bien la conséquence de son action.
- Proposer des icônes ou petits symboles si nécessaire.

### Critères d’acceptation

- Chaque interaction importante produit un retour visuel clair.
- Le feedback est cohérent avec le style cartoon du jeu.
- Les effets ne ralentissent pas le rythme du jeu.
- Les feedbacks sont modulaires et réutilisables.

### Priorité

Moyenne.

À faire après la clarification des états principaux.

--

# 4 Système modulaire d’effets visuels

## 4.1 Centraliser les effets d’état

### Contexte

Les effets visuels comme la saleté, l’odeur, les mouches ou d’autres états futurs doivent être faciles à activer, désactiver et combiner.

### Objectif

Créer une architecture simple pour gérer les effets visuels attachés au personnage.

### Tâches à attribuer

#### Agent Unity Architecture

- Créer ou améliorer un composant de gestion des effets du personnage.
- Nom possible : `CharacterVisualStateController` ou `PetVisualEffectsController`.
- Ce composant doit recevoir les états du gameplay et activer les bons effets.
- Les effets doivent être référencés proprement dans l’inspecteur Unity.
- Prévoir des méthodes explicites :
  - `SetDirtLevel(float value)` ;
  - `SetSmellEffectActive(bool active)` ;
  - `SetFliesActive(bool active)` ;
  - `RefreshVisualState()`.

#### Agent Code Review

- Vérifier que le système n’introduit pas de dépendances fortes inutiles.
- Vérifier que les effets ne sont pas instanciés en boucle.
- Vérifier que les objets sont correctement activés/désactivés ou poolés.

### Critères d’acceptation

- Les effets visuels sont pilotés depuis un seul point logique.
- L’ajout d’un nouvel effet ne nécessite pas de modifier plusieurs systèmes.
- Les effets ne s’empilent pas accidentellement.
- La solution est compréhensible par un autre agent ou développeur.

### Priorité

Moyenne à haute.

À faire avant de multiplier les effets visuels.

--

# 5 Assets à produire ou intégrer

## 5.1 Liste des assets nécessaires

### Assets prioritaires

- Overlay de saleté léger.
- Overlay de saleté fort.
- Particules d’odeur verte cartoon.
- Spritesheet de mouches en boucle.
- Petites taches ou détails de saleté optionnels.

### Contraintes générales

- Format adapté à Unity 2D.
- Fond transparent.
- Style cartoon enfantin.
- Formes rondes et colorées.
- Bonne lisibilité sur mobile.
- Cohérence avec les assets déjà produits pour Tamago Stitch.

### Tâches à attribuer

#### Agent Asset Generation

- Générer plusieurs propositions visuelles pour les effets.
- Garder les assets séparés afin de pouvoir les activer indépendamment.
- Exporter les sprites avec fond transparent.
- Produire si possible des spritesheets propres avec dimensions régulières.

#### Agent Unity Integration

- Importer les assets dans le projet.
- Configurer les paramètres d’import :
  - sprite mode ;
  - pixels per unit ;
  - compression ;
  - pivot ;
  - slicing si spritesheet.
- Créer les prefabs correspondants.

### Critères d’acceptation

- Les assets sont intégrés dans Unity sans fond parasite.
- Les spritesheets sont correctement découpées.
- Les assets sont cohérents avec la direction artistique.
- Les prefabs sont prêts à être utilisés par le système d’effets.

### Priorité

Haute pour odeur + mouches + saleté.

--

# 6 Tests et validation

## 6.1 Tests fonctionnels

### Objectif

Vérifier que les effets, animations et états se déclenchent correctement.

### Tâches à attribuer

#### Agent QA

Créer une checklist de test contenant :

- état normal du personnage ;
- propreté légèrement basse ;
- propreté très basse ;
- nettoyage du personnage ;
- changement rapide de statistique ;
- redémarrage de scène ;
- changement de pièce si applicable ;
- passage entre mini-jeu et écran principal si applicable.

### Critères d’acceptation

- Aucun effet ne reste affiché après nettoyage.
- Les mouches ne se dupliquent pas.
- Les particules ne continuent pas hors contexte.
- Les animations ne restent pas bloquées.
- Aucun warning ou erreur Unity significatif dans la console.

--

## 6.2 Tests de performance mobile

### Objectif

S’assurer que les effets restent légers pour un jeu mobile.

### Tâches à attribuer

#### Agent Performance

- Mesurer l’impact des particules.
- Vérifier le nombre maximal de particules actives.
- Vérifier que les mouches sont animées efficacement.
- Préférer des sprites simples et peu coûteux.
- Éviter les effets transparents trop nombreux si cela nuit aux performances.

### Critères d’acceptation

- Les effets n’entraînent pas de baisse visible de framerate.
- Les effets sont désactivés quand inutiles.
- Aucun objet temporaire n’est créé en boucle sans destruction ou pooling.

--

# 7 Ordre d’exécution recommandé

## Phase 1 — Audit rapide

Responsable : Orchestrator

1. Demander à un agent Unity d’identifier le système actuel de statistiques.
2. Demander à un agent Unity d’identifier le système actuel d’animations et d’effets.
3. Demander à un agent QA ou Code Review de résumer les points d’intégration probables.

Livrable attendu : court rapport indiquant où brancher les nouveaux effets.

--

## Phase 2 — Propreté basse

Responsables : Unity, VFX, Assets

1. Implémenter la détection de propreté basse.
2. Intégrer ou générer l’overlay de saleté.
3. Intégrer ou générer les particules d’odeur.
4. Intégrer ou générer les mouches.
5. Connecter les effets aux seuils de propreté.

Livrable attendu : état de propreté basse entièrement lisible en jeu.

--

## Phase 3 — Organisation des animations

Responsables : Unity Animation, Game Design

1. Auditer les animations existantes.
2. Définir une structure d’états.
3. Définir les priorités entre états.
4. Implémenter ou ajuster les transitions.

Livrable attendu : système d’animation plus cohérent et extensible.

--

## Phase 4 — Feedback global

Responsables : Game Feel, Unity, UI/UX

1. Lister toutes les interactions importantes.
2. Ajouter un feedback simple à chacune.
3. Centraliser autant que possible les méthodes de feedback.
4. Tester la lisibilité et le confort visuel.

Livrable attendu : interactions plus satisfaisantes et compréhensibles.

--

## Phase 5 — QA et polish

Responsables : QA, Performance, Code Review

1. Tester tous les états.
2. Tester les transitions rapides.
3. Corriger les effets persistants ou dupliqués.
4. Optimiser les particules et animations.
5. Vérifier la console Unity.

Livrable attendu : fonctionnalité stable, propre et prête à itération.

--

# 8 Format de mission recommandé pour les sous-agents

L’orchestrator peut transformer chaque bloc en mission du type suivant :

```md
## Mission
Implémenter les effets visuels de propreté très basse pour le personnage principal.

## Contexte
Le joueur doit comprendre immédiatement que le personnage est sale lorsque la statistique de propreté est très basse.

## Tâches
- Trouver la statistique de propreté.
- Définir un seuil de déclenchement.
- Activer l’overlay de saleté.
- Activer les particules d’odeur verte.
- Activer les mouches autour du personnage.
- Désactiver tous les effets lorsque la propreté remonte.

## Contraintes
- Style cartoon 2D.
- Compatible mobile.
- Pas de duplication d’effets.
- Code modulaire et lisible.

## Critères d’acceptation
- Les effets apparaissent uniquement quand la propreté est basse.
- Les effets disparaissent correctement après nettoyage.
- Aucun warning ou erreur Unity.
- Le rendu est lisible sur mobile.
```

--

# 9 Notes importantes pour l’orchestrator

- Ne pas traiter les effets visuels comme de simples décorations : ils servent à communiquer l’état du personnage.
- Prioriser la lisibilité avant la complexité.
- Préférer des systèmes modulaires plutôt que des hacks ponctuels.
- Toujours demander une passe QA après intégration.
- Toujours vérifier que les effets ne persistent pas après changement d’état.
- Garder la direction artistique cohérente avec un univers cartoon, rond, coloré et enfantin.

--

# 10 Résumé des priorités


| Priorité      | Tâche                         | Raison                                         |
| ------------- | ----------------------------- | ---------------------------------------------- |
| Haute         | Effets de propreté basse      | Améliore immédiatement la compréhension joueur |
| Haute         | Assets odeur, mouches, saleté | Nécessaires pour la tâche principale           |
| Moyenne haute | Système modulaire d’effets    | Évite la dette technique                       |
| Moyenne       | Réorganisation des animations | Améliore la cohérence globale                  |
| Moyenne       | Feedback joueur général       | Améliore le game feel                          |
| Moyenne       | QA et performance             | Stabilise l’intégration                        |


--

# 11 Première tâche recommandée à lancer

```md
## Tâche prioritaire n°1
Auditer le système actuel de propreté, d’animation et d’effets visuels du personnage.

## Objectif
Déterminer précisément où brancher les futurs effets de saleté, d’odeur et de mouches.

## Agent recommandé
Unity Code Agent / Project Analysis Agent.

## Livrable attendu
Un court rapport contenant :
- les fichiers ou composants concernés ;
- la variable ou méthode liée à la propreté ;
- les animations déjà existantes ;
- la meilleure stratégie d’intégration ;
- les risques techniques éventuels.
```

