// Explosion.cs
// Rôle : environnement et systèmes (Brunel)
// L'expérience tourne mal à l'entrée dans le labo : éclair, explosion, verre brisé, vibration des manettes.
//   - Declencher()     : une seule fois par partie (branché sur SequenceAmbiance.OnConfinement par le builder).
//   - Reinitialiser()  : nouvelle partie.
// Emplacement : Assets/_Project/Scripts/Environnement/Explosion.cs

using System.Collections;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [Header("Éclair")]
    [SerializeField] Light eclair;
    [SerializeField] float intensiteMax = 8f;
    [SerializeField] float dureeEclair = 0.7f;

    [Header("Sons (laisser vide : sons fabriqués par le code)")]
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip sonExplosion;
    [SerializeField] AudioClip sonVerre;

    [Header("Débris (cachés jusqu'à l'explosion)")]
    [SerializeField] GameObject[] debris;

    [Header("Vibration des manettes")]
    [SerializeField, Range(0f, 1f)] float amplitude = 0.9f;
    [SerializeField] float dureeVibration = 0.6f;

    [Tooltip("Petit délai après l'entrée dans le labo, pour que le joueur ait fait un pas dans la salle.")]
    [SerializeField] float delai = 0.5f;

    bool declenchee;

    void Awake()
    {
        if (sonExplosion == null) sonExplosion = SonsSynthetiques.Explosion();
        if (sonVerre == null) sonVerre = SonsSynthetiques.VerreBrise();
        if (eclair != null) eclair.enabled = false;
        AfficherDebris(false);
    }

    [ContextMenu("Déclencher (test)")]
    public void Declencher()
    {
        if (declenchee) return;
        declenchee = true;
        StartCoroutine(Sequence());
    }

    IEnumerator Sequence()
    {
        yield return new WaitForSeconds(delai);
        if (source != null)
        {
            if (sonExplosion != null) source.PlayOneShot(sonExplosion, 1f);
            if (sonVerre != null) source.PlayOneShot(sonVerre, 0.7f);
        }
        HaptiqueManettes.Vibrer(amplitude, dureeVibration);
        AfficherDebris(true);

        if (eclair == null) yield break;
        eclair.enabled = true;
        float t = 0f;
        while (t < dureeEclair)
        {
            t += Time.deltaTime;
            float k = 1f - t / dureeEclair;                       // retombe
            float scintille = 0.75f + 0.25f * Mathf.PerlinNoise(t * 40f, 0f);
            eclair.intensity = intensiteMax * k * k * scintille;
            yield return null;
        }
        eclair.enabled = false;
    }

    [ContextMenu("Réinitialiser (test)")]
    public void Reinitialiser()
    {
        StopAllCoroutines();
        declenchee = false;
        if (eclair != null) eclair.enabled = false;
        AfficherDebris(false);
    }

    void AfficherDebris(bool visible)
    {
        if (debris == null) return;
        foreach (var d in debris) if (d != null) d.SetActive(visible);
    }
}
