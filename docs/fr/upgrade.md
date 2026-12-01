# Guide de mise à niveau

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/upgrade.md">English</a> · <a href="../zh-CN/upgrade.md">简体中文</a></p>


## 1.3 vers 1.4

Vulcan 1.4 conserve la même enveloppe JSON racine : un objet fonction unique ou un tableau `features`. Les nouveaux champs sont facultatifs ; les prompts et arbres enregistrés restent valides.

- **Correction d’enregistrement.** L’installateur 1.4 écrit le `CodeBase` de la sous-clé versionnée `InprocServer32` et supprime les anciennes sous-clés. Sans cela, SolidWorks 2025 peut continuer à charger un ancien assembly même après l’enregistrement de 1.4.0 par RegAsm.
- **Nouveaux types.** Esquisse libre `sketch`, trous standard `thread`/`hole_style`/`fit`, `configurations`, `drawing_view` et `base_flange`.
- **Contrat de prompt 3.7.0.** Les prompts zh/en/fr documentent les nouveaux types, `seed` et la syntaxe des configurations.
- **Interface.** Nouveaux exemples dans le volet, statut coloré, progression occupée et fenêtres aperçu/résultat rafraîchies.

## Étapes

1. Fermez SolidWorks.
2. Lancez `Vulcan-Setup-1.4.0.exe` et acceptez l’élévation. L’installateur réenregistre l’add-in et nettoie les anciennes sous-clés.
3. Démarrez SolidWorks et ouvrez une pièce. Vérifiez l’onglet **Vulcan AI** ; le volet s’ouvre via **面板**.
4. Vérifiez les réglages si l’URL, le jeton ou le fournisseur ont changé. Les réglages restent dans `%APPDATA%\Vulcan\settings.json`.
5. Lisez les limites connues avant d’utiliser les configurations ou les vues en production.

Si l’onglet manque encore, vérifiez que l’entrée `AddInsStartup` de l’utilisateur est activée, puis relancez l’installateur. Ne modifiez pas manuellement l’ancienne sous-clé `1.3.0.0` ; l’installateur 1.4 la supprime.

## Retour arrière

Lancez le désinstalleur, puis installez l’ancien paquet. Les réglages, l’historique et les instantanés sous `%APPDATA%\Vulcan` ne sont pas supprimés ; sauvegardez-les ou supprimez-les explicitement.
