# Développement et tests

> **Archivé.** Vulcan n’accepte plus de modifications. Cette page est conservée comme référence pour les forks ; les tests, workflows et conventions ci-dessous correspondent à la version finale, 1.4.0.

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
│   ├── en/ zh/ fr/               #   Guides par langue (site MkDocs Material)
│   └── assets/                   #   Figures, captures et GIF communs aux trois README
├── overrides/                    # Surcharges du thème pour les métadonnées de partage
├── mkdocs.yml                    # Site de documentation : langues, navigation, versions mike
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
