using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Empêche TOUS les objets qu'on peut attraper (cartes, flacons, extincteur, feutres...) de traverser
// le sol ou les tables, et ramène à sa place d'origine un objet tombé dans le vide malgré tout.
// Les objets d'énigme (fioles, cartes d'accès) ont la détection la plus sûre et reviennent à leur place
// dès qu'ils tombent de plus de 50 cm (à travers un comptoir ou par terre) : on ne peut jamais les perdre.
// À mettre sur le GameManager (ou n'importe quel objet actif de la MainScene) : rien à régler objet par objet.
public class ObjetsSansChute : MonoBehaviour
{
    [Header("Retour d'un objet tombé")]
    [Tooltip("Un objet descendu plus bas que ça sous sa position de départ est considéré comme tombé.")]
    [SerializeField] private float fallDistance = 3f;
    [Tooltip("Pour les objets d'énigme (fioles, cartes) : plus bas que ça sous leur départ, ils reviennent à leur place.")]
    [SerializeField] private float puzzleFallDistance = 0.5f;
    [Tooltip("Secondes entre deux vérifications.")]
    [SerializeField] private float checkInterval = 0.5f;

    private class TrackedObject
    {
        public XRGrabInteractable grab;
        public Rigidbody body;
        public Vector3 startPosition;
        public Quaternion startRotation;
        public float allowedDrop;
    }

    private readonly List<TrackedObject> trackedObjects = new List<TrackedObject>();
    private float nextCheckTime;

    private void Start() // règle tous les objets attrapables de la scène au lancement
    {
        XRGrabInteractable[] grabs = FindObjectsByType<XRGrabInteractable>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (XRGrabInteractable grab in grabs)
        {
            Rigidbody body = grab.GetComponent<Rigidbody>();

            if (body == null)
            {
                continue;
            }

            bool isPuzzleObject = IsPuzzleObject(grab);

            // Collision continue : l'objet ne passe plus à travers le sol ni les comptoirs, même s'il tombe vite
            if (isPuzzleObject || body.collisionDetectionMode == CollisionDetectionMode.ContinuousDynamic)
            {
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            }
            else
            {
                body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            }

            body.interpolation = RigidbodyInterpolation.Interpolate;

            TrackedObject tracked = new TrackedObject();
            tracked.grab = grab;
            tracked.body = body;
            tracked.startPosition = grab.transform.position;
            tracked.startRotation = grab.transform.rotation;
            tracked.allowedDrop = isPuzzleObject ? puzzleFallDistance : fallDistance;

            trackedObjects.Add(tracked);
        }

        Debug.Log($"ObjetsSansChute : {trackedObjects.Count} objets attrapables protégés contre les chutes.");
    }

    private void Update() // vérifie régulièrement qu'aucun objet n'est tombé dans le vide
    {
        if (Time.time < nextCheckTime)
        {
            return;
        }

        nextCheckTime = Time.time + checkInterval;

        foreach (TrackedObject tracked in trackedObjects)
        {
            if (tracked.grab == null || tracked.grab.isSelected)
            {
                continue;
            }

            float lowestAllowed = tracked.startPosition.y - tracked.allowedDrop;

            if (tracked.grab.transform.position.y < lowestAllowed)
            {
                PutBack(tracked);
            }
        }
    }

    private bool IsPuzzleObject(XRGrabInteractable grab) // fiole ou carte d'accès : un objet qu'on ne doit jamais perdre
    {
        if (grab.GetComponentInParent<FioleId>() != null)
        {
            return true;
        }

        if (grab.GetComponentInParent<Keycard>() != null)
        {
            return true;
        }

        return false;
    }

    private void PutBack(TrackedObject tracked) // remet un objet tombé à sa place de départ
    {
        if (!tracked.body.isKinematic)
        {
            tracked.body.linearVelocity = Vector3.zero;
            tracked.body.angularVelocity = Vector3.zero;
        }

        tracked.grab.transform.SetPositionAndRotation(tracked.startPosition, tracked.startRotation);
        Debug.Log($"ObjetsSansChute : {tracked.grab.name} était tombé, remis à sa place.");
    }
}
