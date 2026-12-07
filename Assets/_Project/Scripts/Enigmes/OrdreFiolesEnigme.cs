using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class OrdreFiolesEnigme : MonoBehaviour
{
    [SerializeField] private string[] ordreAttendu = { "Rouge", "Verte", "Bleue", "Orange", "Jaune" };
    [SerializeField] private AudioSource sonErreur;
    [SerializeField] private Renderer[] anneaux;      // les 5 anneaux des socles (clignotement rouge)
    [SerializeField] private UnityEvent onResolu;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");
    private bool resolu;
    private bool clignote;

    public void Configurer(Renderer[] lesAnneaux) { anneaux = lesAnneaux; }

    private void OnEnable()
    {
        foreach (var s in FindObjectsByType<SocleFiole>(FindObjectsSortMode.None))
            s.onChangement.AddListener(Verifier);
    }

    private void OnDisable()
    {
        foreach (var s in FindObjectsByType<SocleFiole>(FindObjectsSortMode.None))
            s.onChangement.RemoveListener(Verifier);
    }

    private void Verifier()
    {
        if (resolu) return;
        string[] ordre = SocleFiole.OrdreActuel();
        if (ordre.Length != ordreAttendu.Length) return;
        foreach (string id in ordre) if (id == "") return;   // pas encore les 5 fioles

        if (SocleFiole.OrdreEst(ordreAttendu))
        {
            resolu = true;
            onResolu.Invoke();
        }
        else if (!clignote)
        {
            StartCoroutine(Erreur());
        }
    }

    private IEnumerator Erreur()
    {
        clignote = true;
        if (sonErreur != null) sonErreur.Play();
        var bloc = new MaterialPropertyBlock();
        for (int i = 0; i < 3; i++)
        {
            Colorer(bloc, Color.red);
            yield return new WaitForSeconds(0.25f);
            Colorer(bloc, new Color(0.2f, 0.9f, 0.5f));   // couleur « occupée » de Brunel
            yield return new WaitForSeconds(0.2f);
        }
        clignote = false;
    }

    private void Colorer(MaterialPropertyBlock bloc, Color c)
    {
        foreach (Renderer r in anneaux)
        {
            if (r == null) continue;
            r.GetPropertyBlock(bloc);
            bloc.SetColor(BaseColorId, c);
            bloc.SetColor(EmissionId, c * 2.2f);
            r.SetPropertyBlock(bloc);
        }
    }
}