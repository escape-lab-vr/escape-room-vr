using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BecherEnigme : MonoBehaviour
{
    [SerializeField] private string[] idsRequis = { "Bleue", "Jaune", "Rouge" };
    [SerializeField] private float seuilVerse = 0.3f;      // niveau sous lequel la fiole compte comme versée
    [SerializeField] private float rayonDetection = 0.35f; // la fiole doit être près du bécher
    [SerializeField] private UnityEvent onResolu;
    [SerializeField] private UnityEvent onMauvaiseFiole;

    private LiquideVersable becher;
    private readonly HashSet<string> verses = new HashSet<string>();
    private readonly HashSet<FioleId> dejaComptees = new HashSet<FioleId>();
    private readonly HashSet<FioleId> vuesPleines = new HashSet<FioleId>();
    private bool resolu;

    private void Awake()
    {
        becher = GetComponentInChildren<LiquideVersable>();
    }

    private void Update()
    {
        if (resolu) return;

        foreach (FioleId f in FindObjectsByType<FioleId>(FindObjectsSortMode.None))
        {
            if (f.Liquide == null || f.Liquide == becher) continue;
            if (dejaComptees.Contains(f)) continue;

            // Une fiole ne compte que si on l'a vue pleine avant qu'elle ne se vide
            if (f.Liquide.Quantite > seuilVerse)
            {
                vuesPleines.Add(f);
                continue;
            }
            if (!vuesPleines.Contains(f)) continue;

            if (Vector3.Distance(f.transform.position, transform.position) > rayonDetection) continue;

            dejaComptees.Add(f);

            if (System.Array.IndexOf(idsRequis, f.Id) < 0)
            {
                onMauvaiseFiole.Invoke();
                Reinitialiser();
                return;
            }

            verses.Add(f.Id);
            if (verses.Count == idsRequis.Length) Resoudre();
        }
    }

    private void Resoudre()
    {
        resolu = true;
        onResolu.Invoke();
    }

    private void Reinitialiser()
    {
        // Remplit seulement les fioles déjà versées, puis le bécher
        foreach (FioleId f in dejaComptees)
            if (f != null && f.Liquide != null) f.Liquide.Remplir();

        if (becher != null) becher.Remplir();

        verses.Clear();
        dejaComptees.Clear();
        vuesPleines.Clear();
    }
}