using TMPro;
using UnityEngine;

public class MinuteurJeu : MonoBehaviour
{
    [SerializeField] private TMP_Text texteMinuteur;
    [SerializeField] private float dureeEnSecondes = 600f;
    [SerializeField] private float delaiAvantDepart = 30f;
    [SerializeField] private GameObject panneauFin;
    [SerializeField] private TMP_Text texteResultat;
    [SerializeField]
    private GameObject[] commandesDeplacement =
        System.Array.Empty<GameObject>();
    [SerializeField] private TMP_Text texteAnnonceChrono;
    [SerializeField] private GameObject fondAnnonceChrono;
    [SerializeField] private GameObject fondMinuteur;

    private const float DureeAnnonce = 6f;

    private float tempsRestant;
    private float delaiRestant;
    private float dureeAnnonceRestante;
    private bool partieTerminee;

    private void Start()
    {
        tempsRestant = Mathf.Max(0f, dureeEnSecondes);
        delaiRestant = Mathf.Max(0f, delaiAvantDepart);

        PreparerTexte(texteMinuteur);
        PreparerTexte(texteAnnonceChrono);
        AfficherTemps();
        AfficherChrono(delaiRestant <= 0f);

        if (delaiRestant > 0f)
        {
            int secondesLecture = Mathf.CeilToInt(delaiRestant);
            AfficherAnnonce(
                $"Lis le panneau à ta droite.\n" +
                $"Départ du chrono dans {secondesLecture} s.");
        }
        else
        {
            AnnoncerDepartChrono();
        }
    }

    private void Update()
    {
        if (partieTerminee)
            return;

        float tempsEcoule = Time.deltaTime;

        if (dureeAnnonceRestante > 0f)
        {
            dureeAnnonceRestante -= tempsEcoule;

            if (dureeAnnonceRestante <= 0f)
                MasquerAnnonce();
        }

        if (delaiRestant > 0f)
        {
            float tempsUtilise = Mathf.Min(delaiRestant, tempsEcoule);
            delaiRestant -= tempsUtilise;
            tempsEcoule -= tempsUtilise;

            if (delaiRestant > 0f)
                return;

            AfficherChrono(true);
            AnnoncerDepartChrono();
        }

        tempsRestant = Mathf.Max(0f, tempsRestant - tempsEcoule);
        AfficherTemps();

        if (tempsRestant <= 0f)
            AfficherFin("Défaite — Temps écoulé !");
    }

    public void AfficherVictoire()
    {
        AfficherFin("Victoire — Évacuation réussie !");
    }

    public void Quitter()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void AfficherFin(string resultat)
    {
        if (partieTerminee)
            return;

        partieTerminee = true;
        MasquerAnnonce();
        AfficherChrono(false);

        foreach (GameObject commande in commandesDeplacement)
        {
            if (commande != null)
                commande.SetActive(false);
        }

        if (texteResultat != null)
            texteResultat.text = resultat;

        if (panneauFin != null)
            panneauFin.SetActive(true);
    }

    private void AnnoncerDepartChrono()
    {
        int secondes = Mathf.CeilToInt(tempsRestant);
        string duree;

        if (secondes >= 60 && secondes % 60 == 0)
        {
            int minutes = secondes / 60;
            duree = minutes == 1 ? "1 minute" : $"{minutes} minutes";
        }
        else if (secondes < 60)
        {
            duree = secondes == 1 ? "1 seconde" : $"{secondes} secondes";
        }
        else
        {
            duree = $"{secondes / 60} min {secondes % 60} s";
        }

        AfficherAnnonce($"Le chrono démarre !\nTu as {duree} pour évacuer.");
    }

    private void AfficherAnnonce(string message)
    {
        if (texteAnnonceChrono == null)
            return;

        texteAnnonceChrono.text = message;
        texteAnnonceChrono.enabled = true;
        dureeAnnonceRestante = DureeAnnonce;

        if (fondAnnonceChrono != null)
            fondAnnonceChrono.SetActive(true);
    }

    private void MasquerAnnonce()
    {
        if (texteAnnonceChrono != null)
            texteAnnonceChrono.enabled = false;

        if (fondAnnonceChrono != null)
            fondAnnonceChrono.SetActive(false);
    }

    private void AfficherChrono(bool visible)
    {
        if (texteMinuteur != null)
            texteMinuteur.enabled = visible;

        if (fondMinuteur != null)
            fondMinuteur.SetActive(visible);
    }

    private void AfficherTemps()
    {
        if (texteMinuteur == null)
            return;

        int secondesTotales = Mathf.CeilToInt(tempsRestant);
        int minutes = secondesTotales / 60;
        int secondes = secondesTotales % 60;

        texteMinuteur.text = $"{minutes:00}:{secondes:00}";
    }

    private static void PreparerTexte(TMP_Text texte)
    {
        if (texte == null)
            return;

        texte.color = Color.black;
        texte.fontStyle |= FontStyles.Bold;
        texte.raycastTarget = false;
    }
}