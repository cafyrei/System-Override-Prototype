using UnityEngine;

public class Highlightable : MonoBehaviour
{
    private Renderer r;
    private Color originalEmission;
    private bool isAbilityHighlighted = false;

    [SerializeField] private Transform player;
    [SerializeField] private float revealDistance = 10f;

    [Header("Prompt")]

    [SerializeField] GameObject promptPrefab;
    GameObject promptInstance;
    bool isPromptActive = false;

    void Awake()
    {
        r = GetComponentInChildren<Renderer>();
        if (r != null)
        {
            originalEmission = r.material.GetColor("_EmissionColor");
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
    }

    void Start()
    {
        if (r == null) return;
        r.material.EnableKeyword("_EMISSION");
    }

    void Update()
    {
        if (r == null || player == null || isAbilityHighlighted) return;

        float dist = Vector3.Distance(player.position, transform.position);
        float intensity = Mathf.Clamp01(1 - (dist / revealDistance));

        r.material.SetColor("_EmissionColor", Color.blue * intensity * 0.3f);
    }

    public void Highlight(Color color)
    {
        if (r == null) return;

        isAbilityHighlighted = true;
        r.material.EnableKeyword("_EMISSION");
        r.material.SetColor("_EmissionColor", Color.red);

        if (!isPromptActive && promptPrefab != null)
        {
            promptInstance = Instantiate(promptPrefab, transform.position, Quaternion.identity);
            isPromptActive = true;
        }
    }

    public void RemoveHighlight()
    {
        if (r == null) return;

        isAbilityHighlighted = false;
        r.material.SetColor("_EmissionColor", originalEmission);
        Destroy(promptInstance);
        isPromptActive = false;
    }
}