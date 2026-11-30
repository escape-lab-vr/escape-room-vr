// SuspenduJusquAPrise.cs
// Rôle : environnement et systèmes (Brunel)
// Objet accroché ou posé sur un rebord (blouse au porte-manteau, feutre sur le rebord du tableau…) :
// il reste immobile tant qu'on ne l'a pas pris, puis il obéit à la gravité quand on le lâche.
// Emplacement : Assets/_Project/Scripts/Environnement/SuspenduJusquAPrise.cs

using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Rigidbody))]
public class SuspenduJusquAPrise : MonoBehaviour
{
    Rigidbody corps;
    XRBaseInteractable interactable;

    void Awake()
    {
        corps = GetComponent<Rigidbody>();
        corps.isKinematic = true;
        interactable = GetComponent<XRBaseInteractable>();
        if (interactable != null) interactable.selectExited.AddListener(Lache);
    }

    void OnDestroy()
    {
        if (interactable != null) interactable.selectExited.RemoveListener(Lache);
    }

    void Lache(SelectExitEventArgs args)
    {
        if (isActiveAndEnabled) StartCoroutine(Liberer());
    }

    IEnumerator Liberer()
    {
        // XRI remet l'état d'avant la prise ; on libère juste après
        yield return null;
        yield return new WaitForFixedUpdate();
        if (corps != null) corps.isKinematic = false;
    }
}
