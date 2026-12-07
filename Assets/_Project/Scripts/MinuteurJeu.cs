using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

public class MinuteurJeu : MonoBehaviour
{
    [SerializeField] private TMP_Text texteMinuteur;
    [SerializeField] private float dureeEnSecondes = 600f;
    [SerializeField] private float delaiAvantDepart;
    [SerializeField] private bool demarrerAuLancement = true;
    [SerializeField] private GameObject panneauFin;
    [SerializeField] private TMP_Text texteResultat;

    [SerializeField]
    private GameObject[] commandesDeplacement =
        System.Array.Empty<GameObject>();

    [SerializeField] private TMP_Text texteAnnonceChrono;
    [SerializeField] private GameObject fondAnnonceChrono;
    [SerializeField] private GameObject fondMinuteur;

    private const float DureeAnnonce = 6f;

    public UnityEvent OnTempsEcoule = new UnityEvent();

    public bool EstEnCours { get; private set; }
    public float TempsRestant => tempsRestant;
    public float DureeEnSecondes => dureeEnSecondes;

    private float tempsRestant;
    private float delaiRestant;
    private float dureeAnnonceRestante;
    private bool partieTerminee;
    private bool lectureAvantDemarrageAuto;

    private void Awake()
    {
        tempsRestant = Mathf.Max(0f, dureeEnSecondes);
        PreparerTexte(texteMinuteur);
        PreparerTexte(texteAnnonceChrono);
    }

    private void Start()
    {
        // Le GameManager peut appeler Demarrer avant ce Start.
        if (EstEnCours || partieTerminee)
            return;

        AfficherTemps();
        AfficherChrono(false);
        MasquerAnnonce();

        delaiRestant = Mathf.Max(0f, delaiAvantDepart);
        lectureAvantDemarrageAuto = demarrerAuLancement && delaiRestant > 0f;

        if (delaiRestant > 0f)
        {
            int secondesLecture = Mathf.CeilToInt(delaiRestant);
            AfficherAnnonce(
                $"Lis le panneau à ta droite.\n" +
                $"Départ du chrono dans {secondesLecture} s.");
        }
        else if (demarrerAuLancement)
        {
            Demarrer();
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

        if (lectureAvantDemarrageAuto)
        {
            float tempsUtilise = Mathf.Min(delaiRestant, tempsEcoule);
            delaiRestant -= tempsUtilise;
            tempsEcoule -= tempsUtilise;

            if (delaiRestant > 0f)
                return;

            Demarrer();
        }

        if (!EstEnCours)
            return;

        tempsRestant = Mathf.Max(0f, tempsRestant - tempsEcoule);
        AfficherTemps();

        if (tempsRestant <= 0f)
        {
            Arreter();
            OnTempsEcoule?.Invoke();
            if (!DefaiteGereeParGameManager)
                AfficherDefaite();
        }
    }

    public void Demarrer()
    {
        if (partieTerminee)
            return;

        lectureAvantDemarrageAuto = false;
        tempsRestant = Mathf.Max(0f, dureeEnSecondes);
        EstEnCours = true;
        AfficherTemps();
        AfficherChrono(true);
        AnnoncerDepartChrono();
    }

    // Démarre le chrono d'une salle avec son propre temps (appelé par le GameManager d'Allan).
    public void DemarrerSalle(float duree, string nomSalle)
    {
        if (partieTerminee)
            return;

        lectureAvantDemarrageAuto = false;
        tempsRestant = Mathf.Max(0f, duree);
        EstEnCours = true;
        AfficherTemps();
        AfficherChrono(true);
        AfficherAnnonce($"{nomSalle}\nIl te reste {FormaterDuree(tempsRestant)}.");
    }

    public void Arreter()
    {
        EstEnCours = false;
        lectureAvantDemarrageAuto = false;
    }

    public bool DefaiteGereeParGameManager { get; set; }

    public void DesactiverDemarrageAuto()
    {
        demarrerAuLancement = false;
        lectureAvantDemarrageAuto = false;
    }

    public void AfficherVictoire()
    {
        AfficherFin("Victoire — Évacuation réussie !");
    }

    public void AfficherDefaite()
    {
        AfficherFin("Défaite — Temps écoulé !");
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
        Arreter();
        MasquerAnnonce();
        AfficherChrono(false);

        foreach (GameObject commande in commandesDeplacement)
        {
            if (commande != null)
                commande.SetActive(false);
        }

        if (panneauFin != null && commandesDeplacement.Length == 0)
        {
            XROrigin joueur = GetComponentInParent<XROrigin>();
            if (joueur != null)
            {
                foreach (LocomotionProvider commande in joueur.GetComponentsInChildren<LocomotionProvider>(true))
                    commande.enabled = false;
            }
        }

        if (texteResultat != null)
            texteResultat.text = resultat;

        if (panneauFin != null)
            panneauFin.SetActive(true);
    }

    private void AnnoncerDepartChrono()
    {
        string duree = FormaterDuree(tempsRestant);

        AfficherAnnonce($"Compte à rebours lancé !\nIl te reste {duree} pour évacuer.");
    }

    private static string FormaterDuree(float dureeEnSecondes)
    {
        int secondes = Mathf.CeilToInt(dureeEnSecondes);

        if (secondes >= 60 && secondes % 60 == 0)
        {
            int minutes = secondes / 60;
            return minutes == 1 ? "1 minute" : $"{minutes} minutes";
        }

        if (secondes < 60)
            return secondes == 1 ? "1 seconde" : $"{secondes} secondes";

        return $"{secondes / 60} min {secondes % 60} s";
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