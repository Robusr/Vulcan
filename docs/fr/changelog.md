# Notes de version

Historique des versions. Voir la [liste de publication](release.md) pour le packaging et le tag.

## Archivage

- 22 décembre 2026 : le dépôt a été archivé et passé en lecture seule. Les nouvelles générations de modèles publiées par Anthropic (Claude) et OpenAI ont remodelé le domaine pour lequel Vulcan avait été conçu et dépassé son approche fondée sur un contrat de prompt ; le mainteneur a donc figé le projet à sa dernière version complète. La version 1.4.0 est la version finale ; aucune nouvelle fonctionnalité, correction, mise à jour des dépendances ou correctif de sécurité ne sera publié. Le code et les guides restent disponibles pour consultation et pour fork sous GPLv3 ; voir `ARCHIVE.md` à la racine du dépôt.

## Versions

### 1.4.0

- Documentation scindée en un site trilingue `docs/en`, `docs/zh` et `docs/fr` avec portail, JSON Schema, OpenAPI, CHANGELOG, guide de contribution, guide de mise à niveau et vérificateur de liens.
- Correction de l’enregistrement de l’add-in sous SolidWorks 2025 : l’installateur écrit désormais le `CodeBase` de la sous-clé versionnée `InprocServer32` et supprime les anciennes sous-clés, qui forçaient SolidWorks à charger un ancien assembly.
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
