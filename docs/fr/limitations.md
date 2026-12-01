# Limites et périmètre actuel

<p align="center"><a href="index.md">Docs</a> · <a href="../index.md">Accueil</a> · <a href="../en/limitations.md">English</a> · <a href="../zh-CN/limitations.md">简体中文</a></p>


Vulcan n’exécute que les fonctions couvertes par le contrat typé. Les limites suivantes sont assumées pour 1.4.0 :

- **Les trous standard sont une géométrie, pas un filet cosmétique.** Les trous de passage suivent ISO 273 ; les trous taraudés utilisent le foret de taraudage courant. Les filets cosmétiques ne sont pas créés.
- **Les vues de mise en plan sont des vues standard uniquement.** Face/arrière/gauche/droite/dessus/dessous/isométrique/trimétrique/dimétrique/actuelle. Les vues projetées, coupes, détails, BOM et annotations de cotes ne sont pas pris en charge. Les vues ne participent pas au retour arrière des fonctions.
- **Les configurations ne remplacent que des cotes de profil.** Rôles pris en charge : `length`/`width` d’un rectangle `extrude`, `diameter` d’un cercle `extrude`, `diameter` d’une coupe/trou circulaire. Profondeur, position des trous, motifs, suppression de fonctions et tables de conception ne sont pas configurables.
- **La tôlerie se limite au fond de tôle.** Plis de bord, pliages, ourlets et constructions soudées ne sont pas implémentés. SolidWorks génère la tôlerie et le développé depuis le fond de tôle.
- **L’insertion d’assemblage est prise en charge ; les contraintes non.** `insert_component` place une pièce ou un sous-assemblage ; les contraintes coïncidentes/concentriques/distance et les motifs de composants ne sont pas exposés.
- **Les esquisses libres sont purement géométriques.** Lignes, arcs, cercles et polylignes peuvent être extrudés ou coupés via `seed` ; elles ne reçoivent ni cotes ni contraintes automatiques et ne pilotent pas les configurations.
- **Le client exige Windows x64, .NET Framework 4.8 et SolidWorks 2025.** Le serveur est portable ; l’add-in et l’exécution COM ne le sont pas.
- **Le modèle est probabiliste.** Vérifiez l’aperçu avant exécution. Le client valide l’enveloppe et les paramètres, mais ne peut pas prouver l’intention d’ingénierie.
