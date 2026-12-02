// MainsJoueur.cs
// Rôle : environnement et systèmes (Brunel)
// Trouve les mains du joueur (interacteurs XR des manettes ou des mains) pour les objets qui réagissent
// quand on approche la main, comme dans la vraie vie (distributeur de papier, distributeur de savon…).
// Emplacement : Assets/_Project/Scripts/Environnement/MainsJoueur.cs

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public static class MainsJoueur
{
    static readonly List<Transform> mains = new List<Transform>();
    static float prochaineRecherche;

    public static List<Transform> Positions()
    {
        mains.RemoveAll(t => t == null);
        if (mains.Count == 0 && Time.unscaledTime >= prochaineRecherche)
        {
            prochaineRecherche = Time.unscaledTime + 2f;
            foreach (var i in Object.FindObjectsByType<XRBaseInteractor>(FindObjectsSortMode.None))
                if (i is XRDirectInteractor || i is NearFarInteractor || i is XRPokeInteractor) mains.Add(i.transform);
        }
        return mains;
    }

    /// <summary>Vrai si une main du joueur est à moins de « distance » mètres du point.</summary>
    public static bool UneMainPres(Vector3 point, float distance)
    {
        foreach (var m in Positions())
            if (m != null && Vector3.Distance(m.position, point) <= distance) return true;
        return false;
    }
}
