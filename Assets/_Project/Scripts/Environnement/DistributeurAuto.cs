// DistributeurAuto.cs
// Rôle : environnement et systèmes (Brunel)
// Distributeurs automatiques, comme dans un vrai labo : on approche la main et
//   - Papier : une feuille d'essuie-mains sort (on peut l'attraper et la jeter à la poubelle) ;
//   - Savon  : une dose de savon tombe, avec le « pschit ».
// Emplacement : Assets/_Project/Scripts/Environnement/DistributeurAuto.cs

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DistributeurAuto : MonoBehaviour
{
    public enum TypeDistributeur { Papier, Savon }

    [SerializeField] TypeDistributeur type = TypeDistributeur.Papier;
    [Tooltip("Point où la main doit s'approcher (sous le distributeur).")]
    [SerializeField] Transform zone;
    [SerializeField] float distance = 0.15f;
    [Tooltip("Secondes entre deux distributions.")]
    [SerializeField] float attente = 1.5f;
    [SerializeField] AudioSource source;

    [Header("Papier")]
    [SerializeField] GameObject modeleFeuille;   // feuille attrapable, cachée ; copiée à chaque distribution
    [SerializeField] Transform sortie;
    [SerializeField] int maxFeuilles = 6;

    [Header("Savon")]
    [SerializeField] GameObject goutte;

    float prochain;
    AudioClip son;
    readonly Queue<GameObject> feuilles = new Queue<GameObject>();

    void Awake()
    {
        son = type == TypeDistributeur.Papier ? SonsSynthetiques.Papier() : SonsSynthetiques.Pschit();
        if (zone == null) zone = transform;
        if (modeleFeuille != null) modeleFeuille.SetActive(false);
        if (goutte != null) goutte.SetActive(false);
    }

    void Update()
    {
        if (Time.time < prochain) return;
        if (!MainsJoueur.UneMainPres(zone.position, distance)) return;
        prochain = Time.time + attente;
        Distribuer();
    }

    [ContextMenu("Distribuer (test)")]
    public void Distribuer()
    {
        if (source != null && son != null) source.PlayOneShot(son);
        HaptiqueManettes.Vibrer(0.15f, 0.08f);
        if (type == TypeDistributeur.Papier && modeleFeuille != null)
        {
            var depart = sortie != null ? sortie : zone;
            var f = Instantiate(modeleFeuille, depart.position, depart.rotation);
            f.name = "Feuille_Papier";
            f.SetActive(true);
            feuilles.Enqueue(f);
            while (feuilles.Count > maxFeuilles)
            {
                var vieille = feuilles.Dequeue();
                if (vieille != null) Destroy(vieille);
            }
        }
        if (type == TypeDistributeur.Savon && goutte != null) StartCoroutine(Goutte());
    }

    IEnumerator Goutte()
    {
        goutte.SetActive(true);
        yield return new WaitForSeconds(0.8f);
        goutte.SetActive(false);
    }
}
