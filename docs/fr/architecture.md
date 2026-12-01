# Architecture et conception

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/architecture.md">English</a> · <a href="../zh-CN/architecture.md">简体中文</a></p>

Le README présente les composants déployés ; cette page couvre le cycle d’une requête, les décisions de conception et le prompt.


## Cycle d’une requête

<p align="center">
  <img src="../assets/pipeline.svg" alt="Cycle de requête en sept étapes réparties entre client, serveur et modèle, avec latence et barrière de confirmation" width="100%">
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


## Décisions de conception

<p align="center">
  <img src="../assets/approach.svg" alt="Comparaison de la piste Beta avec génération de code et de la piste Rebuild avec contrat JSON" width="100%">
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

Vulcan fournit ce contexte via [`system_prompt.py`](https://github.com/Robusr/Vulcan/blob/main/server/prompts/system_prompt.py) : correspondances plan-axes, schémas de fonctions, champs propres aux formes, discipline de sortie et règle anti-chevauchement pour les modèles multi-fonctions.

### API d’abord, interface en repli

L’interopérabilité SolidWorks est sensible aux versions. Le modeleur appelle directement les API natives, notamment `FeatureExtrusion3`, `FeatureCut4`, `FeatureRevolve`, `FeatureFillet3` et `InsertFeatureChamfer`. Si un appel d’extrusion ou de coupe traversante échoue, le repli active `RunCommand` et remplit le panneau natif de SolidWorks par des frappes simulées. Les coupes borgnes ne recourent délibérément pas au repli : l’exécution s’arrête avec l’esquisse en place, pour qu’une profondeur simulée ne traverse pas la pièce.

Le repli est pragmatique, pas élégant. Gardez SolidWorks au premier plan pendant la génération, et considérez un repli fréquent comme un signal pour mettre à jour les paramètres d’interopérabilité.


## Ingénierie du prompt

Les prompts se trouvent dans [`server/prompts/`](https://github.com/Robusr/Vulcan/tree/main/server/prompts) et sont versionnés par `PROMPT_VERSION = "3.7.0"`. Les prompts chinois, anglais et français sont natifs, pas traduits à l’exécution ; le serveur choisit selon le champ `language` optionnel (`zh`, `en` ou `fr`) ou détecte la langue du texte. Chaque prompt encode cinq éléments :

1. **Discipline de sortie.** JSON uniquement — pas de Markdown, pas de prose, pas de balises de code.
2. **Règles de coordonnées.** Correspondances axe-plan, avec un exemple travaillé pour une base de 200 × 100 × 20 et quatre trous.
3. **Schéma des fonctions.** Champs requis et optionnels pour tous les types de fonctions pris en charge, plus les paramètres propres aux formes.
4. **Contrainte anti-chevauchement.** Plusieurs fonctions identiques doivent utiliser des coordonnées distinctes ; jamais empilées à l’origine.
5. **Vocabulaire des plans.** Chaque prompt produit les noms que le client résout sur toute interface SolidWorks : chinois `前视基准面` / `上视基准面` / `右视基准面`, anglais `front` / `top` / `right`, français `front` / `dessus` / `droite`.

Le prompt est délibérément séparé de la logique métier pour pouvoir être itéré sans toucher au serveur. L’appel utilise une température basse, car la tâche récompense la cohérence, pas la créativité.
