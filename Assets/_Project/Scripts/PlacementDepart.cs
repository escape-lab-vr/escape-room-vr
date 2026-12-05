using System.Collections;
using Unity.XR.CoreUtils;
using UnityEngine;

// Place la TÊTE du joueur au point de départ, face au panneau des règles,
// peu importe où la personne se tient dans sa zone de jeu (Guardian).
// À mettre sur le GameManager (ou n'importe quel objet actif de la MainScene).
public class PlacementDepart : MonoBehaviour
{
    [Header("Joueur (trouvé tout seul si vide)")]
    [SerializeField] private XROrigin player;

    [Header("Point de départ (valeurs du builder de Brunel)")]
    [SerializeField] private Vector3 spawnPosition = new Vector3(0f, -0.6f, 11.5f);
    [SerializeField] private float spawnYaw = 180f;

    [Header("Attente du suivi du casque")]
    [SerializeField] private float maxWaitSeconds = 1f;

    private void Start() // lance le placement dès que le casque est suivi
    {
        if (player == null)
        {
            player = FindFirstObjectByType<XROrigin>();
        }

        if (player == null)
        {
            Debug.LogWarning("PlacementDepart : aucun XR Origin actif trouvé.");
            return;
        }

        StartCoroutine(WaitThenAlign());
    }

    private IEnumerator WaitThenAlign() // attend que la caméra ait une vraie position, puis aligne
    {
        float waited = 0f;

        while (waited < maxWaitSeconds && !CameraIsTracked())
        {
            waited += Time.unscaledDeltaTime;
            yield return null;
        }

        yield return null;
        AlignNow();
    }

    private bool CameraIsTracked() // vrai quand le casque a envoyé une position de tête
    {
        if (player.Camera == null)
        {
            return false;
        }

        Vector3 headLocal = player.Camera.transform.localPosition;

        return headLocal.sqrMagnitude > 0.0001f;
    }

    [ContextMenu("Test : replacer le joueur au départ")]
    public void AlignNow() // tourne puis déplace le joueur pour que sa tête arrive au départ
    {
        if (player == null || player.Camera == null)
        {
            return;
        }

        Transform head = player.Camera.transform;
        Vector3 headForward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
        Vector3 targetForward = Quaternion.Euler(0f, spawnYaw, 0f) * Vector3.forward;

        if (headForward.sqrMagnitude > 0.0001f)
        {
            float angle = Vector3.SignedAngle(headForward.normalized, targetForward, Vector3.up);
            player.RotateAroundCameraUsingOriginUp(angle);
        }

        Vector3 offset = spawnPosition - head.position;
        offset.y = 0f;

        CharacterController body = player.GetComponent<CharacterController>();

        if (body != null)
        {
            body.enabled = false;
        }

        Vector3 originPosition = player.transform.position + offset;
        originPosition.y = spawnPosition.y;
        player.transform.position = originPosition;

        if (body != null)
        {
            body.enabled = true;
        }

        Debug.Log("PlacementDepart : joueur replacé au départ, face au panneau des règles.");
    }
}
