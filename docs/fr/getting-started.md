# Prise en main

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/getting-started.md">English</a> · <a href="../zh-CN/getting-started.md">简体中文</a></p>

Le démarrage rapide de cinq minutes est dans le README ; cette page couvre le parcours complet et l’installation/mise à niveau.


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
  <img src="../assets/vulcan-install.gif" alt="Assistant d’installation Vulcan : accueil, licence GPLv3, dossier cible et fin" width="100%">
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
  <img src="../assets/vulcan-uninstall.gif" alt="Boîte de confirmation du désinstalleur Vulcan" width="72%">
</p>

1. Ouvrez **Paramètres → Applications → Applications installées**, trouvez **Vulcan AI For SolidWorks** et choisissez **Désinstaller**. Vous pouvez aussi lancer `C:\Program Files\Vulcan\unins000.exe`.
2. Confirmez. Le désinstalleur exécute `uninstall.bat /quiet`, désenregistre l’add-in, supprime le dossier et les clés d’add-in SolidWorks.
3. Redémarrez SolidWorks. Les réglages de `%APPDATA%\Vulcan` et les journaux de `Desktop\Vulcan_Logs` sont conservés ; supprimez-les manuellement pour un effacement complet.

Désinstallation silencieuse :

```bat
"C:\Program Files\Vulcan\unins000.exe" /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```
