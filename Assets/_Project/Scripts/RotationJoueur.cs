using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class RotationJoueur : MonoBehaviour
{
    [SerializeField] private float vitesseRotation = 75f;

    private void Start()
    {
        GetComponentInChildren<ContinuousTurnProvider>(true).turnSpeed = vitesseRotation;

        foreach (ControllerInputActionManager manette in GetComponentsInChildren<ControllerInputActionManager>(true))
        {
            // Le joystick affecté à la marche conserve ses actions de déplacement.
            if (!manette.smoothMotionEnabled)
                manette.smoothTurnEnabled = true;
        }
    }
}
