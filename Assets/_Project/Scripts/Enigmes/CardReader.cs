using UnityEngine;
using UnityEngine.Events;

public class CardReader : MonoBehaviour
{
    [SerializeField] private string requiredCardId = "PorteA";
    [SerializeField] private Renderer indicator;      // le voyant (optionnel)
    [SerializeField] private Material acceptedMaterial; // matériau vert (optionnel)
    [SerializeField] private UnityEvent onAccepted;
    [SerializeField] private UnityEvent onRejected;

    private bool done;

    private void OnTriggerEnter(Collider other)
    {
        if (done) return;
        Keycard card = other.GetComponentInParent<Keycard>();
        if (card == null) return;

        if (card.CardId == requiredCardId)
        {
            done = true;
            if (indicator != null && acceptedMaterial != null)
                indicator.sharedMaterial = acceptedMaterial;
            onAccepted.Invoke();
        }
        else
        {
            onRejected.Invoke();
        }
    }
}