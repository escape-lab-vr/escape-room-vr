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

    // Prendre, écrire, déposer, reprendre : comme un vrai feutre.
    XRGrabInteractable prise;
    Rigidbody corps;
    Vector3 positionRangee;
    Quaternion rotationRangee;
    float verifSuivante;

    void Awake()
    {
        corps = GetComponent<Rigidbody>();
        prise = GetComponent<XRGrabInteractable>();
        positionRangee = transform.position;
        rotationRangee = transform.rotation;
        // Collé à la main pendant qu'on le tient (avec le suivi par la physique, un objet aussi léger glissait).
        if (prise != null)
        {
            prise.movementType = XRBaseInteractable.MovementType.Instantaneous;
            prise.throwOnDetach = false;             // on le pose, on ne le lance pas
            prise.selectExited.AddListener(Depose);
        }
        // Ce script gère lui-même la dépose : on retire l'ancien comportement « tombe quand on le lâche ».
        var ancien = GetComponent<SuspenduJusquAPrise>();
        if (ancien != null) Destroy(ancien);
        if (corps != null)
        {
            corps.isKinematic = true;
            corps.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        }
    }

    void OnDestroy()
    {
        if (prise != null) prise.selectExited.RemoveListener(Depose);
    }

    // Quand on le lâche : s'il y a une surface juste en dessous (rebord du tableau, table, sol), il s'y pose
    // à plat et ne bouge plus ; sinon il tombe, puis se pose là où il atterrit.
    void Depose(UnityEngine.XR.Interaction.Toolkit.SelectExitEventArgs args)
    {
        if (!isActiveAndEnabled) return;
        StartCoroutine(Poser());
    }

    System.Collections.IEnumerator Poser()
    {
        yield return null;   // XRI remet l'état d'avant la prise ; on agit juste après
        if (corps == null) yield break;
        if (TrouverSurface(transform.position, 0.25f, out RaycastHit sol))
        {
            Allonger(sol);
            yield break;
        }
        // Lâché en l'air : il tombe vraiment
        corps.isKinematic = false;
        corps.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        float t = 0f;
        while (t < 4f && (prise == null || !prise.isSelected))
        {
            t += Time.deltaTime;
            if (t > 0.2f && corps.linearVelocity.sqrMagnitude < 0.0004f && TrouverSurface(transform.position, 0.06f, out sol))
            {
                Allonger(sol);
                yield break;
            }
            yield return null;
        }
    }

    bool TrouverSurface(Vector3 depuis, float distance, out RaycastHit sol)
    {
        sol = default;
        var hits = Physics.RaycastAll(depuis + Vector3.up * 0.02f, Vector3.down, distance + 0.02f, ~0, QueryTriggerInteraction.Ignore);
        float meilleur = float.MaxValue; bool ok = false;
        foreach (var h in hits)
        {
            if (h.rigidbody == corps) continue;                       // pas lui-même
            if (h.collider is CharacterController) continue;          // pas le corps du joueur
            if (h.distance < meilleur) { meilleur = h.distance; sol = h; ok = true; }
        }
        return ok;
    }

    void Allonger(RaycastHit sol)
    {
        corps.isKinematic = true;
        corps.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        // Couché sur la surface (son axe x = la longueur du feutre), dans la direction où on l'a lâché
        Vector3 axe = Vector3.ProjectOnPlane(transform.right, sol.normal);
        if (axe.sqrMagnitude < 0.001f) axe = Vector3.ProjectOnPlane(transform.forward, sol.normal);
        transform.rotation = Quaternion.LookRotation(Vector3.Cross(axe.normalized, sol.normal), sol.normal);
        var boite = GetComponent<BoxCollider>();
        float demiEpaisseur = boite != null ? boite.size.y * 0.5f * transform.lossyScale.y : 0.015f;
        transform.position = sol.point + sol.normal * (demiEpaisseur + 0.002f);
    }

    void Update()
    {
        if (Time.time >= verifSuivante)
        {
            verifSuivante = Time.time + 0.5f;
            if (transform.position.y < positionRangee.y - 3f && (prise == null || !prise.isSelected))
            {
                if (corps != null) { corps.isKinematic = true; }
                transform.SetPositionAndRotation(positionRangee, rotationRangee);   // retour sur le rebord du tableau
            }
        }
        if (pointe == null || surface == null) return;
        Vector3 n = surface.forward;
        Vector3 avant = surface.position + n * (surface.lossyScale.z * 0.5f);
        Vector3 p = pointe.position;
        float d = Vector3.Dot(p - avant, n);
        Vector3 local = surface.InverseTransformPoint(p);
        bool dedans = Mathf.Abs(local.x) <= 0.5f && Mathf.Abs(local.y) <= 0.5f;
        if (!dedans || d > 0.012f || d < -0.08f) { courant = null; return; }   // tolérant : on peut appuyer fort sans perdre le trait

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
