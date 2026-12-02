// EquipementPortable.cs
// Rôle : environnement et systèmes (Brunel)
// Blouse et lunettes de sécurité qu'on peut vraiment « mettre » : on les attrape et on les approche de sa tête.
// L'objet disparaît (il est porté), avec un petit son et une vibration.
//   - EquipementPortable.BlousePortee / LunettesPortees : l'équipe peut s'en servir (ex. : bonus de sécurité).
//   - OnPorte : événement appelé quand l'objet est mis.
// Emplacement : Assets/_Project/Scripts/Environnement/EquipementPortable.cs

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class EquipementPortable : MonoBehaviour
{
    public enum TypeEquipement { Blouse, Lunettes }

    [SerializeField] TypeEquipement type = TypeEquipement.Lunettes;
    [Tooltip("Distance entre l'objet tenu et la tête pour le « mettre », en mètres.")]
    [SerializeField] float distanceTete = 0.3f;

    public UnityEvent OnPorte;

    public static bool BlousePortee { get; private set; }
    public static bool LunettesPortees { get; private set; }

    XRGrabInteractable prise;
    AudioClip son;

    void Awake()
    {
        prise = GetComponent<XRGrabInteractable>();
        son = SonsSynthetiques.Frottement();
    }

    void Update()
    {
        if (prise == null || !prise.isSelected || Camera.main == null) return;
        float d = type == TypeEquipement.Blouse ? distanceTete + 0.2f : distanceTete;
        if (Vector3.Distance(transform.position, Camera.main.transform.position) > d) return;
        Porter();
    }

    void Porter()
    {
        if (type == TypeEquipement.Blouse) BlousePortee = true;
        else LunettesPortees = true;
        if (son != null) AudioSource.PlayClipAtPoint(son, Camera.main.transform.position, 0.6f);
        HaptiqueManettes.Vibrer(0.3f, 0.12f);
        OnPorte?.Invoke();
        gameObject.SetActive(false);
    }

    /// <summary>Nouvelle partie : plus rien n'est porté.</summary>
    public static void Reinitialiser()
    {
        BlousePortee = false;
        LunettesPortees = false;
    }
}
