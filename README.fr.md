<p align="center">
  <img src="docs/assets/logo.svg" alt="Logo Vulcan" width="96" height="96">
</p>

<h1 align="center">Vulcan</h1>

<p align="center">
  <strong>Le langage naturel en entrée. La géométrie paramétrique SolidWorks en sortie.</strong><br>
  Un module complémentaire qui transforme une demande d’ingénierie en fonctions SolidWorks éditables.
</p>

<p align="center">
  <a href="https://github.com/Robusr/Vulcan/stargazers"><img src="https://img.shields.io/github/stars/Robusr/Vulcan?style=flat-square&amp;color=e11d2e" alt="Étoiles GitHub"></a>
  <a href="https://github.com/Robusr/Vulcan/network/members"><img src="https://img.shields.io/github/forks/Robusr/Vulcan?style=flat-square&amp;color=e11d2e" alt="Forks GitHub"></a>
  <img src="https://img.shields.io/badge/SolidWorks-2025-e11d2e?style=flat-square" alt="SolidWorks 2025">
  <img src="https://img.shields.io/badge/.NET_Framework-4.8-512BD4?style=flat-square&amp;logo=dotnet&amp;logoColor=white" alt=".NET Framework 4.8">
  <img src="https://img.shields.io/badge/Python-3.10+-3776AB?style=flat-square&amp;logo=python&amp;logoColor=white" alt="Python 3.10+">
  <img src="https://img.shields.io/badge/Flask-3.1-000000?style=flat-square&amp;logo=flask&amp;logoColor=white" alt="Flask 3.1">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-GPLv3-blue?style=flat-square" alt="GPLv3"></a>
</p>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.zh-CN.md">简体中文</a> ·
  <a href="README.fr.md"><strong>Français</strong></a>
</p>

<p align="center">
  <a href="#vue-densemble">Vue d’ensemble</a> ·
  <a href="#origine-du-nom">Origine du nom</a> ·
  <a href="#ce-quil-fait">Ce qu’il fait</a> ·
  <a href="#capacités">Capacités</a> ·
  <a href="#architecture-du-système">Architecture</a> ·
  <a href="#le-contrat-json">Contrat JSON</a> ·
  <a href="#démarrage-rapide">Démarrage rapide</a> ·
  <a href="#parcours-dutilisation">Parcours</a> ·
  <a href="#installation-mise-à-niveau-et-désinstallation">Installation</a> ·
  <a href="#tests">Tests</a> ·
  <a href="#configuration">Configuration</a> ·
  <a href="#référence-api">API</a> ·
  <a href="#notes-de-version">Notes de version</a> ·
  <a href="#feuille-de-route">Feuille de route</a>
</p>

<p align="center">
  <img src="docs/assets/banner.fr.svg" alt="Vulcan : du langage naturel à la géométrie paramétrique" width="100%">
</p>

## Vue d’ensemble

<p align="center">
  <img src="docs/assets/system-overview.svg" alt="Vue d’ensemble de Vulcan : décrire côté client, paramétrer côté serveur, exécuter de façon déterministe dans SolidWorks, avec validation du schéma et confirmation humaine comme deux barrières" width="100%">
</p>

<p align="center">
  <sub>Vue d’ensemble. Le modèle remplit un schéma typé ; le serveur et le client le valident, le client le prévisualise et exécute les fonctions natives. Deux barrières gardent la sortie du modèle hors du document.</sub>
</p>

Vulcan est une boucle fermée autour d’un même contrat. Une requête commence par une phrase dans le volet SolidWorks. Le serveur la transforme en arbre de fonctions typé, l’add-in l’affiche en JSON éditable, et seul un arbre confirmé atteint le modeleur COM. Le modèle n’exécute jamais de code, et le document n’est jamais modifié sans confirmation humaine.

## Origine du nom

SolidWorks est précis, puissant et réputé pour ses clics à répétition. Une plaque de montage percée de quatre trous demande souvent une douzaine d’opérations : choisir un plan, dessiner un rectangle, coter, quitter l’esquisse, extruder, sélectionner une face, dessiner des cercles, les répéter, puis couper de part en part.

Vulcan compresse cette séquence en une phrase. Le nom vient de Vulcain, dieu romain du feu et de la métallurgie — la forge où la matière brute rencontre une intention délibérée. Ici, la matière première est le langage et l’intention est un arbre de fonctions paramétrique.

Le dépôt contient deux générations de l’idée :

- **`archive/beta/`** — la preuve de concept d’origine. Le LLM générait du code Python, que le client exécutait avec `exec()`.
- **`client/` et `server/`** — l’architecture maintenue. Le LLM renvoie un arbre de fonctions JSON typé, exécuté de manière déterministe par un add-in C#.

Ce README se concentre sur `client/` et `server/` à la racine. La piste beta est archivée sous `archive/beta/` comme référence et récit de conception.

## Ce qu’il fait

<p align="center">
  <img src="docs/assets/demo.svg" alt="Trois panneaux : une demande en chinois dans le panneau Vulcan, l’aperçu JSON éditable et l’arbre de fonctions natif du cylindre" width="100%">
</p>

<p align="center">
  <sub>Exemple concret. Une phrase devient un arbre JSON éditable, puis une fonction native ; le même contrat accepte une extrusion de base suivie d’une liste ordonnée de coupes.</sub>
</p>

<p align="center">
  <img src="docs/assets/solidworks-plate.gif" alt="Sortie réelle SolidWorks 2025 : plaque de 200 × 100 × 20 mm avec quatre trous traversants et arêtes arrondies" width="100%">
</p>

<p align="center">
  <sub>Sortie réelle de SolidWorks 2025 : plaque de 200 × 100 × 20 mm avec quatre trous traversants de 10 mm et des arêtes arrondies. Capturée par le programme de test local.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-workflow.gif" alt="Flux réel de l’add-in Vulcan dans SolidWorks 2025 : prompt, génération en flux, aperçu, modèle natif, résultat et état" width="100%">
</p>

<p align="center">
  <sub>Flux réel de l’add-in dans SolidWorks 2025 : choisir un exemple, générer le JSON en flux avec un état occupé, vérifier l’aperçu, exécuter les fonctions natives, inspecter l’instantané du résultat et vérifier la santé du serveur. Les captures du volet, de l’aperçu, du résultat, de l’état et du ruban proviennent de l’add-in en cours d’exécution.</sub>
</p>


1. **Décrivez la pièce.** Saisissez une demande dans le panneau de l’add-in. Les modèles multilingues comprennent le chinois, l’anglais et le français ; le prompt système est lui-même rédigé en chinois.
2. **Le modèle remplit un schéma.** Le serveur préfixe la demande avec un prompt métier SolidWorks versionné et appelle n’importe quel point d’accès compatible OpenAI. Le modèle renvoie du JSON, pas du code.
3. **L’add-in construit la pièce.** Le client C# désérialise l’arbre, dessine les esquisses et appelle les API natives de SolidWorks. Le résultat est un arbre de fonctions natif et éditable.

## Capacités

| Capacité | Ce que cela signifie |
|---|---|
| Modélisation en langage naturel | Une demande devient un arbre de fonctions ordonné, avec une base puis des fonctions successives. |
| Sortie native | Des fonctions SolidWorks éditables, pas un maillage, une macro ou un script généré. |
| Contrat structuré | Une enveloppe JSON couvrant extrusion, coupe, révolution, congé, chanfrein, répétitions, symétrie, coque, dépouille, balayage, lissage, nervure, perçages, annotations et insertions d’assemblage ; des millimètres en entrée, des mètres à la frontière COM. |
| Bibliothèque de formes | Profils cercle, rectangle, polygone, ellipse et rainure. |
| Bibliothèque de fonctions | Extrusion, coupe, révolution, congé, chanfrein, répétitions linéaires et circulaires, symétrie, coque, dépouille, balayage, lissage, nervure, lamages, fraisures, réseaux de trous, annotations de mise en plan et insertions d’assemblage. |
| Conditions de fin et filtres d’arêtes | Blind, plan médian, traversant et jusqu’à la face suivante ; profondeurs doubles ; congés et chanfreins sur toutes les arêtes, un axe ou les arêtes circulaires. |
| Édition de cotes existantes | Lit les cotes pilotantes du contexte et applique `edit_dimension` sans reconstruire la pièce ; le retour arrière restaure les anciennes valeurs. |
| Géométrie de référence | Crée un plan décalé dans la normale d’un plan de référence pour y extruder ou y couper. |
| Esquisses libres et trous standard | Dessine des lignes, arcs, cercles et polylignes puis les extrude/coupe via `seed` ; `thread` fournit les trous de passage ISO 273 et les forets métriques. |
| Configurations et familles | Crée des configurations SolidWorks pilotées par cotes depuis un seul arbre ; `Feature.parameter` est remplacé par configuration et supprimé au retour arrière. |
| Vues de mise en plan | Insère une vue de face, dessus, droite ou isométrique d’une pièce/assemblage enregistré sur la feuille courante. |
| Fond de tôle | Crée un fond de tôle depuis un profil fermé avec épaisseur et rayon de pliage ; SolidWorks génère la tôlerie et le développé. |
| Vérification et instantanés | Après chaque exécution, enregistre le nombre de corps, la boîte englobante, le volume et un instantané BMP ; des avertissements signalent un corps absent, des limites vides ou un volume incohérent avec les fonctions. |
| Placement des trous | `center_x` et `center_y` explicites, `through_all`, et une heuristique pour les quatre coins qui lit la demande d’origine en chinois, anglais ou français. |
| Liberté de fournisseur | OpenAI, Anthropic, DeepSeek, Qwen, Qiniu Cloud, vLLM, Ollama ou tout point d’accès compatible. |
| Serveur portable | Fonctionne en local, dans Docker ou derrière un tunnel ; seul le client exige Windows. |
| Chaîne de traitement débogable | Pas de `exec()` dans la version release ; chaque étape est journalisée et typée. |
| Exécution API d’abord | API natives prioritaires ; en cas d’échec d’extrusion ou de coupe traversante, repli clavier dans le panneau natif. Une coupe borgne échouée arrête l’exécution pour ne pas traverser la pièce. |
| Clé personnelle | Renseignez la clé du fournisseur, l’URL de base et le modèle dans la boîte de dialogue de réglages. La clé est chiffrée par Windows DPAPI sur votre machine et n’est transmise qu’à votre serveur Vulcan, le temps d’une requête. |
| Aperçu éditable | Chaque réponse s’ouvre dans un aperçu JSON éditable. Rien n’atteint SolidWorks avant votre validation. |
| Révision itérative | Continuez avec une instruction de suivi dans la fenêtre d’aperçu ; le serveur reçoit l’arbre courant et renvoie un arbre complet révisé, jamais un delta. |
| Contexte du document | Les unités, la boîte englobante, les noms des fonctions existantes et la sélection courante accompagnent la requête pour résoudre « cette pièce » ou « la face sélectionnée ». |
| Auto-réparation | Une sortie rejetée est renvoyée une fois au modèle avec les erreurs de validation ; la réponse indique le nombre de réparations. |
| Historique et retour arrière | Les 50 dernières exécutions sont stockées localement. Un arbre passé peut être rejoué et les fonctions créées par une exécution peuvent être supprimées en une seule action. |
| Outils CommandManager | Huit commandes dans l’onglet et la barre d’outils Vulcan AI (volet, deux exemples, réglages, test de connexion, état, journaux, à propos), des actions rapides dans le volet et une fenêtre d’état avec la santé en direct et la dernière exécution. |
| Installation silencieuse | L’installateur demande l’élévation, enregistre l’add-in x64 avec `RegAsm` et se désinstalle proprement. |

## Galerie de fonctions

Chaque GIF est assemblé à partir de captures réelles de SolidWorks 2025 produites par `SwVerify` ; chaque image montre un modèle terminé et son arbre de fonctions natif.

<p align="center">
  <img src="docs/assets/feature-basic.gif" alt="Modélisation de base : cylindre, plaque à quatre trous, extrusions plan médian et double, coupes, lumière, polygone, révolution, ellipse, balayage, lamage, fraisure et tableau de trous" width="49%">
  <img src="docs/assets/feature-edit-rollback.gif" alt="Édition et retour arrière : cote pilotante, diamètre de trou, plans décalés, vérification et retour arrière" width="49%">
</p>

<p align="center">
  <img src="docs/assets/feature-freeform-holes.gif" alt="Esquisse libre en polyligne extrudée par seed, trous de passage ISO 273 et forets de taraudage" width="49%">
  <img src="docs/assets/feature-configurations.gif" alt="Configurations pilotées par cotes L80, W40 et H12" width="49%">
</p>

<p align="center">
  <img src="docs/assets/feature-drawing-sheetmetal.gif" alt="Annotation de mise en plan, vue standard localisée et fond de tôle" width="49%">
  <img src="docs/assets/feature-finishing-assembly.gif" alt="Congé sélectif, chanfrein d’arête circulaire et insertion de composant" width="49%">
</p>

<p align="center">
  <sub>Modélisation de base, édition et retour arrière, esquisses libres et trous standard, configurations, mise en plan et tôlerie, finition et assemblage.</sub>
</p>

## Architecture du système

La [vue d’ensemble](#vue-densemble) présente la boucle conceptuelle ; cette section décrit les composants déployés.

<p align="center">
  <img src="docs/assets/architecture.svg" alt="Architecture de Vulcan : client Windows, serveur Python, fournisseur LLM, reliés par un même contrat typé" width="100%">
</p>

<p align="center">
  <sub>Vue des composants. Trois processus reliés par un même contrat typé ; le client s’exécute toujours à côté de SolidWorks.</sub>
</p>

| Couche | Pile technique | Responsabilité |
|---|---|---|
| Client | C# / WPF / .NET Framework 4.8 | Onglet `Vulcan AI`, volet de tâches, fenêtre d’état, réglages DPAPI, aperçu JSON éditable, exécution COM |
| Transport | HTTP REST / JSON | `POST /api/v1/generate`, plus le flux SSE `POST /api/v1/generate/stream` |
| Serveur | Python 3.10+ / Flask 3 | Assemblage du prompt, appel du LLM, validation de l’enveloppe et des paramètres, correspondance des erreurs |
| Modèle | API compatible OpenAI ou API Messages d’Anthropic | Génération de l’arbre de fonctions JSON |
| Déploiement | Docker, proxy inverse ou serveur dédié | Serveur n’importe où ; client à côté de SolidWorks |

Le module complémentaire enregistre un onglet `Vulcan AI` pour les pièces, les assemblages et les mises en plan, avec une barre d’outils, des commandes de menu et un volet de tâches ancré. Chaque commande possède sa propre icône. Le volet est le point d’entrée principal ; s’il ne peut pas être créé, l’add-in bascule sur un panneau WPF modal.

<p align="center">
  <img src="docs/assets/ui-toolbar-ribbon.png" alt="Onglet CommandManager Vulcan AI avec huit commandes et le volet de tâches affichant un prompt de plaque" width="100%">
</p>

<p align="center">
  <sub>L’onglet et le groupe de commandes Vulcan AI dans SolidWorks 2025. Chaque commande ouvre le volet, une boîte de dialogue, le dossier des journaux ou une vue d’état.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-command-tour.gif" alt="Visite des commandes : l’exemple de cylindre remplit le prompt, l’exemple de plaque le remplace, puis la commande d’état ouvre la fenêtre d’état" width="100%">
</p>

<p align="center">
  <sub>Visite des commandes : un clic remplit un exemple prêt à exécuter, et la commande d’état ouvre une fenêtre avec la santé du serveur et la dernière exécution.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-task-pane.png" alt="Volet de tâches Vulcan rafraîchi : exemples de fonctions, outils rapides, prompt, bouton de génération et bannière d’état colorée" width="36%">
  <img src="docs/assets/ui-status-window.png" alt="Fenêtre d’état Vulcan : adresse du serveur, fournisseur, santé de la connexion, dernière action, nombre de fonctions et heure de mise à jour" width="54%">
</p>

<p align="center">
  <sub>Le volet garde les exemples de fonctions et les contrôles de santé à portée de clic ; la fenêtre d’état enregistre la dernière action, le nombre de fonctions et les erreurs. Capturé depuis l’add-in installé.</sub>
</p>

<p align="center">
  <img src="docs/assets/ui-preview.png" alt="Aperçu JSON éditable avec validation, champ de révision et actions exécuter/annuler" width="49%">
  <img src="docs/assets/ui-result.png" alt="Fenêtre de résultat avec instantané, contrôles géométriques, boîte englobante, volume et avertissements" width="49%">
</p>

<p align="center">
  <sub>L’aperçu garde le JSON éditable et le valide avant exécution ; la fenêtre de résultat montre l’instantané, les contrôles et les avertissements. Capturé depuis l’add-in installé.</sub>
</p>

## Cycle d’une requête

<p align="center">
  <img src="docs/assets/pipeline.svg" alt="Cycle de requête en sept étapes réparties entre client, serveur et modèle, avec latence et barrière de confirmation" width="100%">
</p>

<p align="center">
  <sub>Cycle de requête. Sept étapes sur trois couloirs ; l’appel au modèle domine la latence et la confirmation est la dernière barrière avant COM.</sub>
</p>

1. **Requête.** L’add-in envoie `{ "prompt": "..." }` au serveur Flask. Lorsqu’un document est ouvert, il joint aussi un instantané `context` en lecture seule : unités, boîte englobante, noms des fonctions existantes et sélection courante.
2. **Assemblage du prompt.** Le serveur préfixe le texte utilisateur avec le prompt métier versionné.
3. **Appel du modèle.** Un point d’accès compatible OpenAI renvoie un arbre de fonctions JSON. La requête par défaut utilise `temperature 0.05`, `top_p 0.95`, `max_tokens 2048` et un délai de 30 secondes. Le client utilise l’endpoint SSE et affiche la progression ; si le flux échoue, il réessaie sans streaming. L’adaptateur Anthropic n’envoie que `max_tokens`, car les modèles Claude actuels refusent `temperature` et `top_p`.
4. **Récupération.** Le serveur retire les balises de code Markdown, puis extrait du premier `{` au dernier `}` avant l’analyse.
5. **Validation.** Flask vérifie l’enveloppe et valide les paramètres des fonctions. Si la validation échoue, le serveur renvoie une fois les erreurs et la sortie précédente au modèle (`MAX_REPAIR_ATTEMPTS`). Le client C# désérialise l’enveloppe en classes typées, puis lit les paramètres dans un dictionnaire et applique les valeurs par défaut du modeleur.
6. **Aperçu, édition et révision.** L’add-in ouvre l’arbre dans une fenêtre JSON éditable ; rien n’est écrit avant confirmation. Une instruction de suivi dans la même fenêtre envoie `current_tree` et remplace l’aperçu par l’arbre complet révisé.
7. **Exécution.** `SwModeler` dessine l’esquisse, la sélectionne et appelle les API natives, notamment `FeatureExtrusion3`, `FeatureCut4`, `FeatureRevolve`, `FeatureFillet3` et `InsertFeatureChamfer`. En cas d’échec d’extrusion ou de coupe traversante, un repli clavier ouvre le panneau natif de SolidWorks ; une coupe borgne échouée arrête l’exécution en conservant l’esquisse.

L’appel au modèle domine la latence. Tout le reste est local et se mesure généralement en millisecondes.

## Le contrat JSON

<p align="center">
  <img src="docs/assets/contract.svg" alt="Arbre de fonctions JSON annoté : enveloppe, ordre, formes, unités et placement, et bibliothèque de fonctions" width="100%">
</p>

<p align="center">
  <sub>Contrat de données. Dix-neuf lignes suffisent à décrire un arbre de fonctions ordonné et paramétrique.</sub>
</p>

### Enveloppe

Une réponse est soit une fonction unique :

```json
{
  "feature_type": "extrude",
  "name": "Cylinder",
  "params": {
    "plane": "前视基准面",
    "shape": "circle",
    "diameter": 50,
    "depth": 100
  }
}
```

soit un modèle multi-fonctions ordonné :

```json
{
  "model_name": "Mounting plate",
  "features": [
    {
      "feature_type": "extrude",
      "name": "Base",
      "params": {
        "plane": "前视基准面",
        "shape": "rectangle",
        "length": 200,
        "width": 100,
        "depth": 20
      }
    },
    {
      "feature_type": "cut",
      "name": "Hole 1",
      "params": {
        "plane": "前视基准面",
        "shape": "circle",
        "diameter": 10,
        "depth": 20,
        "through_all": true,
        "center_x": 90,
        "center_y": 40
      }
    }
  ]
}
```

Un seul des quatre trous est représenté. La réponse complète répète la fonction `cut` avec les autres coordonnées de coin.

### Types de fonctions

| Type | Rôle | Paramètres clés |
|---|---|---|
| `extrude` | Crée la base ou ajoute de la matière. | `plane`, `shape`, `depth` ; en option `end_condition` (`blind` ou `mid_plane`), `depth2`, `plane_offset`, `seed` |
| `cut` / `hole` | Retire de la matière du solide courant. | `plane`, `shape`, `depth`, sauf pour `through_all` / `through_next` ; en option `end_condition`, `depth2`, `plane_offset`, `seed`, `thread`, `hole_style`, `fit` |
| `revolve` | Fait tourner un profil décalé autour d’un axe. | `plane`, `shape`, dimensions du profil, et `center_x` ou `center_y` décalé de l’axe |
| `fillet` | Arrondit les arêtes sélectionnées du solide courant. | `radius` ; en option `edges` |
| `chamfer` | Applique un chanfrein à distance égale aux arêtes sélectionnées. | `distance` ; en option `edges` |
| `linear_pattern` | Répète le solide courant dans une direction. | `direction`, `count`, `spacing` ; en option `count2`, `spacing2`, `seed`, `flip` |
| `circular_pattern` | Répète le solide courant autour d’un axe. | `axis`, `count`, `angle` ; en option `equal_spacing`, `seed`, `flip` |
| `mirror` | Met le solide courant en miroir par rapport à un plan. | `plane` ; en option `seed`, `merge` |
| `shell` | Évide le solide avec une épaisseur de paroi. | `thickness` ; en option `remove_faces`, `outward` |
| `draft` | Applique un angle de dépouille aux faces choisies. | `angle` ; en option `faces`, `neutral_plane`, `propagation` |
| `sweep` | Balaye un profil circulaire le long d’un chemin. | `diameter`, `path_length` ; en option `path_plane`, `path_shape` |
| `loft` | Crée un lissage entre deux profils. | `height`, `profile1`, `profile2` ; en option `plane` |
| `rib` | Insère une nervure à partir d’une esquisse ouverte. | `thickness`, `length` ; en option `plane`, `center_x`, `center_y`, `draft_angle`, `two_sided` |
| `counterbore` | Coupe un lamage. | `hole_diameter`, `counterbore_diameter` (plus grand), `counterbore_depth` ; `depth` ou `through_all` |
| `countersink` | Coupe une fraisure. | `hole_diameter`, `countersink_diameter` (plus grand), `countersink_angle` en option ; `depth` ou `through_all` |
| `hole_array` | Coupe une rangée de trous identiques. | `diameter` (ou `thread`), `count`, `spacing` ; `hole_style`, `fit`, `direction`, `angle` en option ; `depth` ou `through_all` |
| `sketch` | Dessine une esquisse libre pour une extrusion/coupe ultérieure. | `plane`, `segments` ; `plane_offset`, `closed` en option |
| `note` | Ajoute une annotation de mise en plan. Mise en plan uniquement. | `text` ; `x`, `y`, `height` en option |
| `insert_component` | Insère une pièce ou un sous-assemblage. Assemblage uniquement. | `path` (`.sldprt` ou `.sldasm`) ; `x`, `y`, `z`, `fixed` en option |
| `drawing_view` | Insère une vue de modèle sur une feuille. Mise en plan uniquement. | `model_path` (`.sldprt` ou `.sldasm`) ; `view`, `x`, `y`, `scale` en option |
| `base_flange` | Crée un fond de tôle. Pièces uniquement. | `plane`, `shape`, dimensions de forme, `thickness` ; `radius`, `plane_offset`, `center_x`, `center_y`, `reverse` en option |
| `edit_dimension` | Modifie une cote pilotante existante. | `dimension` (full_name exact du contexte), `value` (mm) ; `target` en option |

### Configurations

Une demande de famille de pièces peut ajouter un tableau `configurations` racine à côté de `features` :

```json
{
  "features": [
    {
      "feature_type": "extrude",
      "name": "Base",
      "params": {
        "plane": "front",
        "shape": "rectangle",
        "length": 100,
        "width": 60,
        "depth": 20
      }
    }
  ],
  "configurations": [
    { "name": "L80", "overrides": { "Base.length": 80 } },
    { "name": "W40", "overrides": { "Base.width": 40 } }
  ]
}
```

- `name` est unique et limité à 128 caractères ; 20 configurations au maximum.
- `overrides` associe `"NomFonction.paramètre"` à une valeur en millimètres ; la fonction doit avoir un `name`.
- Rôles pris en charge : `length`/`width` d’un rectangle `extrude`, `diameter` d’un cercle `extrude`, et `diameter` d’une coupe/trou circulaire.
- Le client crée chaque configuration après l’arbre de base, l’active, applique les remplacements dans cette configuration uniquement, reconstruit, puis revient à la configuration de base.
- Le retour arrière supprime les configurations créées avec les fonctions et les cotes modifiées.

### Schéma des fonctions

| Champ | Type | Requis | Remarques |
|---|---|---|---|
| `feature_type` | chaîne | oui | L’un des types du tableau des types de fonctions |
| `name` | chaîne | non | Libellé lisible et clé des remplacements de configuration |
| `configurations` | tableau | non | Champ racine à côté de `features` ; configurations pilotées par cotes |
| `configurations[].name` | chaîne | oui | Nom unique, 128 caractères maximum |
| `configurations[].overrides` | objet | oui | `Feature.parameter` vers une valeur en millimètres ; non vide |
| `params.model_path` | chaîne | `drawing_view` uniquement | Chemin complet d’un `.sldprt` ou `.sldasm` |
| `params.view` | chaîne | non | Orientation : `front` (défaut), `back`, `left`, `right`, `top`, `bottom`, `isometric`, `trimetric`, `dimetric` ou `current` |
| `params.scale` | nombre | non | Échelle de la vue 0.01–100 ; omettre pour l’échelle de la feuille |
| `params.plane` | chaîne | oui pour les fonctions d’esquisse | Plan demandé ; les plans de face, dessus et droite sont pris en charge |
| `params.shape` | chaîne | oui pour les fonctions d’esquisse | `circle`, `rectangle`, `polygon`, `ellipse` ou `slot` |
| `params.depth` | nombre | oui pour `blind` / `mid_plane` ; facultative pour `through_all` / `through_next` | Profondeur en millimètres |
| `params.through_all` | booléen | non | Raccourci historique pour `end_condition=through_all` ; coupe dans les deux sens si vrai |
| `params.end_condition` | chaîne | non | `blind` (défaut) ou `mid_plane` pour `extrude` ; `blind`, `mid_plane`, `through_all` ou `through_next` pour les coupes |
| `params.depth2` | nombre | non | Profondeur du second sens pour un blind double ; incompatible avec `mid_plane` |
| `params.plane_offset` | nombre | non | Décalage normal au plan de référence en millimètres, positif ou négatif |
| `params.seed` | chaîne | non | Nom d’une fonction `sketch` à extruder/couper ; omettre `plane` et `shape` |
| `params.thread` | chaîne | non | Filetage métrique : `M3` à `M24` ; remplace `diameter` |
| `params.hole_style` | chaîne | non | `clearance` (défaut) ou `tapped` (foret de taraudage) |
| `params.fit` | chaîne | non | Ajustement : `close`, `normal` (défaut), `loose` |
| `params.segments` | tableau | `sketch` uniquement | Segments ligne, arc, cercle ou polyligne, en millimètres |
| `params.closed` | booléen | non | Ferme automatiquement le contour libre |
| `params.edges` | chaîne | non | Filtre d’arêtes pour congé/chanfrein : `all` (défaut), `axis_x`, `axis_y`, `axis_z` ou `circular` |
| `params.center_x` | nombre | coupes multi-trous ; profils de révolution | Centre de l’esquisse sur le premier axe, en millimètres |
| `params.center_y` | nombre | coupes multi-trous ; profils de révolution | Centre de l’esquisse sur le second axe, en millimètres |
| `params.thickness` | nombre | `base_flange` uniquement | Épaisseur de tôle en millimètres ; le coque utilise son propre `thickness` |
| `params.radius` | nombre | congé uniquement | Rayon du congé ou de pliage de la tôle en millimètres |
| `params.reverse` | booléen | non | Épaissit le fond de tôle dans le sens opposé |
| `params.distance` | nombre | chanfrein uniquement | Chanfrein à distance égale en millimètres ; appliqué aux arêtes sélectionnées |
| `params.angle` | nombre | non | Angle de révolution en degrés ; 360 par défaut |
| `params.axis` | chaîne | non | Axe de révolution, `x` ou `y` ; `y` par défaut |
| `params.draft_angle` | nombre | non | Angle de dépouille en degrés pour extrusion/coupe |
| `params.dimension` | chaîne | `edit_dimension` uniquement | `full_name` exact de `context.features[].dimensions` |
| `params.value` | nombre | `edit_dimension` uniquement | Nouvelle valeur en millimètres |
| `params.target` | chaîne | non | Nom de la fonction propriétaire, pour lisibilité |

### Paramètres de forme

| Forme | Champs requis | Remarques |
|---|---|---|
| `circle` | `diameter` | Millimètres |
| `rectangle` | `length`, `width` | Centré sur `center_x`, `center_y` |
| `polygon` | `diameter`, `sides` | `sides` limité à 3–100 |
| `ellipse` | `major_axis`, `minor_axis` | Millimètres |
| `slot` | `length`, `width` | Rainure droite ; la largeur est le diamètre des extrémités |

Paramètres de fonctions supplémentaires :

- **`revolve` :** le profil doit être décalé de l’axe de révolution. Définissez `center_x` ou `center_y` à une valeur non nulle, et éventuellement `axis` à `x` ou `y` et `angle` entre 1 et 360 degrés.
- **`end_condition` / `depth2` :** `blind` utilise `depth` ; `mid_plane` est symétrique par rapport au plan d’esquisse ; les coupes acceptent aussi `through_all` et `through_next`, qui ignorent `depth` ; `depth2` transforme un blind en fonction double. Sur un seul corps, `through_next` retombe sur une coupe traversante si SolidWorks ne résout pas la face suivante.
- **`plane_offset` :** crée un plan parallèle décalé dans la normale du plan de référence et y esquisse ; accepté par `extrude` et `cut`/`hole`, décalage positif ou négatif.
- **`fillet` :** exige `radius` ; applique un congé à rayon constant aux arêtes sélectionnées. `edges` vaut `all` par défaut ; `axis_x`, `axis_y`, `axis_z` sélectionnent les arêtes selon l’axe, `circular` les arêtes circulaires.
- **`chamfer` :** exige `distance` ; applique un chanfrein à distance égale aux arêtes sélectionnées avec le même filtre `edges`.
- **`draft_angle` :** optionnel sur `extrude` et `cut`, en degrés de -89 à 89.
- **`edit_dimension` :** modifie une cote pilotante existante. `dimension` doit être le `full_name` exact de `context.features[].dimensions` ; le client la résout, reconstruit et mémorise l'ancienne valeur pour le retour arrière. Ne pas l'utiliser pour une nouvelle fonction.
- **`sketch` :** dessine un contour libre avec `segments` (`line`, `arc`, `circle` ou `polyline`). Donnez un `name` à l'esquisse ; `extrude`/`cut` la référencent avec `seed` et omettent `plane`/`shape`. `closed` ajoute le segment de fermeture.
- **`thread` / `hole_style` / `fit` :** trous métriques standard. Les trous de passage suivent ISO 273 (`fit` : close, normal, loose) ; `tapped` utilise le foret de taraudage courant. Les filets cosmétiques ne sont pas encore créés ; seule la géométrie du trou est coupée.
- **`configurations` :** familles pilotées par cotes. Chaque entrée nomme une configuration SolidWorks et remplace des profils via `"NomFonction.paramètre"` ; seuls `length`/`width` d’un rectangle `extrude`, `diameter` d’un cercle `extrude` et `diameter` d’une coupe/trou circulaire sont pris en charge. Les configurations sont créées après l’arbre de base et supprimées au retour arrière.
- **`drawing_view` :** insère une vue d’un modèle enregistré sur la mise en plan courante. `model_path` doit être un `.sldprt` ou `.sldasm` existant ; `view` choisit l’orientation standard. Le client ouvre le modèle pour lire ses noms de vues localisés, ce qui fonctionne sur les installations chinoises, anglaises et françaises. Les vues ne participent pas encore au retour arrière des fonctions.
- **`base_flange` :** crée un fond de tôle à partir des mêmes profils fermés que l’extrusion. `thickness` est requis ; `radius` vaut l’épaisseur par défaut. SolidWorks crée aussi les fonctions tôlerie et développé. Les plis de bord et constructions soudées ne sont pas encore implémentés.
- **`linear_pattern` / `circular_pattern` / `mirror` / `shell` / `draft` :** agissent sur le solide courant. `seed` peut référencer le `name` d’une fonction précédente de la même réponse ; le client le mappe au nom réel créé dans SolidWorks.
- **`sweep` :** le balayage utilise un profil circulaire de `diameter`. Le chemin est dessiné sur `path_plane`, avec `path_shape` égal à `line` ou `arc` ; `path_length` est en millimètres.
- **`loft` :** les deux profils sont des esquisses sur `plane` et sur un plan décalé de `height` millimètres. `profile1` et `profile2` utilisent les mêmes champs de forme que les fonctions d’esquisse.
- **`rib` :** `length` est la longueur du segment d’esquisse dans le plan choisi. `direction` vaut `x` ou `y` dans ce plan et `y` par défaut ; `two_sided` vaut `true` par défaut. Le segment doit traverser la cavité pour que ses deux extrémités touchent les parois existantes.

### Fonctions relationnelles et avancées

| Type | Paramètres requis | Paramètres optionnels |
|---|---|---|
| `linear_pattern` | `direction`, `count`, `spacing` | `seed`, `count2`, `spacing2`, `flip` |
| `circular_pattern` | `axis`, `count`, `angle` | `seed`, `equal_spacing`, `flip` |
| `mirror` | `plane` | `seed`, `merge` |
| `shell` | `thickness` | `remove_faces`, `outward` |
| `draft` | `angle` | `faces`, `neutral_plane`, `propagation` |
| `sweep` | `diameter`, `path_length` | `path_plane`, `path_shape`, `path_center_x`, `path_center_y` |
| `loft` | `height`, `profile1`, `profile2` | `plane` |
| `rib` | `thickness`, `length` | `plane`, `center_x`, `center_y`, `direction`, `draft_angle`, `two_sided` |

`seed` référence le `name` d’une fonction précédente de la même réponse ; le client le mappe au nom réel créé dans SolidWorks. `sweep` utilise un profil circulaire ; `path_shape` vaut `line` ou `arc`. `loft` crée un plan décalé de `height` millimètres par rapport à `plane`. Pour `rib`, le segment d’esquisse doit traverser la cavité afin que ses deux extrémités touchent les parois existantes.

```json
{
  "features": [
    { "feature_type": "extrude", "name": "Base", "params": { "plane": "前视基准面", "shape": "rectangle", "length": 120, "width": 80, "depth": 12 } },
    { "feature_type": "extrude", "name": "Boss", "params": { "plane": "前视基准面", "shape": "circle", "diameter": 16, "depth": 10, "center_x": -30, "center_y": 0 } },
    { "feature_type": "mirror", "name": "Boss mirror", "params": { "seed": "Boss", "plane": "right" } }
  ]
}
```

### Coordonnées et unités

- **Plan de face :** les axes de l’esquisse sont X et Y ; `center_x` correspond à X et `center_y` à Y.
- **Plan de dessus :** les axes sont X et Z ; `center_y` correspond à Z et doit rester dans l’épaisseur de la base.
- **Plan de droite :** les axes sont Y et Z ; `center_x` correspond à Y et `center_y` à Z.
- **Modèles multi-fonctions :** lisez d’abord `length`, `width` et `depth` de la base, puis calculez les coordonnées suivantes. Ne placez jamais plusieurs fonctions identiques en `(0, 0)`.
- **Unités :** toutes les dimensions du JSON sont en millimètres. Le modeleur convertit en mètres à la frontière COM.

### Note d’implémentation

Le modeleur de la version release dessine les esquisses sur le plan demandé et résout les plans de face, de dessus et de droite dans les interfaces chinoise, anglaise et française. Pour une demande aux quatre coins, le client applique aussi une heuristique qui place les coupes à `±(length / 2 − 10)` et `±(width / 2 − 10)` dans le plan de face X/Y lorsque la demande mentionne explicitement des trous de coin en chinois ou en anglais.

## Décisions de conception

<p align="center">
  <img src="docs/assets/approach.svg" alt="Comparaison de la piste Beta avec génération de code et de la piste Rebuild avec contrat JSON" width="100%">
</p>

<p align="center">
  <sub>Évolution de conception. Beta exécutait du code généré ; Rebuild exécute des données validées.</sub>
</p>

### Des paramètres JSON plutôt que du code généré

La piste Beta laissait le LLM produire du code Python que le client exécutait avec `exec()`. C’était souple et spectaculaire en démonstration, mais fragile en pratique : un appel d’API halluciné pouvait faire planter SolidWorks, la reprise sur erreur était presque impossible et le débogage consistait à lire un code que personne n’avait écrit.

La piste Rebuild traite le LLM comme un **paramétreur guidé par un schéma**. Le modèle remplit un petit gabarit typé. Le client C# possède l’exécution. Si le JSON est valide et que les paramètres passent la validation, les appels de fonctions sont bien formés. Sinon, le serveur rejette la réponse avant que SolidWorks ne soit touché. Il n’y a ni `exec()` ni surface d’injection de code dans le client release.

### Un client mince, un serveur portable

1. **Les clés restent côté serveur par défaut.** Intégrer une clé d’API LLM dans une macro cliente n’est pas acceptable. Lorsqu’un utilisateur choisit d’apporter sa propre clé, l’add-in la chiffre localement avec Windows DPAPI et ne la transmet à son serveur Vulcan que le temps d’une requête.
2. **Les prompts évoluent vite.** Mettre à jour un prompt serveur prend quelques secondes ; livrer un nouvel add-in exige une compilation et une réinstallation.
3. **Le serveur peut tourner sans interface.** Cela préserve la possibilité de traitement par lots, de contrôles CI et d’une future interface web.

### Un workflow, des hôtes minces

`ModelingWorkflow` possède la boucle complète : requête, validation, aperçu, exécution COM, historique et retour arrière. Le volet et le panneau modal sont des hôtes minces qui injectent les callbacks d’aperçu, de confirmation, d’état et d’occupation. `IGenerationClient`, `IModelingBackend` et `IRunHistory` sont les coutures utilisées par les tests client sans dépendance. Côté serveur, `app.py` ne garde que le contrôle d’accès, les routes et le tramage SSE ; l’analyse des requêtes et la génération/réparation vivent dans `services/request_parser.py` et `services/generation.py`.

### Un prompt métier, pas un prompt générique

Les modèles généralistes échouent en CAO non par manque d’intelligence, mais par manque de contexte. Ils ne connaissent pas la différence entre un plan de face et un plan de dessus, ni le fait qu’une coordonnée Z de coupe doit rester dans l’épaisseur de la base.

Vulcan fournit ce contexte via [`system_prompt.py`](server/prompts/system_prompt.py) : correspondances plan-axes, schémas de fonctions, champs propres aux formes, discipline de sortie et règle anti-chevauchement pour les modèles multi-fonctions.

### API d’abord, interface en repli

L’interopérabilité SolidWorks est sensible aux versions. Le modeleur appelle directement les API natives, notamment `FeatureExtrusion3`, `FeatureCut4`, `FeatureRevolve`, `FeatureFillet3` et `InsertFeatureChamfer`. Si un appel d’extrusion ou de coupe traversante échoue, le repli active `RunCommand` et remplit le panneau natif de SolidWorks par des frappes simulées. Les coupes borgnes ne recourent délibérément pas au repli : l’exécution s’arrête avec l’esquisse en place, pour qu’une profondeur simulée ne traverse pas la pièce.

Le repli est pragmatique, pas élégant. Gardez SolidWorks au premier plan pendant la génération, et considérez un repli fréquent comme un signal pour mettre à jour les paramètres d’interopérabilité.

## Ingénierie du prompt

Les prompts se trouvent dans [`server/prompts/`](server/prompts/) et sont versionnés par `PROMPT_VERSION = "3.7.0"`. Les prompts chinois, anglais et français sont natifs, pas traduits à l’exécution ; le serveur choisit selon le champ `language` optionnel (`zh`, `en` ou `fr`) ou détecte la langue du texte. Chaque prompt encode cinq éléments :

1. **Discipline de sortie.** JSON uniquement — pas de Markdown, pas de prose, pas de balises de code.
2. **Règles de coordonnées.** Correspondances axe-plan, avec un exemple travaillé pour une base de 200 × 100 × 20 et quatre trous.
3. **Schéma des fonctions.** Champs requis et optionnels pour tous les types de fonctions pris en charge, plus les paramètres propres aux formes.
4. **Contrainte anti-chevauchement.** Plusieurs fonctions identiques doivent utiliser des coordonnées distinctes ; jamais empilées à l’origine.
5. **Vocabulaire des plans.** Chaque prompt produit les noms que le client résout sur toute interface SolidWorks : chinois `前视基准面` / `上视基准面` / `右视基准面`, anglais `front` / `top` / `right`, français `front` / `dessus` / `droite`.

Le prompt est délibérément séparé de la logique métier pour pouvoir être itéré sans toucher au serveur. L’appel utilise une température basse, car la tâche récompense la cohérence, pas la créativité.

## Démarrage rapide

### Prérequis

| Composant | Exigence |
|---|---|
| Serveur | Python 3.10–3.11 et une clé API compatible OpenAI |
| Client | Windows 10/11, SolidWorks 2025 (testé), .NET Framework 4.8 |
| Outils de build | Visual Studio 2022 avec la charge de travail .NET Desktop |
| Réseau | Le client doit joindre le serveur ; le serveur doit joindre le fournisseur LLM |

### 1. Cloner le dépôt

```bash
git clone https://github.com/Robusr/Vulcan.git
cd Vulcan
```

### 2. Démarrer le serveur

```bash
cd server

python -m venv venv
source venv/bin/activate   # Windows : venv\Scripts\activate

pip install -r requirements.txt
cp .env.example .env
# Éditez .env : clé du fournisseur, URL de base et nom du modèle

python app.py
# → http://127.0.0.1:5000
```

Le serveur écoute `127.0.0.1:5000` par défaut et laisse le mode debug désactivé sauf si `FLASK_ENV=development`. Ne définissez `HOST=0.0.0.0` que derrière un proxy inverse de confiance, et définissez `VULCAN_API_TOKEN` avant d’exposer le service.

### 3. Ou lancer avec Docker

```bash
cd server
docker build -t vulcan-server .
docker run --rm -p 5000:5000 --env-file .env vulcan-server
```

### 4. Vérifier l’API

```bash
curl -s http://127.0.0.1:5000/api/v1/generate \
  -H "Content-Type: application/json" \
  -d '{"prompt":"前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔"}'
```

La réponse est l’arbre de fonctions lui-même, sans enveloppe supplémentaire. Si `VULCAN_API_TOKEN` est défini, ajoutez `-H "Authorization: Bearer $VULCAN_API_TOKEN"`. La première requête peut prendre quelques secondes pendant l’appel au modèle.

### 5. Installer ou compiler le client

**Option A — installateur précompilé.** Les installateurs précompilés peuvent être diffusés via GitHub Releases, ou construits localement. Compilez `Release | x64`, puis exécutez `build_installer.ps1` depuis `client\Vulcan.SolidWorksClient` ; il prépare le payload dans `dist/` et produit `Vulcan Setup/Output/Vulcan-Setup-1.4.0.exe`. L’installateur demande l’élévation, enregistre l’add-in x64 avec `RegAsm` en silence et ne laisse aucune fenêtre de console ouverte. Une fois l’installation terminée, lancez SolidWorks et configurez le client : cliquez sur **设置** dans le volet ou dans l’onglet Vulcan AI, puis saisissez l’URL du serveur, un éventuel jeton partagé et, si vous voulez utiliser votre propre clé, la clé API, l’URL de base et le modèle du fournisseur. Les réglages sont stockés dans `%APPDATA%\Vulcan\settings.json`, les secrets étant chiffrés par Windows DPAPI.

**Option B — compilation depuis les sources.**

1. Ouvrez `client/Vulcan.SolidWorksClient/Vulcan.SolidWorksClient.sln` dans Visual Studio 2022.
2. Restaurez les paquets NuGet (le client utilise `Newtonsoft.Json`).
3. Le projet référence les assemblys d’interopérabilité SolidWorks dans `ReferenceDLL/`. Remplacez ces fichiers si votre version de SolidWorks diffère.
4. Compilez en `Release / x64`. SolidWorks est 64 bits ; ne livrez pas de build x86.
5. Depuis `client\Vulcan.SolidWorksClient`, exécutez `build_installer.ps1` pour préparer le payload, puis lancez `dist\install.bat` depuis une invite de commandes élevée, ou exécutez `RegAsm.exe Vulcan.SolidWorksClient.dll /codebase` directement.
6. Redémarrez SolidWorks et ouvrez une pièce. L’onglet, la barre d’outils et le volet `Vulcan AI` doivent apparaître.
7. Ouvrez **设置** depuis le volet ou l’onglet Vulcan AI et saisissez l’URL de votre serveur, par exemple `https://vulcan.example.com`, ainsi que `VULCAN_API_TOKEN` si le serveur l’exige. Les variables d’environnement équivalentes (`VULCAN_SERVER_URL`, `VULCAN_API_TOKEN`) restent valables et servent de repli lorsque la boîte de dialogue est vide.

### 6. Générer la première pièce

Ouvrez le panneau Vulcan et essayez l’une de ces demandes :

```text
前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔
```

```text
Create a 200 x 100 x 20 mm base on the front plane, with a 10 mm through hole at each corner.
```

```text
Créez une base de 200 x 100 x 20 mm sur le plan de face, avec un trou traversant de 10 mm à chaque coin.
```

Cliquez sur **开始生成** (Générer). L’add-in récupère un arbre de fonctions et ouvre un aperçu JSON éditable. Vérifiez les paramètres, corrigez ce que le modèle a mal compris, puis cliquez sur **执行建模** (Exécuter). C’est seulement à ce moment que le modeleur construit les fonctions, ajuste la vue et laisse un arbre de fonctions éditable. Annuler l’aperçu ne modifie pas le document.

## Parcours d’utilisation

Cette section décrit chaque élément manipulé, de l’installateur à l’arbre de fonctions.

### 1. Installation

1. Lancez `Vulcan-Setup-1.4.0.exe`. Acceptez l’élévation administrateur, lisez la page GPLv3 et conservez le dossier par défaut `{autopf}\Vulcan`.
2. L’installateur copie l’add-in, ses dépendances, les icônes et `install.bat` / `uninstall.bat`, puis exécute `install.bat /quiet` pour enregistrer l’add-in x64 avec `RegAsm`.
3. Vous pouvez aussi extraire `Vulcan-1.4.0-portable.zip` et lancer `install.bat` en administrateur.
4. Redémarrez SolidWorks.

### 2. Ouvrir le panneau

| Élément | Emplacement | Rôle |
|---|---|---|
| Onglet `Vulcan AI` | CommandManager, dernier onglet | Huit commandes sur une seule ligne, de gauche à droite : volet, exemple de cylindre, exemple de plaque, réglages, test de connexion, état, journaux et à propos |
| Barre d’outils `Vulcan AI` | Zone de barres d’outils SolidWorks | Les mêmes huit commandes, avec une icône par commande |
| Volet `Vulcan AI` | Ancre à droite | Surface de saisie principale avec actions rapides, bouton de génération et ligne d’état |
| Panneau de repli | Centre de SolidWorks | Panneau modal de 680 × 520 utilisé uniquement si le volet ne peut pas être créé |
| Fenêtre d’état | Ouverte par **状态** | Santé du serveur, dernière action, nombre de fonctions et dernière erreur |

### 3. Configurer le serveur

Cliquez sur le bouton engrenage (en haut à droite du panneau). La boîte de dialogue est divisée en deux sections, avec six champs et quatre boutons.

| Champ | Signification |
|---|---|
| 服务端地址 | URL du serveur Vulcan, par défaut `http://127.0.0.1:5000` |
| 服务端 Token | Correspond à `VULCAN_API_TOKEN` si le serveur exige un jeton |
| LLM API Key | Votre clé de fournisseur (BYOK) ; laissez vide pour utiliser celle du serveur |
| LLM Base URL | URL de base compatible OpenAI |
| 服务商 | `openai` ou `anthropic` ; détermine la forme de requête envoyée au fournisseur |
| 模型名称 | Nom du modèle, par exemple `gpt-4o-mini` |

| Bouton | Comportement |
|---|---|
| 测试连接 | Appelle `GET /health` et affiche la réponse |
| 打开日志目录 | Ouvre `Desktop\Vulcan_Logs` |
| 取消 | Ferme sans enregistrer |
| 保存 | Écrit `%APPDATA%\Vulcan\settings.json` ; le jeton et la clé BYOK sont chiffrés par DPAPI |

### 4. Décrire la pièce

Saisissez une demande dans la carte blanche, par exemple `在前视基准面拉伸一个直径40，高度60的圆柱体`. Les actions rapides au-dessus remplissent l’exemple de cylindre ou de plaque, testent le serveur, ouvrent la fenêtre d’état ou le dossier des journaux. **开始生成** diffuse `POST /api/v1/generate/stream` et affiche la progression ; en cas d’échec, le client revient à l’endpoint non streamé.

### 5. Vérifier et modifier le JSON

La fenêtre **检查并编辑建模参数** affiche la demande, un éditeur JSON avec validation en direct et les boutons 格式化, 恢复原始, 执行建模 et 取消.

| Élément | Comportement |
|---|---|
| Éditeur JSON | Éditeur sombre avec validation en direct ; conservez `feature_type` (ou `features[]`) et un objet `params` valide |
| 执行建模 | Valide le JSON, ferme l’aperçu et lance le modeleur |
| 取消 | Ferme l’aperçu ; le document reste intact |

### 6. Inspecter le résultat

Le modeleur crée des fonctions natives (ici `凸台-拉伸1` et son esquisse), ajuste la vue et laisse l’état **模型生成完成。** dans le volet. Les journaux client vont dans `Vulcan_Logs\log_YYYYMMDD.txt`, ceux du serveur dans `vulcan_server.log`.

## Installation, mise à niveau et désinstallation

### Prérequis

| Composant | Exigence |
|---|---|
| Système | Windows 10/11, x64 |
| CAO | SolidWorks 2025 (testé) ; les versions antérieures peuvent nécessiter le repli interface |
| Runtime | .NET Framework 4.8 |
| Serveur | Un serveur Vulcan actif, local ou distant |

### Installation

<p align="center">
  <img src="docs/assets/vulcan-install.gif" alt="Assistant d’installation Vulcan : accueil, licence GPLv3, dossier cible et fin" width="100%">
</p>

1. Lancez `Vulcan-Setup-1.4.0.exe` et acceptez l’élévation administrateur.
2. Acceptez la licence GPLv3 et conservez le dossier `{autopf}\Vulcan`, ou choisissez-en un autre.
3. L’installateur copie l’add-in, ses dépendances et les icônes, puis exécute `install.bat /quiet` pour l’enregistrer avec `RegAsm`.
4. Redémarrez SolidWorks ; l’onglet, la barre d’outils et le volet `Vulcan AI` sont disponibles.

Installation silencieuse :

```bat
Vulcan-Setup-1.4.0.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

Variante portable : extrayez `Vulcan-1.4.0-portable.zip` et lancez `install.bat` en administrateur.

### Mise à niveau

Lancez un installateur plus récent sur l’installation existante. Le dossier précédent est conservé et l’add-in réenregistré ; `%APPDATA%\Vulcan\settings.json` n’est pas modifié, donc l’URL du serveur, le jeton et les champs BYOK survivent à la mise à niveau.

### Désinstallation

<p align="center">
  <img src="docs/assets/vulcan-uninstall.gif" alt="Boîte de confirmation du désinstalleur Vulcan" width="72%">
</p>

1. Ouvrez **Paramètres → Applications → Applications installées**, trouvez **Vulcan AI For SolidWorks** et choisissez **Désinstaller**. Vous pouvez aussi lancer `C:\Program Files\Vulcan\unins000.exe`.
2. Confirmez. Le désinstalleur exécute `uninstall.bat /quiet`, désenregistre l’add-in, supprime le dossier et les clés d’add-in SolidWorks.
3. Redémarrez SolidWorks. Les réglages de `%APPDATA%\Vulcan` et les journaux de `Desktop\Vulcan_Logs` sont conservés ; supprimez-les manuellement pour un effacement complet.

Désinstallation silencieuse :

```bat
"C:\Program Files\Vulcan\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

## Tests

La suite serveur utilise le client de test Flask et un client LLM simulé, y compris les cas de révision, de contexte de document et d’auto-réparation. Le client dispose d’un lanceur sans dépendance qui vérifie le validateur, la sérialisation des requêtes (arbre de révision, contexte), le workflow partagé, le comptage de l’historique et le séquencement de modélisation ; les workflows GitHub Actions couvrent la compilation et les deux suites de tests, tandis que l’installateur est construit localement avec `build_installer.ps1`.

```bash
cd server
pip install -r requirements.txt -r requirements-dev.txt
pytest
pip-audit -r requirements.txt
```

```bat
msbuild client\tests\Vulcan.Client.Tests\Vulcan.Client.Tests.csproj /p:Configuration=Release /p:Platform=x64
client\tests\Vulcan.Client.Tests\bin\x64\Release\Vulcan.Client.Tests.exe
```

Une exécution de fumée SolidWorks optionnelle utilise le vrai modeleur, y compris la capture du contexte du document, la géométrie en plan médian et double, les filtres d’arêtes sélectifs, les plans décalés, l’édition de cotes, les esquisses libres, les trous standard, les configurations pilotées par cotes, les vues de mise en plan, les fonds de tôle, la vérification avec instantanés et le retour arrière en une étape. Elle nécessite SolidWorks 2025, ferme les documents qu’elle crée et restaure les préférences de boîte de dialogue qu’elle modifie :

```bat
msbuild tools\SolidWorksVerify\SwVerify.csproj /p:Configuration=Release /p:Platform=x64
tools\SolidWorksVerify\bin\SwVerify.exe
```

Ajoutez `--capture <dir>` pour enregistrer une capture SolidWorks par scénario. La suite couvre **33 scénarios**, dont la vue de mise en plan et le fond de tôle. Le LLM de démonstration et les scripts de médias reproduisent les visuels sans clé API :

```bat
python tools\demo_llm.py --port 5055
set QINIU_API_KEY=demo
set QINIU_BASE_URL=http://127.0.0.1:5055/v1
set QINIU_MODEL=vulcan-demo
python server\app.py
python tools\build_feature_gifs.py --captures <capture-dir> --out docs\assets
tools\UiShot\bin\Debug\net48\UiShot.exe <ui-frames-dir> docs\assets
```

## Configuration

### Environnement serveur

```env
QINIU_API_KEY="sk-xxxxxxxxxxxxxxxx"
QINIU_BASE_URL="https://api.openai.com/v1"
QINIU_MODEL="gpt-4o-mini"
LLM_PROVIDER="openai"

HOST="127.0.0.1"
PORT="5000"
FLASK_ENV="production"
VULCAN_API_TOKEN=""
VULCAN_RATE_LIMIT_PER_MINUTE="60"
VULCAN_RATE_LIMIT_MAX_KEYS="10000"
VULCAN_TRUST_PROXY="false"
VULCAN_ALLOW_CUSTOM_LLM_BASE_URL="true"
MAX_PROMPT_LENGTH="4000"
MAX_TREE_LENGTH="32768"
MAX_CONTEXT_LENGTH="16384"
MAX_REPAIR_ATTEMPTS="1"
LLM_TIMEOUT="30"
LOG_LEVEL="INFO"
LOG_FILE="vulcan_server.log"
```

Les noms `QINIU_*` sont historiques : le premier déploiement utilisait Qiniu Cloud. Ils n’ont de sens que pour `config.py` ; `LLM_PROVIDER` choisit la famille de fournisseur.

| Variable | Valeur par défaut | Rôle |
|---|---|---|
| `QINIU_API_KEY` | aucune | Clé API du fournisseur |
| `QINIU_BASE_URL` | aucune | URL de base compatible OpenAI |
| `QINIU_MODEL` | `gpt-oss-120b` | Nom du modèle |
| `LLM_PROVIDER` | `openai` | Famille de fournisseur : `openai` (chat completions) ou `anthropic` (Messages API) |
| `HOST` | `127.0.0.1` | Adresse d’écoute ; n’utilisez `0.0.0.0` que derrière un proxy inverse de confiance |
| `PORT` | `5000` | Port du serveur |
| `FLASK_ENV` | `production` | Définissez `development` pour activer le mode debug Flask |
| `VULCAN_API_TOKEN` | aucune | Jeton Bearer optionnel exigé des clients |
| `VULCAN_RATE_LIMIT_PER_MINUTE` | `60` | Limite par IP pour l’endpoint de génération ; `0` la désactive |
| `VULCAN_RATE_LIMIT_MAX_KEYS` | `10000` | Nombre maximal de clés suivies ; les plus anciennes sont évincées |
| `VULCAN_TRUST_PROXY` | `false` | Fait confiance à un saut de proxy pour `X-Forwarded-For` et `X-Forwarded-Proto` |
| `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL` | `true` | Autorise la surcharge `X-LLM-Base-URL` par requête ; passez à `false` sur un serveur partagé |
| `MAX_LLM_API_KEY_LENGTH` | `512` | Longueur maximale acceptée pour une clé BYOK |
| `MAX_LLM_BASE_URL_LENGTH` | `512` | Longueur maximale acceptée pour une URL de base personnalisée |
| `MAX_PROMPT_LENGTH` | `4000` | Longueur maximale du prompt en caractères |
| `MAX_TREE_LENGTH` | `32768` | Nombre maximal de caractères pour `current_tree` en mode révision |
| `MAX_CONTEXT_LENGTH` | `16384` | Nombre maximal de caractères pour le `context` du document |
| `MAX_REPAIR_ATTEMPTS` | `1` | Nombre de nouvelles tentatives pour une sortie rejetée ; `0` désactive l’auto-réparation |
| `LLM_TIMEOUT` | `30` | Délai d’expiration de l’appel au fournisseur en secondes |
| `LOG_LEVEL` | `INFO` | Niveau de journalisation ; les prompts ne sont journalisés qu’en longueur à INFO |
| `LOG_FILE` | `vulcan_server.log` | Fichier de journal avec rotation |

### Exemples de fournisseurs

| Fournisseur | `QINIU_BASE_URL` | Exemple de modèle |
|---|---|---|
| OpenAI | `https://api.openai.com/v1` | `gpt-4o-mini` |
| DeepSeek | `https://api.deepseek.com/v1` | `deepseek-chat` |
| Qwen (mode compatible DashScope) | `https://dashscope.aliyuncs.com/compatible-mode/v1` | `qwen-plus` |
| Ollama | `http://localhost:11434/v1` | un modèle servi localement |
| vLLM | `http://localhost:8000/v1` | votre modèle servi |
| Anthropic | `https://api.anthropic.com/v1` avec le fournisseur `anthropic` | `claude-opus-5-5` |

Utilisez un modèle fort en suivi d’instructions et fiable en sortie JSON. Les modèles faibles produisent les échecs classiques : balises Markdown, prose avant le JSON ou coordonnées qui se chevauchent.

### Réglages du client

L’add-in se configure dans sa propre boîte de dialogue : cliquez sur **设置** dans le volet ou dans l’onglet Vulcan AI.

| Champ | Rôle |
|---|---|
| URL du serveur | Le serveur Vulcan, par exemple `https://vulcan.example.com` |
| Jeton du serveur | Correspond à `VULCAN_API_TOKEN` lorsque le serveur exige un jeton Bearer |
| Clé API LLM | Votre propre clé de fournisseur ; laissez vide pour utiliser celle du serveur |
| URL de base LLM | URL de base compatible OpenAI de votre fournisseur |
| Fournisseur | `openai` ou `anthropic` ; détermine le format de requête envoyé au fournisseur |
| Modèle | Nom du modèle, par exemple `gpt-4o-mini` |

La boîte de dialogue propose aussi **测试连接** (test de santé), **打开日志目录** (ouvrir le dossier des journaux), **取消** (annuler) et **保存** (enregistrer). Les réglages sont écrits dans `%APPDATA%\Vulcan\settings.json` ; `ServerToken` et `LlmApiKey` sont chiffrés par Windows DPAPI pour l’utilisateur courant, donc le fichier n’est pas portable d’une machine ou d’un compte à l’autre et ne doit jamais être versionné.

L’ordre de résolution de l’URL du serveur est : argument explicite du constructeur → boîte de dialogue → `VULCAN_SERVER_URL` → `http://127.0.0.1:5000`. Le jeton suit le même ordre. Les remplacements LLM sont envoyés au serveur via les en-têtes `X-LLM-API-Key`, `X-LLM-Base-URL`, `X-LLM-Model` et `X-LLM-Provider` ; les champs vides sont omis et le serveur retombe sur sa configuration `QINIU_*` et `LLM_PROVIDER`.

Les variables d’environnement restent utiles pour les déploiements scriptés ou partagés :

```bat
setx VULCAN_SERVER_URL "https://vulcan.example.com"
setx VULCAN_API_TOKEN "your-shared-token"
```

Les hôtes non locaux doivent utiliser HTTPS, sauf si `VULCAN_ALLOW_INSECURE=true` est défini pour un réseau local de confiance.

### Réglages

- `temperature 0.05`, `top_p 0.95`, `max_tokens 2048` dans [`providers.py`](server/services/providers.py) contrôlent l’appel au modèle.
- `MAX_REPAIR_ATTEMPTS = 1` dans [`config.py`](server/config.py) contrôle le nombre de renvois d’une sortie rejetée. `0` désactive l’auto-réparation.
- `LLM_TIMEOUT = 30` dans [`config.py`](server/config.py) contrôle le délai côté serveur.
- `ApiClient` utilise un délai client de 120 secondes pour laisser le serveur attendre une réponse lente du modèle et une tentative de réparation. Gardez-le au-dessus de `(MAX_REPAIR_ATTEMPTS + 1) * LLM_TIMEOUT`.

## Référence API

### `GET /health`

Contrôle de disponibilité sans authentification, utilisé par le bouton **测试连接** de l’add-in. Il renvoie le nom du modèle configuré et n’exige pas de jeton Bearer.

```json
{"status": "ok", "model": "gpt-oss-120b"}
```

### `POST /api/v1/generate`

Requête :

```json
{
  "prompt": "前视基准面拉伸200x100x20底座，四角各打一个直径10mm通孔"
}
```

| Champ | Type | Obligatoire | Remarques |
|---|---|---|---|
| `prompt` | string | oui | Demande en langage naturel ; au-delà de `MAX_PROMPT_LENGTH`, la requête est refusée |
| `language` | string | non | `zh`, `en` ou `fr` ; détecté depuis le prompt s’il est omis |
| `current_tree` | object | non | Active le mode révision. Arbre de fonctions valide courant ; le serveur renvoie un arbre complet révisé. Limité par `MAX_TREE_LENGTH` et validé selon les mêmes règles qu’une réponse du modèle. |
| `context` | object | non | Instantané du document en lecture seule : `document_type`, `document_name`, `units`, `body_count`, `feature_count`, `bbox_mm`, `features` et `selection`. Les clés inconnues sont ignorées ; limité par `MAX_CONTEXT_LENGTH`. |

Une requête de révision ajoute l’arbre courant et, éventuellement, le contexte du document :

```json
{
  "prompt": "把四个孔改成直径 12mm，离边 15mm",
  "current_tree": {
    "features": [
      {
        "feature_type": "extrude",
        "params": { "plane": "前视基准面", "shape": "rectangle", "length": 200, "width": 100, "depth": 20 }
      }
    ]
  },
  "context": {
    "document_type": "part",
    "units": "mm",
    "body_count": 1,
    "feature_count": 5,
    "bbox_mm": [0, 0, 0, 200, 100, 20],
    "features": [
      {
        "name": "Boss-Extrude1",
        "type": "Extrusion",
        "dimensions": [
          { "full_name": "D1@Sketch1@Part.Part", "name": "D1@Sketch1", "value_mm": 50 }
        ]
      }
    ],
    "selection": [{ "type": "face", "normal": [0, 0, 1], "radius_mm": 5 }]
  }
}
```

Succès — `200 OK` avec l’arbre de fonctions :

```json
{
  "model_name": "Mounting plate",
  "features": [
    {
      "feature_type": "extrude",
      "name": "Base",
      "params": {
        "plane": "前视基准面",
        "shape": "rectangle",
        "length": 200,
        "width": 100,
        "depth": 20
      }
    }
  ]
}
```

Les erreurs utilisent une petite enveloppe :

```json
{
  "message": "缺少必要字段: prompt",
  "status": "error"
}
```

| Statut | Condition |
|---|---|
| `400` | `prompt` absent, non textuel, trop long ou vide ; aucune enveloppe de fonctions valide ; paramètres de fonction invalides ; ou `current_tree` / `context` invalide ou trop volumineux |
| `401` | `VULCAN_API_TOKEN` est défini et le jeton Bearer est absent ou incorrect |
| `429` | La limite par IP est dépassée |
| `503` | Le fournisseur LLM est injoignable ou la requête a expiré |
| `500` | La réponse du LLM est illisible, ou une erreur serveur inconnue est survenue |

**En-têtes de clé personnelle (facultatifs).** L’add-in peut remplacer le fournisseur du serveur pour une requête donnée :

| En-tête | Rôle |
|---|---|
| `X-LLM-API-Key` | Clé du fournisseur, utilisée pour cette requête uniquement |
| `X-LLM-Base-URL` | URL de base compatible OpenAI ; ignorée si `VULCAN_ALLOW_CUSTOM_LLM_BASE_URL=false` |
| `X-LLM-Model` | Nom du modèle |
| `X-LLM-Provider` | `openai` ou `anthropic` ; choisit la forme de requête. Retombe sur `LLM_PROVIDER` si absent. |

Les en-têtes absents retombent sur `QINIU_*` et `LLM_PROVIDER`. Les valeurs sont limitées en longueur, l’URL de base doit commencer par `http` ou `https`, et ni les clés ni les prompts ne sont écrits dans le journal du serveur.

### `POST /api/v1/generate/stream`

Même corps de requête et mêmes en-têtes que `/api/v1/generate`. La réponse est `text/event-stream` ; chaque événement est une ligne `data:` contenant un objet JSON.

| Événement | Charge utile |
|---|---|
| `delta` | `{"type":"delta","text":"..."}` pour chaque fragment du fournisseur |
| `status` | `{"type":"status","message":"...","attempt":1}` pendant que le serveur répare une sortie rejetée |
| `result` | `{"type":"result","data":{...},"meta":{"repair_attempts":0}}` avec l’arbre de fonctions validé |
| `error` | `{"type":"error","message":"...","status":400}` si la requête ou la sortie est invalide |

Le serveur accumule le texte, analyse le JSON et applique la même validation que l’endpoint non streamé. Une réponse non streamée signale les réparations via l’en-tête `X-Vulcan-Repair-Attempts`.

**Confidentialité.** Le contexte de document optionnel est envoyé au fournisseur de modèle configuré. Il contient le nom du document, les unités, la boîte englobante, les noms des fonctions de premier niveau et la géométrie des objets sélectionnés ; il ne contient jamais le contenu des fichiers.

**Sécurité.** Le serveur prend en charge un jeton Bearer optionnel et une limitation par IP. Il ne termine pas TLS et n’a pas de comptes utilisateurs. Gardez `HOST=127.0.0.1` ou placez-le derrière un proxy inverse TLS, définissez `VULCAN_API_TOKEN`, et n’activez jamais le mode debug Flask en production.

## Structure du projet

```text
Vulcan/
├── README.md                     # Anglais (par défaut)
├── README.zh-CN.md               # Chinois simplifié
├── README.fr.md                  # Français
├── SECURITY.md                   # Politique de sécurité et rotation des clés
├── pyproject.toml                # Configuration Ruff, Black et mypy
├── client/                       # Client C# / WPF actif
│   ├── Vulcan.SolidWorksClient/
│   │   ├── Core/                 #   SwAddIn — enregistrement COM et cycle de vie
│   │   ├── Models/               #   ModelData, DocumentContext — types de requête et réponse
│   │   ├── Services/             #   ApiClient, ModelingWorkflow, classes partielles SwModeler,
│   │   │                         #   ModelingEngine, historique, VulcanStatus, validateur
│   │   ├── UI/                   #   MainWindow, volet, Settings, Preview, History, Status
│   │   ├── icons/                #   Icônes de marque et bandes d’icônes de commandes
│   │   ├── ReferenceDLL/         #   Assemblys d’interopérabilité SolidWorks
│   │   ├── Vulcan Setup/         #   Installateur Inno Setup
│   │   ├── packaging/            #   scripts install/uninstall
│   │   └── build_installer.ps1   #   Prépare dist et construit l’installateur
│   └── tests/Vulcan.Client.Tests/ #   Lanceur de tests validation, workflow, requêtes et historique (CI)
├── server/                       # Serveur Flask actif
│   ├── app.py                    #   Routes Flask, contrôle d’accès et tramage SSE
│   ├── config.py                 #   Configuration par environnement
│   ├── .env.example              #   Modèle fournisseur, authentification et serveur
│   ├── Dockerfile                #   Image python:3.11-slim + gunicorn
│   ├── prompts/                  #   Prompts système zh/en/fr versionnés
│   ├── services/                 #   Orchestration de génération, analyse des requêtes, client LLM et validateur
│   ├── tests/                    #   Suite pytest
│   └── utils/                    #   Journalisation, limitation de débit et exceptions
├── archive/                      # Code historique conservé pour référence
│   └── beta/                     #   Ancienne piste de génération de code
│       ├── client-csharp-beta/   #     Prototype d’onglet et de groupes de commandes
│       ├── client-python-beta/   #     Client PyQt5 avec exécution par exec()
│       └── server-python-beta/   #     Serveur FastAPI + AsyncOpenAI
├── docs/
│   └── assets/                   #   Figures, captures et GIF communs aux trois README
├── scripts/                      # Scripts de maintenance
└── tools/                        # SolidWorksVerify et outils de médias de démonstration
```

**Notes sur le dépôt.** Le client maintenu se trouve dans `client/Vulcan.SolidWorksClient` ; `Core/SwAddIn.cs` gère l’enregistrement COM et le câblage des commandes. La piste beta est archivée sous `archive/beta/` et n’est plus maintenue. Les artefacts de build, journaux, fichiers `.env` et le payload de l’installateur ne sont pas suivis par Git.

## Compatibilité et périmètre actuel

| Domaine | État |
|---|---|
| SolidWorks | Construit et testé avec SolidWorks 2025 (`FeatureExtrusion3`, `FeatureCut4`, `FeatureRevolve`, `FeatureFillet3`, `InsertFeatureChamfer`). Les versions antérieures peuvent nécessiter des ajustements de paramètres ou le repli interface ; elles ne font pas partie de la matrice testée. |
| Plateforme client | Windows uniquement, x64, .NET Framework 4.8. |
| Plateforme serveur | Python 3.10–3.11 ; local, Docker ou sans interface. |
| Types de fonctions | `extrude`, `cut`, `revolve`, `fillet`, `chamfer`, `linear_pattern`, `circular_pattern`, `mirror`, `shell`, `draft`, `sweep`, `loft`, `rib`, `counterbore`, `countersink`, `hole_array`, `sketch`, `note`, `insert_component`, `drawing_view`, `base_flange` et `edit_dimension` sont implémentés ; `configurations` fournit les familles pilotées par cotes. |
| Plans | Le modeleur route les plans de face, de dessus et de droite et résout les noms chinois, anglais et français. |
| Validation | Le serveur contrôle l’enveloppe et valide les paramètres des fonctions ; la désérialisation et les valeurs par défaut sont dans le client C#. |
| Authentification | Jeton Bearer optionnel (`VULCAN_API_TOKEN`) et limitation par IP. TLS et comptes utilisateurs restent du ressort d’un proxy inverse. |
| Qualité du LLM | La latence et la justesse dépendent du fournisseur. Utilisez un modèle fort en suivi d’instructions. |

## Dépannage

| Symptôme | Cause probable | Solution |
|---|---|---|
| L’onglet `Vulcan AI` n’apparaît pas | L’add-in n’est pas enregistré, ou la compilation cible x86 | Compilez la configuration x64 Release, exécutez `install.bat` ou `RegAsm` en administrateur, redémarrez SolidWorks |
| « Connexion refusée » | Le serveur ne tourne pas, ou `VULCAN_SERVER_URL` est incorrect | Lancez `python app.py` ; vérifiez l’hôte et le port ; ouvrez le pare-feu |
| Aucun document actif | SolidWorks n’a pas de pièce ouverte | Créez ou ouvrez une pièce, puis relancez la génération |
| L’esquisse apparaît, l’extrusion échoue | Incompatibilité d’interopérabilité ou état SolidWorks obsolète | Consultez `Desktop/Vulcan_Logs` ; mettez à jour les paramètres de `FeatureExtrusion3` ; gardez SolidWorks au premier plan |
| Le congé ou le chanfrein échoue | Le rayon ou la distance est trop grand, ou le solide n’a pas d’arêtes | Réduisez la valeur, vérifiez la base et consultez `Vulcan_Logs` |
| La révolution échoue | Le profil est sur l’axe de révolution ou le traverse | Éloignez `center_x` ou `center_y` de l’axe |
| Les tests serveur échouent après installation | Les dépendances de développement manquent | Lancez `pip install -r requirements.txt -r requirements-dev.txt` |
| Le LLM renvoie une réponse vide ou mal formée | Le modèle a ignoré le contrat JSON | Passez à un modèle plus fort, baissez `temperature`, consultez `vulcan_server.log` |
| La requête expire | Le modèle dépasse 30 secondes | Augmentez `LLM_TIMEOUT` et le délai de `ApiClient` ensemble |
| Une demande en chinois ou en français est mal comprise | Le modèle manque de vocabulaire technique multilingue | Utilisez un modèle multilingue ; le prompt système est en chinois |
| La compilation échoue sur les références SolidWorks | `ReferenceDLL/` ne correspond pas à votre version de SolidWorks | Remplacez les assemblys d’interopérabilité dans `ReferenceDLL/` par des versions correspondantes |
| L’enregistrement de l’installateur échoue | SolidWorks tourne, ou le shell n’est pas élevé | Fermez SolidWorks et relancez l’installateur en administrateur |
| La boîte de dialogue ne joint pas le serveur | URL erronée, serveur arrêté ou jeton incorrect | Utilisez **测试连接** ; vérifiez `VULCAN_SERVER_URL` et la console du serveur |
| Le fournisseur renvoie `401` ou `403` | La clé personnelle est invalide, expirée ou sans accès au modèle | Saisissez à nouveau la clé dans **设置** ; vérifiez la console du fournisseur |
| L’aperçu refuse le JSON modifié | La modification ne respecte plus le contrat | Conservez `feature_type` (ou `features`) et un objet `params` ; voir le contrat JSON |
| Les réglages ne sont pas conservés | `%APPDATA%\Vulcan` n’est pas accessible en écriture, ou le profil Windows a changé | Vérifiez les droits du dossier ; les secrets sont chiffrés par Windows utilisateur |
| L’onglet manque après une réinstallation | Un ancien enregistrement pointe vers l’ancien chemin de DLL | Exécutez `uninstall.bat` en administrateur, puis réinstallez |
| Les icônes sont vides ou l’onglet reste vide | Les bandes d’icônes manquent près de la DLL, ou SolidWorks a mis en cache un ancien groupe | Relancez l’installateur et vérifiez la présence de `icons\commands\strip_*.png` ; redémarrez SolidWorks |
| La pièce apparaît mais les trous sont mal placés | Le plan ou la convention de coordonnées ne correspond pas à la demande | Inspectez le JSON renvoyé ; l’heuristique des quatre coins travaille en X/Y sur le plan de face |

Les journaux serveur sont écrits dans `vulcan_server.log` dans le répertoire de travail, avec rotation à 5 Mo, et ne sont pas suivis par Git. À INFO, les prompts ne sont journalisés qu’en longueur ; définissez `LOG_LEVEL=DEBUG` pour le contenu complet en local. Les journaux client sont écrits dans `Vulcan_Logs/log_YYYYMMDD.txt` sur le bureau.

## Notes de version

Les notes de version restent dans le README pour que le comportement documenté et le code livré restent cohérents.

### 1.4.0

- Ajout de la révision itérative : la fenêtre d’aperçu accepte des instructions de suivi et envoie `current_tree` ; le serveur renvoie et valide l’arbre complet révisé.
- Les requêtes de génération et de révision peuvent joindre un contexte de document (unités, boîte englobante, noms de fonctions, sélection) pour résoudre les références.
- Le serveur renvoie une fois au modèle une sortie rejetée avec les erreurs de validation (`MAX_REPAIR_ATTEMPTS`), expose `X-Vulcan-Repair-Attempts` et émet un événement `status` en flux.
- Ajout d’un historique local (50 dernières exécutions) avec rejeu, réutilisation du prompt, copie JSON et statut par exécution.
- Retour arrière en une étape de la dernière génération en supprimant dans l’ordre inverse les fonctions créées. Il ne dépend pas de l’API undo de SolidWorks, qui déclenche une erreur `RPC_E_SERVERFAULT` sur la création groupée de fonctions dans SolidWorks 2025. **修改本次结果** effectue le retour arrière puis rouvre l’aperçu.
- Ajout des conditions de fin (`mid_plane`, `through_all`, `through_next`, double `depth2`) et des filtres d’arêtes pour congés/chanfreins (`axis_x/y/z`, `circular`).
- Ajout de `edit_dimension` pour modifier les cotes pilotantes existantes depuis le contexte ; le retour arrière restaure les valeurs précédentes. Le contexte inclut désormais les cotes des fonctions.
- Ajout de `plane_offset` pour les plans de référence décalés ; les extrusions et coupes peuvent y esquisser, et le retour arrière supprime le plan.
- Ajout de la vérification géométrique à l’exécution et d’instantanés BMP : chaque exécution enregistre le nombre de corps, la boîte englobante, le volume et des avertissements ; la fenêtre de résultat affiche l’instantané et les mesures, et l’historique conserve le résultat.
- Ajout des esquisses libres (`line`, `arc`, `circle`, `polyline`) référencées par `seed` pour les extrusions/coupes.
- Ajout des trous métriques standard : ISO 273 (`close`/`normal`/`loose`) et forets de taraudage via `thread`/`hole_style` ; les filets cosmétiques ne sont pas encore créés.
- Ajout des configurations pilotées par cotes : un tableau racine `configurations` remplace `Feature.parameter` par configuration SolidWorks ; le retour arrière les supprime.
- Ajout des vues de mise en plan : `drawing_view` insère une vue standard d’une pièce/assemblage enregistré et résout les noms de vues localisés.
- Ajout des fonds de tôle : `base_flange` utilise un profil fermé, une épaisseur et un rayon de pliage ; SolidWorks génère la tôlerie et le développé.
- Le contrat du prompt passe à `PROMPT_VERSION = "3.7.0"` avec des ajouts natifs pour la révision, le contexte, les conditions de fin, les filtres d’arêtes, l’édition de cotes, les esquisses, les trous standard, les configurations, les vues et les fonds de tôle.
- Le volet de tâches propose désormais des exemples pour les trous standard, les esquisses libres, les familles, la tôlerie et les vues, avec bannière d’état colorée, progression occupée, action d’effacement et raccourci Ctrl+Entrée.
- Ajout d’un LLM de démonstration déterministe, d’une galerie de six GIF issus de vraies exécutions SolidWorks, de captures du volet/de l’aperçu/du résultat et de scripts de médias reproductibles.
- Le volet et le panneau modal peuvent annuler une requête en cours ; la génération et la révision indiquent si le serveur a réparé sa sortie.
- Client refactorisé autour d’un `ModelingWorkflow` partagé et modeleur de 3 300 lignes découpé en classes partielles ciblées ; côté serveur, l’analyse des requêtes et la génération sont sorties de `app.py`.

### 1.3.0

- Ajout des fonctions natives `linear_pattern`, `circular_pattern`, `mirror`, `shell`, `draft`, `sweep`, `loft` et `rib`.
- Contrat du prompt passé à `PROMPT_VERSION = "3.0.0"` et documentation anglaise, chinoise et française mise à jour.
- Refonte de l’interface : thème partagé, panneau redimensionnable avec exemples, éditeur JSON sombre avec validation en direct et boîte de réglages groupée avec secrets masqués.
- Le JSON modifié est validé côté client selon les mêmes règles que le serveur avant d’être appliqué à SolidWorks.
- Correction de `propagation` pour le dépouille, du repli sur les coupes borgnes, de l’heuristique des quatre trous, du contrôle du document pièce, de la vérification du coque, du mapping des noms de fonctions entre deux exécutions et de la seconde direction des motifs linéaires.
- Le serveur rejette les réponses mélangeant `feature_type` et `features` et valide la géométrie simple par rapport au bloc de base : limites des trous, taille des congés et chanfreins, épaisseur de coque et étendue des motifs.
- En cas d’échec, le client indique combien de fonctions ont été créées ; les builds Release ne nécessitent plus d’enregistrement COM élevé.
- L’état de limitation est borné, un mode proxy de confiance optionnel corrige l’IP client, et la CI exécute désormais ruff, Black, mypy et les tests de validation du client.
- Les esquisses portent désormais des cotes pilotantes : diamètre de cercle, longueur et largeur de rectangle, côté de polygone, rayon et entraxe de lumière, et longueur de ligne pour les nervures et trajectoires de balayage. La position du profil reste définie par les coordonnées, et les ellipses restent purement géométriques.
- Vérifié sous SolidWorks 2025 SP0 avec une exécution COM automatisée (`tools/SolidWorksVerify`) : les cotes demandées sont créées et la modification d’un diamètre reconstruit le corps.
- Ajout des fonctions de trou `counterbore`, `countersink` et `hole_array`, de `insert_component` pour les assemblages et de `note` pour les mises en plan.
- Prompts natifs anglais et français, champ `language` optionnel, adaptateurs `openai` et `anthropic`, endpoint SSE avec progression côté client.
- Extraction de `ModelingEngine` derrière l’interface `IFeatureBackend` : la CI client vérifie l’ordre, la résolution des graines et les échecs partiels avec un backend simulé.
- Ajout d’un volet des tâches ; la commande de volet ouvre le volet et retombe sur la fenêtre modale s’il est indisponible.
- Correction des coupes borgnes avec les paramètres bidirectionnels de `FeatureCut4` et une nouvelle tentative dans le sens opposé.
- Le volet des tâches héberge le panneau WPF via `SetParent` et reste interactif ; la commande de volet retombe sur le panneau modal si l’hôte échoue.
- Pendant une exécution, le client désactive temporairement la boîte de dialogue de saisie de cote de SolidWorks puis restaure le réglage, afin que les cotes soient ajoutées sans confirmation manuelle.
- Ajout d’une barre d’outils CommandManager Vulcan et d’un onglet de ruban avec une icône par commande (volet, exemples, réglages, test de connexion, état, journaux, à propos), d’une barre d’actions rapides dans le volet et d’une fenêtre d’état affichant la santé du serveur et la dernière exécution.
- L’onglet Vulcan AI place désormais chaque commande dans sa propre boîte, ce qui garde les huit commandes sur une seule ligne de gauche à droite au lieu de les replier en grille ; les glyphes des commandes sont également agrandis d’environ 25 % dans les tuiles fixes de 20 px.
- Mise à jour des médias du README avec de vraies captures SolidWorks 2025 (onglet, volet, fenêtre d’état) et deux GIF : visite des commandes et génération de bout en bout.
- Unification de la marque et de l’interface autour d’un système minimal noir et rouge : nouveau sigle V, bannières, icônes de commandes, visuels d’installateur, thème WPF et captures/GIF actualisés.

### 1.2.1

- Icônes de marque multi-tailles sur le ruban, la barre d’outils et les boutons.
- Panneau, boîte de réglages et aperçu JSON redessinés.
- Installateur GPLv3 avec page de licence, assistant moderne, enregistrement silencieux et désinstallation propre.
- Réglages « apportez votre clé » chiffrés par Windows DPAPI.
- GIF d’installation, de workflow et de désinstallation avec légendes dans ce README.

## Feuille de route

- [x] Routage général des plans de référence.
- [x] Fonctions révolution, congé et chanfrein.
- [x] Fonctions balayage, lissage et nervure.
- [x] Répétitions linéaires/circulaires et symétrie.
- [x] Assistant de perçage et améliorations des tableaux de trous.
- [x] Prompts système natifs en anglais et en français, pas seulement le comportement multilingue du modèle.
- [x] Adaptateurs de fournisseurs et réponses en flux.
- [x] Authentification Bearer optionnelle et limitation par IP.
- [x] Réglages de fournisseur avec clé personnelle, chiffrée localement par Windows DPAPI.
- [x] Aperçu JSON éditable avant exécution.
- [x] Scripts d’installation et de désinstallation silencieux et auto-élevés.
- [x] Tests de régression des prompts et workflow CI Python.
- [x] Couche COM simulée pour la CI client.
- [x] Interface en volet des tâches au lieu d’un panneau modal.
- [x] Opérations au niveau assemblage et annotations de mise en plan.
- [x] Révision itérative depuis l’aperçu avec l’arbre de fonctions courant.
- [x] Génération consciente du document (unités, boîte englobante, noms de fonctions, sélection).
- [x] Réparation automatique des sorties rejetées.
- [x] Historique local, rejeu et retour arrière en une étape.
- [x] Conditions de fin et filtres d’arêtes pour congés/chanfreins.
- [x] Édition des cotes existantes avec retour arrière.
- [x] Plans de référence décalés pour esquisses, extrusions et coupes.
- [x] Vérification géométrique à l’exécution et instantanés.
- [x] Esquisses libres et trous métriques standard.
- [x] Configurations pilotées par cotes et familles de pièces.
- [x] Vues de mise en plan ; l’insertion d’assemblage existe déjà.
- [x] Fond de tôle.
- [ ] Contraintes d’assemblage, plis de bord et constructions soudées.

Tous les éléments prévus de la feuille de route sont terminés. Les nouveaux travaux sont suivis dans les issues GitHub.

## Contribuer

Les pull requests sont les bienvenues. Pour les changements importants, ouvrez d’abord une issue afin de discuter de l’approche.

Domaines où l’aide est précieuse :

- **Fonctions :** ajouter de nouveaux types et gestionnaires de formes dans `SwModeler`.
- **Fournisseurs :** abstraire davantage le client LLM et ajouter des adaptateurs.
- **Tests :** étendre les tests Python et construire une abstraction COM exécutable en CI.
- **Documentation :** améliorer les trois README ou ajouter des captures et exemples localisés.

Avant d’ouvrir une pull request, lancez `pytest`, `pip-audit` et le lanceur de tests client, exécutez au moins un prompt de bout en bout et gardez `.env`, journaux et artefacts de build hors du commit. Le projet est sous GPLv3 ; les contributions sont acceptées sous la même licence.

## Licence

Distribué sous **GNU General Public License v3.0**. Les œuvres dérivées doivent également être open source sous GPLv3. Voir [LICENSE](LICENSE) pour le texte complet.

---

<p align="center">
  <sub>Conçu par <a href="https://github.com/Robusr">Robusr</a> — parce qu’apprendre SolidWorks ne devrait pas exiger un manuel de 200 pages.</sub>
</p>
