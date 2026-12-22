> [!IMPORTANT]
> **Vulcan est archivé.** Depuis le 22 décembre 2026, ce dépôt est en lecture seule et n’est plus maintenu : il n’y aura plus de nouvelle version, de correction de bogue, de mise à jour des dépendances ni de correctif de sécurité, et la version 1.4.0 est la version finale. Avec la sortie, en décembre 2026, de GPT-Ada d’OpenAI et de Claude Opus 5.6 d’Anthropic, Robusr Guo (GitHub : [@Robusr](https://github.com/Robusr)) a jugé le moment venu de laisser se reposer ce pont fondé sur un contrat de prompt entre les modèles de langage et SolidWorks. Le code, la documentation et l’historique des versions restent disponibles pour consultation et pour fork sous GPLv3. Voir [ARCHIVE.md](ARCHIVE.md) pour les raisons de l’archivage, comment exécuter ou forker le projet et ce qui n’est plus pris en charge.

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
  <img src="https://img.shields.io/badge/status-archived-lightgrey?style=flat-square" alt="Archivé">
</p>

<p align="center">
  <a href="README.md">English</a> ·
  <a href="README.zh-CN.md">简体中文</a> ·
  <a href="README.fr.md"><strong>Français</strong></a> ·
  <a href="https://robusr.github.io/Vulcan/"><strong>Site de documentation</strong></a>
</p>

<p align="center">
  <a href="#vue-densemble">Vue d’ensemble</a> ·
  <a href="#origine-du-nom">Origine du nom</a> ·
  <a href="#ce-quil-fait">Ce qu’il fait</a> ·
  <a href="#capacités">Capacités</a> ·
  <a href="#galerie-de-fonctions">Galerie</a> ·
  <a href="#architecture-du-système">Architecture</a> ·
  <a href="#démarrage-rapide">Démarrage rapide</a> ·
  <a href="#documentation">Documentation</a> ·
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
- **`client/` et `server/`** — l’architecture finale (version 1.4.0). Le LLM renvoie un arbre de fonctions JSON typé, exécuté de manière déterministe par un add-in C#.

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
  <img src="docs/assets/feature-configurations.png" alt="Configurations pilotées par cotes L80, W40 et H12" width="49%">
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


## Documentation

Les guides détaillés se trouvent dans [`docs/fr/`](docs/fr/index.md) :

- [Prise en main](docs/fr/getting-started.md) — installer, configurer et générer la première pièce
- [Architecture et conception](docs/fr/architecture.md) — déploiement, cycle d’une requête, décisions
- [Contrat JSON](docs/fr/contract.md) — enveloppe, schéma des fonctions, coordonnées, unités
- [Configuration](docs/fr/configuration.md) et [référence API](docs/fr/api.md)
- [Développement et tests](docs/fr/development.md), [dépannage](docs/fr/troubleshooting.md) et [limites](docs/fr/limitations.md)
- [Démo et outils média](docs/fr/media.md) et [liste de publication](docs/fr/release.md)

Historique : [docs/fr/changelog.md](docs/fr/changelog.md).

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

La feuille de route est figée depuis l’archivage. Tous les éléments ont été implémentés sauf le dernier — contraintes d’assemblage, plis de bord et constructions soudées — qui ne l’a jamais été et n’est plus prévu.


## Contribuer

Le projet est archivé et n’accepte plus d’issues ni de pull requests. Pour poursuivre le travail, forkez le dépôt selon les termes de la GPLv3. [CONTRIBUTING.md](CONTRIBUTING.md) conserve les conventions de développement, de test, de documentation et de publication comme référence pour les forks.

## Licence

Distribué sous **GNU General Public License v3.0**. Les œuvres dérivées doivent également être open source sous GPLv3. Voir [LICENSE](LICENSE) pour le texte complet.

---

<p align="center">
  <sub>Conçu par <a href="https://github.com/Robusr">Robusr</a> — parce qu’apprendre SolidWorks ne devrait pas exiger un manuel de 200 pages.</sub>
</p>
