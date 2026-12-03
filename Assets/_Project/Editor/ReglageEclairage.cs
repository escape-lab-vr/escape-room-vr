// ReglageEclairage.cs
// Rôle : environnement et systèmes (Brunel)
// Régler la lumière intérieure sans toucher au code : menus « Escape Lab > Éclairage intérieur ».
//   - Plus lumineux (+20 %) / Moins lumineux (-20 %) : change toutes les lampes du pavillon, puis relance le calcul de la lumière.
// Attention : « Construire la greybox du pavillon » remet les valeurs du builder (ForceLumieres dans GreyboxPavillonBuilder.cs).
// Quand une valeur te plaît, note le total affiché dans la Console et demande qu'on le reporte dans ForceLumieres.
// Emplacement : Assets/_Project/Editor/ReglageEclairage.cs

using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ReglageEclairage
{
    static float facteurTotal = 1f;

    [MenuItem("Escape Lab/Éclairage intérieur/Plus lumineux (+20 %)")]
    static void Plus() => Ajuster(1.2f);

    [MenuItem("Escape Lab/Éclairage intérieur/Moins lumineux (-20 %)")]
    static void Moins() => Ajuster(1f / 1.2f);

    static void Ajuster(float facteur)
    {
        var lampes = GameObject.Find("Greybox_Pavillon/Systemes/Lampes");
        if (lampes == null)
        {
            EditorUtility.DisplayDialog("Éclairage intérieur", "Lance d'abord « Escape Lab > Construire la greybox du pavillon ».", "OK");
            return;
        }
        int n = 0;
        foreach (var l in lampes.GetComponentsInChildren<Light>(true))
        {
            Undo.RecordObject(l, "Régler l'éclairage intérieur");
            l.intensity *= facteur;
            n++;
        }
        facteurTotal *= facteur;
        EditorSceneManager.MarkSceneDirty(lampes.scene);
        Lightmapping.BakeAsync();
        Debug.Log($"Éclairage intérieur : {n} lampes réglées (x{facteur:0.00}, total depuis l'ouverture de Unity : x{facteurTotal:0.00}). " +
                  "Calcul de la lumière relancé (barre en bas à droite). Pense à Ctrl+S à la fin.");
    }
}
