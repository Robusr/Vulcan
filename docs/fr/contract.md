# Contrat JSON

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/contract.md">English</a> · <a href="../zh-CN/contract.md">简体中文</a></p>

Schéma lisible par machine : [schema.json](https://github.com/Robusr/Vulcan/blob/main/docs/schema.json).


## Enveloppe et arbre de fonctions

<p align="center">
  <img src="../assets/contract.svg" alt="Arbre de fonctions JSON annoté : enveloppe, ordre, formes, unités et placement, et bibliothèque de fonctions" width="100%">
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
