using UnityEngine;

public class FioleId : MonoBehaviour
{
    [SerializeField] private string id = "Bleue";
    public string Id => id;
    public LiquideVersable Liquide { get; private set; }

    public void SetId(string nouvelId) { id = nouvelId; }

    private void Awake()
    {
        Liquide = GetComponentInChildren<LiquideVersable>();
    }
}