# Démo et outils média

Les médias du README sont reproductibles sans clé de fournisseur.

## LLM de démonstration déterministe

`tools/demo_llm.py` est un serveur simulé compatible OpenAI qui renvoie un arbre de fonctions fixe, choisi selon les mots-clés du prompt. Il prend en charge les réponses normales et le flux SSE.

```bat
python tools\demo_llm.py --port 5055
set QINIU_API_KEY=demo
set QINIU_BASE_URL=http://127.0.0.1:5055/v1
set QINIU_MODEL=vulcan-demo
python server\app.py
```

## Captures SolidWorks réelles

`SwVerify --capture <dir>` enregistre une capture par scénario. La suite couvre 33 scénarios.

```bat
msbuild tools\SolidWorksVerify\SwVerify.csproj /p:Configuration=Release /p:Platform=x64
tools\SolidWorksVerify\bin\SwVerify.exe --capture build\captures
python tools\build_feature_gifs.py --captures build\captures --out docs\assets
```

## Captures d’interface et GIF

`tools/UiShot` rend les contrôles WPF de production en images PNG. Les images d’interface et le GIF de flux du README actuel proviennent de l’add-in installé ; UiShot reste utile pour des captures de régression d’interface déterministes.

```bat
dotnet build tools\UiShot\UiShot.csproj
tools\UiShot\bin\Debug\net48\UiShot.exe build\ui-frames docs\assets
```

## Ajouter une démo de fonction

1. Ajoutez un arbre de fonctions déterministe à `tools/demo_llm.py`.
2. Ajoutez un exemple dans le volet des tâches et, si le type de document diffère, sa règle de disponibilité.
3. Ajoutez un scénario `SwVerify` et un nom de capture.
4. Régénérez le GIF de la capacité concernée avec `build_feature_gifs.py`.
5. Mettez à jour la galerie de fonctions et les légendes des trois README.
