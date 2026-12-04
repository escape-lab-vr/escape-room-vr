using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

public class MenuPause : MonoBehaviour
{
    [SerializeField] private GameObject panneauPause;
    [SerializeField] private GameObject panneauFin;

    private readonly List<LocomotionProvider> locomotionSuspendue = new();
    private LocomotionProvider[] locomotion;
    private InputAction commandePause;
    private float vitesseAvantPause;
    private bool enPause;

    private void Awake()
    {
        XROrigin joueur = GetComponentInParent<XROrigin>();
        locomotion = joueur.GetComponentsInChildren<LocomotionProvider>(true);

        commandePause = new InputAction("Pause", InputActionType.Button);
        commandePause.AddBinding("<Keyboard>/escape");
        commandePause.AddBinding("<XRController>{LeftHand}/menuButton");
        commandePause.performed += BasculerPause;
    }

    private void OnEnable()
    {
        commandePause.Enable();
    }

    private void OnDisable()
    {
        commandePause.Disable();
        Reprendre();
    }

    private void OnDestroy()
    {
        commandePause.Dispose();
    }

    private void BasculerPause(InputAction.CallbackContext context)
    {
        if (enPause)
        {
            Reprendre();
            return;
        }

        if (panneauFin.activeInHierarchy)
            return;

        enPause = true;
        vitesseAvantPause = Time.timeScale;
        Time.timeScale = 0f;

        foreach (LocomotionProvider commande in locomotion)
        {
            if (!commande.enabled)
                continue;

            locomotionSuspendue.Add(commande);
            commande.enabled = false;
        }

        panneauPause.SetActive(true);
    }

    public void Reprendre()
    {
        if (!enPause)
            return;

        enPause = false;
        Time.timeScale = vitesseAvantPause;
        panneauPause.SetActive(false);

        foreach (LocomotionProvider commande in locomotionSuspendue)
        {
            if (commande != null && !panneauFin.activeInHierarchy)
                commande.enabled = true;
        }

        locomotionSuspendue.Clear();
    }

    private void LateUpdate()
    {
        if (enPause && panneauFin.activeInHierarchy)
            Reprendre();
    }
}
