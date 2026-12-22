# Liste de publication

Utilisez cette liste pour chaque publication locale ou GitHub.

> **Archivé.** La version 1.4.0 est la version finale et aucune nouvelle version ne sera publiée. Cette liste est conservée comme référence pour les forks.

## 1. Préparer la version

- Incrémentez `AssemblyVersion`/`AssemblyFileVersion` du client.
- Incrémentez `AppVersion`, `OutputBaseFilename` et `VersionInfo*` dans `Vulcan setup.iss`.
- Mettez à jour l’étiquette de version de la fenêtre principale.
- Mettez à jour les noms d’installateur dans les trois README et la version dans `CHANGELOG.md`.
- Confirmez la version des prompts et le nombre de tests client/serveur.

## 2. Vérifier

```bat
msbuild client\Vulcan.SolidWorksClient\Vulcan.SolidWorksClient.sln /p:Configuration=Release /p:Platform=x64
client\tests\Vulcan.Client.Tests\bin\x64\Release\Vulcan.Client.Tests.exe
python -m pytest server\tests -q
tools\SolidWorksVerify\bin\SwVerify.exe
python scripts\check_docs.py
```

## 3. Construire les artefacts

```bat
cd client\Vulcan.SolidWorksClient
powershell -ExecutionPolicy Bypass -File .\build_installer.ps1
```

Créez `Vulcan-<version>-portable.zip` à partir de `client\Vulcan.SolidWorksClient\dist`.

L’installateur doit être reconstruit après toute modification de `packaging\install.bat`. Il écrit le `CodeBase` `InprocServer32` versionné et supprime les sous-clés de version obsolètes ; sans cela, SolidWorks 2025 peut continuer à charger un assembly plus ancien.

## 4. Empreintes et tag

```powershell
Get-FileHash "client\Vulcan.SolidWorksClient\Vulcan Setup\Output\Vulcan-Setup-<version>.exe" -Algorithm SHA256
Get-FileHash "client\Vulcan.SolidWorksClient\Vulcan Setup\Output\Vulcan-<version>-portable.zip" -Algorithm SHA256
git tag -a v<version> -m "Vulcan <version>"
```

## 5. Publication GitHub (facultative)

Créez d’abord la release en **brouillon**, téléversez les deux artefacts, vérifiez les empreintes des fichiers téléchargés, puis publiez. Ne supprimez pas une release publiée pour corriger un artefact : sous les règles de publication immuables, supprimer la release peut rendre son tag inutilisable. Pousser le tag de publication déploie aussi la documentation de cette version sur le site ; la version `latest` suit `main`.

## 6. Après la publication

- Vérifiez que les liens des README pointent vers les artefacts publiés.
- Conservez les empreintes de l’installateur et du zip portable dans les notes de version.
- Notez la version des prompts, le modèle par défaut et les limitations connues.
