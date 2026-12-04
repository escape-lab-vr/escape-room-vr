// GazAmbiant.cs
// Rôle : environnement et systèmes (Brunel)
// Le gaz envahit le bâtiment petit à petit : un brouillard verdâtre s'épaissit pendant la partie.
// Quand le gaz devient épais, le joueur tousse, puis respire difficilement (sons dans la tête du joueur).
//   - Demarrer()       : début de la fuite (branché sur SequenceAmbiance.OnConfinement).
//   - Dissiper()       : le joueur est dehors, au point de rassemblement (OnEvacuationReussie).
//   - Reinitialiser()  : nouvelle partie.
//   - Niveau           : de 0 (air pur) à 1 (gaz au maximum).
// Le brouillard de la scène doit être activé avec une densité 0 (le builder s'en occupe) :
// sinon Unity retire le brouillard des shaders du build Quest.
// Emplacement : Assets/_Project/Scripts/Environnement/GazAmbiant.cs

using System.Collections;
using UnityEngine;

public class GazAmbiant : MonoBehaviour
{
    [Header("Brouillard")]
    [SerializeField] Color couleurGaz = new Color(0.42f, 0.50f, 0.34f);
    [Tooltip("Densité tout de suite après l'explosion.")]
    [SerializeField] float densiteDepart = 0.01f;
    [Tooltip("Densité au bout de la montée (0,07 = on voit encore à environ 10 m).")]
    [SerializeField] float densiteMax = 0.07f;
    [Tooltip("Secondes pour passer de la densité de départ à la densité maximale (environ la durée de la partie).")]
    [SerializeField] float dureeMontee = 540f;
    [SerializeField] float dureeDissipation = 5f;

    [Header("Toux et respiration")]
    [Tooltip("À partir de ce niveau de gaz, le joueur tousse de temps en temps.")]
    [SerializeField, Range(0f, 1f)] float seuilToux = 0.2f;
    [SerializeField] Vector2 intervalleToux = new Vector2(10f, 18f);
    [SerializeField, Range(0f, 1f)] float volumeToux = 0.9f;
    [Tooltip("À partir de ce niveau de gaz, on entend la respiration lourde du joueur.")]
    [SerializeField, Range(0f, 1f)] float seuilRespiration = 0.7f;
    [SerializeField, Range(0f, 1f)] float volumeRespiration = 0.35f;

    public float Niveau { get; private set; }

    bool actif;
    float debut, prochaineToux;
    AudioSource voixJoueur, souffle;
    AudioClip[] toux;
    Coroutine dissipation;

    void Awake()
    {
        toux = new[] { SonsSynthetiques.Toux(1), SonsSynthetiques.Toux(2), SonsSynthetiques.Toux(3) };
        AppliquerBrouillard(0f);
    }

    void Start()
    {
        // Sons « dans la tête » : attachés à la caméra du casque, non spatialisés
        var tete = Camera.main != null ? Camera.main.transform : transform;
        voixJoueur = CreerSource("Toux_Joueur", tete, false);
        souffle = CreerSource("Respiration_Joueur", tete, true);
        souffle.clip = SonsSynthetiques.Respiration();
    }

    AudioSource CreerSource(string nom, Transform parent, bool boucle)
    {
        var go = new GameObject(nom);
        go.transform.SetParent(parent, false);
        var a = go.AddComponent<AudioSource>();
        a.playOnAwake = false;
        a.loop = boucle;
        a.spatialBlend = 0f;
        a.volume = 0f;
        return a;
    }

    [ContextMenu("Démarrer (test)")]
    public void Demarrer()
    {
        if (actif) return;
        if (dissipation != null) { StopCoroutine(dissipation); dissipation = null; }
        actif = true;
        debut = Time.time;
        prochaineToux = Time.time + Random.Range(intervalleToux.x, intervalleToux.y);
    }

    [ContextMenu("Dissiper (test)")]
    public void Dissiper()
    {
        if (!actif && Niveau <= 0f) return;
        actif = false;
        if (dissipation != null) StopCoroutine(dissipation);
        dissipation = StartCoroutine(Dissipation());
    }

    IEnumerator Dissipation()
    {
        float depart = Niveau, t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / Mathf.Max(0.1f, dureeDissipation);
            Niveau = Mathf.Lerp(depart, 0f, t);
            AppliquerBrouillard(Niveau);
            yield return null;
        }
        Niveau = 0f;
        AppliquerBrouillard(0f);
        dissipation = null;
    }

    [ContextMenu("Réinitialiser (test)")]
    public void Reinitialiser()
    {
        StopAllCoroutines();
        dissipation = null;
        actif = false;
        Niveau = 0f;
        AppliquerBrouillard(0f);
        if (souffle != null) souffle.Stop();
    }

    void Update()
    {
        if (actif)
        {
            float t = (Time.time - debut) / Mathf.Max(1f, dureeMontee);
            Niveau = Mathf.Clamp01(t);
            AppliquerBrouillard(Niveau);

            if (Niveau >= Mathf.Min(seuilToux, 0.25f) && Time.time >= prochaineToux && voixJoueur != null)
            {
                voixJoueur.volume = Mathf.Max(volumeToux, 0.85f);   // la toux doit couvrir la respiration
                voixJoueur.PlayOneShot(toux[Random.Range(0, toux.Length)]);
                // plus le gaz est épais, plus la toux revient souvent
                float rapide = Mathf.Lerp(1f, 0.5f, Niveau);
                prochaineToux = Time.time + Random.Range(intervalleToux.x, intervalleToux.y) * rapide;
            }
        }

        // Respiration : monte doucement au-dessus du seuil, se tait quand le gaz part
        if (souffle != null)
        {
            float cible = Niveau >= seuilRespiration
                ? volumeRespiration * Mathf.InverseLerp(seuilRespiration, 1f, Niveau) + 0.1f * volumeRespiration
                : 0f;
            souffle.volume = Mathf.MoveTowards(souffle.volume, cible, Time.deltaTime * 0.2f);
            if (souffle.volume > 0.001f && !souffle.isPlaying) souffle.Play();
            if (souffle.volume <= 0.001f && souffle.isPlaying) souffle.Stop();
        }
    }

    void AppliquerBrouillard(float niveau)
    {
        RenderSettings.fog = true; // reste actif (densité 0 = invisible)
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = couleurGaz;
        RenderSettings.fogDensity = niveau <= 0f ? 0f : Mathf.Lerp(densiteDepart, densiteMax, niveau);
    }
}
