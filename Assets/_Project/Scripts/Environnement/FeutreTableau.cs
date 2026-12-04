// FeutreTableau.cs
// Rôle : environnement et systèmes (Brunel)
// Écrire au tableau blanc comme dans la vraie vie : on prend un feutre et on touche le tableau avec la pointe.
// Avec « brosse » coché, l'objet efface les traits qu'il touche.
// Emplacement : Assets/_Project/Scripts/Environnement/FeutreTableau.cs

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class FeutreTableau : MonoBehaviour
{
    [SerializeField] Transform pointe;
    [Tooltip("La surface blanche du tableau (cube aplati ; son axe z sort du tableau).")]
    [SerializeField] Transform surface;
    [SerializeField] Material encre;
    [SerializeField] float largeur = 0.005f;
    [SerializeField] bool brosse = false;
    [SerializeField] float rayonBrosse = 0.07f;

    static readonly List<LineRenderer> traits = new List<LineRenderer>();
    static int pointsTotal;
    const int MaxPoints = 4000;   // limite pour le Quest

    LineRenderer courant;
    Vector3 dernier;

    void Awake()
    {
        // Un feutre (ou la brosse) reste collé à la main : avec le suivi par la physique, un objet
        // aussi léger glissait de la main et tombait. Corrige aussi les scènes déjà construites.
        var prise = GetComponent<XRGrabInteractable>();
        if (prise != null) prise.movementType = XRBaseInteractable.MovementType.Instantaneous;
    }

    void Update()
    {
        if (pointe == null || surface == null) return;
        Vector3 n = surface.forward;
        Vector3 avant = surface.position + n * (surface.lossyScale.z * 0.5f);
        Vector3 p = pointe.position;
        float d = Vector3.Dot(p - avant, n);
        Vector3 local = surface.InverseTransformPoint(p);
        bool dedans = Mathf.Abs(local.x) <= 0.5f && Mathf.Abs(local.y) <= 0.5f;
        if (!dedans || d > 0.012f || d < -0.03f) { courant = null; return; }

        Vector3 surPlan = p - n * d + n * 0.0015f;
        if (brosse) { Effacer(surPlan); return; }
        if (courant == null) { courant = NouveauTrait(); Ajouter(surPlan); return; }
        if (Vector3.Distance(surPlan, dernier) > 0.004f) Ajouter(surPlan);
    }

    LineRenderer NouveauTrait()
    {
        var go = new GameObject("Trait_Feutre");
        go.transform.SetParent(surface.parent, true);
        var lr = go.AddComponent<LineRenderer>();
        lr.useWorldSpace = true;
        lr.positionCount = 0;
        lr.startWidth = largeur;
        lr.endWidth = largeur;
        lr.numCapVertices = 2;
        lr.sharedMaterial = encre;
        lr.shadowCastingMode = ShadowCastingMode.Off;
        lr.receiveShadows = false;
        traits.Add(lr);
        return lr;
    }

    void Ajouter(Vector3 p)
    {
        if (pointsTotal >= MaxPoints) return;
        courant.positionCount++;
        courant.SetPosition(courant.positionCount - 1, p);
        dernier = p;
        pointsTotal++;
    }

    void Effacer(Vector3 p)
    {
        for (int i = traits.Count - 1; i >= 0; i--)
        {
            var lr = traits[i];
            if (lr == null) { traits.RemoveAt(i); continue; }
            for (int k = 0; k < lr.positionCount; k++)
            {
                if (Vector3.Distance(lr.GetPosition(k), p) > rayonBrosse) continue;
                pointsTotal -= lr.positionCount;
                Destroy(lr.gameObject);
                traits.RemoveAt(i);
                break;
            }
        }
    }
}
