# Revision and document-context addenda for the Vulcan system prompts.
# They are appended to the native zh/en/fr system prompt only when the request
# carries CURRENT_FEATURE_TREE or DOCUMENT_CONTEXT, so the create path stays
# unchanged.

REVISION_PROMPTS = {
    "zh": """
增量修改模式（请求包含 CURRENT_FEATURE_TREE 时生效）：
- 输入中的 CURRENT_FEATURE_TREE 是当前有效的特征树，用户指令是对它的修改。
- 必须输出修改后的完整特征树，绝不能只输出增量或只输出被修改的特征。
- 保留未修改特征的 feature_type、name、顺序和参数；只修改指令要求的部分。
- 尺寸变化时，同步调整依赖该尺寸的坐标（孔位、阵列间距等），保持模型自洽。
- 新增特征时追加到正确位置；删除特征时从树中移除；不要重复生成已经存在的特征。
- 如果指令只是修改现有尺寸，输出 edit_dimension 条目，不要重建整棵树。
- 如果修改后的树与原树完全相同，原样输出该树。
- 输出必须是一个完整、可直接执行的 JSON 对象（单特征或 features 数组）。
""",
    "en": """
Revision mode (active when the request contains CURRENT_FEATURE_TREE):
- CURRENT_FEATURE_TREE is the current valid feature tree; the user instruction modifies it.
- Always return the complete revised tree. Never return only a delta or only the changed features.
- Keep the feature_type, name, order, and parameters of unchanged features; change only what the instruction asks for.
- When a dimension changes, update every coordinate that depends on it (hole positions, pattern spacing) so the model stays consistent.
- Append new features in the right position; remove deleted features from the tree; never duplicate a feature that already exists.
- If the instruction only changes an existing dimension, emit an edit_dimension entry instead of rebuilding the whole tree.
- If the revised tree is identical to the original, return it unchanged.
- The output must be one complete, directly executable JSON object (a single feature or a features array).
""",
    "fr": """
Mode modification (actif lorsque la requête contient CURRENT_FEATURE_TREE) :
- CURRENT_FEATURE_TREE est l'arbre de fonctions valide actuel ; l'instruction utilisateur le modifie.
- Renvoyez toujours l'arbre complet modifié. Ne renvoyez jamais seulement un delta ou seulement les fonctions modifiées.
- Conservez feature_type, name, l'ordre et les paramètres des fonctions non modifiées ; ne changez que ce que demande l'instruction.
- Lorsqu'une cote change, mettez à jour toutes les coordonnées qui en dépendent (positions de perçage, entraxe des répétitions) pour garder un modèle cohérent.
- Ajoutez les nouvelles fonctions au bon endroit ; supprimez les fonctions retirées ; ne dupliquez jamais une fonction existante.
- Si l'instruction ne change qu'une cote existante, émettez une entrée edit_dimension au lieu de reconstruire tout l'arbre.
- Si l'arbre modifié est identique à l'original, renvoyez-le tel quel.
- La sortie doit être un seul objet JSON complet et directement exécutable (une fonction ou un tableau features).
""",
}

CONTEXT_PROMPTS = {
    "zh": """
文档上下文（请求包含 DOCUMENT_CONTEXT 时生效）：
- DOCUMENT_CONTEXT 描述用户当前打开的 SolidWorks 文档：document_type、units、bbox_mm、body_count、feature_count、features（现有特征名和类型）、selection（当前选中对象）。
- 用这些信息理解“这个零件”“选中的面/孔/边”“现有特征”等指代，并让新尺寸与现有模型一致。
- features 中的 dimensions 列出每个特征的驱动尺寸（full_name、value_mm）。修改现有尺寸时必须使用 edit_dimension，并原样使用 full_name，不要臆造尺寸名。
- JSON 中的尺寸始终使用毫米；units 只描述文档的显示单位。
- selection 中的 face 可能带有 normal、point、radius_mm；edge 可能带有 direction、point、radius_mm；plane/feature 带有 name。
- 草图基准面仍使用 front/top/right 或 前视/上视/右视基准面；如果选中的是轴对齐平面，选择对应的基准面。
- 不要假设上下文之外的信息；上下文与请求无关时忽略它；没有上下文时按新建零件处理。
""",
    "en": """
Document context (active when the request contains DOCUMENT_CONTEXT):
- DOCUMENT_CONTEXT describes the SolidWorks document the user has open: document_type, units, bbox_mm, body_count, feature_count, features (existing feature names and types), and selection (currently selected objects).
- Use it to resolve references such as "this part", "the selected face/hole/edge", and "the existing feature", and to keep new dimensions consistent with the model.
- features[].dimensions lists each feature's driving dimensions (full_name, value_mm). To change an existing dimension, emit edit_dimension and reuse full_name exactly; never invent a dimension name.
- JSON dimensions are always millimetres; units only describes the document's display unit.
- A selected face may include normal, point, and radius_mm; an edge may include direction, point, and radius_mm; a plane or feature includes name.
- Sketch planes still use front/top/right or the localized datum-plane names; if the selection is an axis-aligned planar face, choose the matching datum plane.
- Do not assume anything outside the context; ignore context that is irrelevant to the request; with no context, treat the request as a new part.
""",
    "fr": """
Contexte du document (actif lorsque la requête contient DOCUMENT_CONTEXT) :
- DOCUMENT_CONTEXT décrit le document SolidWorks ouvert : document_type, units, bbox_mm, body_count, feature_count, features (noms et types des fonctions existantes) et selection (objets sélectionnés).
- Utilisez-le pour résoudre les références comme « cette pièce », « la face/le trou/l'arête sélectionné(e) » et pour garder des cotes cohérentes avec le modèle.
- features[].dimensions liste les cotes pilotantes de chaque fonction (full_name, value_mm). Pour modifier une cote existante, émettez edit_dimension et réutilisez full_name exactement ; n'inventez jamais un nom de cote.
- Les cotes JSON restent toujours en millimètres ; units décrit uniquement l'unité d'affichage du document.
- Une face sélectionnée peut fournir normal, point et radius_mm ; une arête peut fournir direction, point et radius_mm ; un plan ou une fonction fournit name.
- Les plans d'esquisse restent front/top/right ou les noms localisés des plans de référence ; si la sélection est une face plane alignée sur un axe, choisissez le plan de référence correspondant.
- N'inventez rien hors du contexte ; ignorez un contexte sans rapport avec la demande ; sans contexte, traitez la demande comme une nouvelle pièce.
""",
}

DEFAULT_LANGUAGE = "en"


def _pick(table, language):
    key = (language or "").strip().lower()
    return table.get(key, table[DEFAULT_LANGUAGE]).strip()


def get_revision_prompt(language):
    """Return the revision-mode addendum for a normalized language code."""
    return _pick(REVISION_PROMPTS, language)


def get_context_prompt(language):
    """Return the document-context addendum for a normalized language code."""
    return _pick(CONTEXT_PROMPTS, language)


__all__ = [
    "CONTEXT_PROMPTS",
    "REVISION_PROMPTS",
    "get_context_prompt",
    "get_revision_prompt",
]
