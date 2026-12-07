// SocleFiole.cs
// Rôle : environnement et systèmes (Brunel) — outil pour l'énigme des fioles du labo 2 (logique : Jolin)
// Un socle numéroté (1 à 5) qui accueille une fiole : la fiole s'y aimante (XRSocketInteractor) et
// l'anneau lumineux du socle s'allume. Le socle dit quelle fiole il porte (FioleId de Jolin).
//
// Pour l'énigme : SocleFiole.OrdreActuel() renvoie les 5 identifiants posés, du socle 1 au socle 5
// (chaîne vide si un socle est libre), et l'événement onChangement prévient à chaque fiole posée ou retirée.
// Emplacement : Assets/_Project/Scripts/Environnement/SocleFiole.cs

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSocketInteractor))]
public class SocleFiole : MonoBehaviour
{
    [Tooltip("Numéro du socle (1 à 5), affiché sur le socle.")]
    [SerializeField] int numero = 1;
    [Tooltip("Anneau qui s'allume quand une fiole est posée (facultatif).")]
    [SerializeField] Renderer anneau;
    [SerializeField] Color couleurLibre = new Color(0.25f, 0.35f, 0.45f);
    [SerializeField] Color couleurOccupee = new Color(0.2f, 0.9f, 0.5f);
    [Tooltip("Appelé à chaque fiole posée ou retirée (sur n'importe quel socle).")]
    public UnityEvent onChangement = new UnityEvent();

    public int Numero => numero;
    /// <summary>Identifiant de la fiole posée (« Rouge », « Verte »…), ou chaîne vide.</summary>
    public string FioleActuelle { get; private set; } = "";

    static readonly List<SocleFiole> tous = new List<SocleFiole>();
    XRSocketInteractor socket;
    MaterialPropertyBlock bloc;
    static readonly int CouleurEmission = Shader.PropertyToID("_EmissionColor");
    static readonly int CouleurBase = Shader.PropertyToID("_BaseColor");

    /// <summary>Les 5 fioles posées, du socle 1 au socle 5 (vide si le socle est libre).</summary>
    public static string[] OrdreActuel()
    {
        int max = 0;
        foreach (var s in tous) max = Mathf.Max(max, s.numero);
        var ordre = new string[max];
        for (int i = 0; i < max; i++) ordre[i] = "";
        foreach (var s in tous) if (s.numero >= 1) ordre[s.numero - 1] = s.FioleActuelle;
        return ordre;
    }

    /// <summary>Vrai si les fioles posées correspondent exactement à la solution donnée (du socle 1 au dernier).</summary>
    public static bool OrdreEst(params string[] solution)
    {
        var ordre = OrdreActuel();
        if (ordre.Length != solution.Length) return false;
        for (int i = 0; i < ordre.Length; i++) if (ordre[i] != solution[i]) return false;
        return true;
    }

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        bloc = new MaterialPropertyBlock();
    }

    void OnEnable()
    {
        if (!tous.Contains(this)) tous.Add(this);
        socket.selectEntered.AddListener(Pose);
        socket.selectExited.AddListener(Retire);
        Allumer(false);
    }

    void OnDisable()
    {
        tous.Remove(this);
        socket.selectEntered.RemoveListener(Pose);
        socket.selectExited.RemoveListener(Retire);
    }

    void Pose(SelectEnterEventArgs args)
    {
        var fiole = args.interactableObject.transform.GetComponentInParent<FioleId>();
        FioleActuelle = fiole != null ? fiole.Id : "?";
        Allumer(true);
        HaptiqueManettes.Vibrer(0.5f, 0.05f);   // petit « clic » : la fiole est bien en place
        PrevenirTous();
    }

    void Retire(SelectExitEventArgs args)
    {
        FioleActuelle = "";
        Allumer(false);
        PrevenirTous();
    }

    static void PrevenirTous()
    {
        foreach (var s in tous) s.onChangement.Invoke();
    }

    void Allumer(bool occupe)
    {
        if (anneau == null) return;
        Color c = occupe ? couleurOccupee : couleurLibre;
        anneau.GetPropertyBlock(bloc);
        bloc.SetColor(CouleurBase, c);
        bloc.SetColor(CouleurEmission, c * (occupe ? 2.2f : 0.6f));
        anneau.SetPropertyBlock(bloc);
    }
}
