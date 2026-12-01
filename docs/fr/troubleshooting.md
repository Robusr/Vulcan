# Dépannage

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/troubleshooting.md">English</a> · <a href="../zh-CN/troubleshooting.md">简体中文</a></p>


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
