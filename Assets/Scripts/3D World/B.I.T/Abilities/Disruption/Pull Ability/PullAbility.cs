using System.Collections;
using UnityEngine;

public class PullAbility : ActiveAbility
{
    [Header("Pull Settings")]
    public float radius = 25f;
    public float force = 12f;
    public float delay = 0.05f;

    [Header("Incapacitation Settings")]
    public float pullDuration = 0.3f;
    public float stunDuration = 1.5f;

    [Header("Targeting")]
    [SerializeField] private LayerMask pullLayer;
    [SerializeField] private float scanInterval = 0.05f;

    private Transform player;
    private Camera mainCam;

    private Highlightable currentTarget;
    private bool isCasting;
    private float scanTimer;

    protected override void Awake()
    {
        base.Awake();
        cooldown = 12f;
        mainCam = Camera.main;
    }

    public override void TryExecute(PlayerInputHandler input, PlayerMovement movement)
    {
        player = movement.transform;

        if (input.Ability1Tap && CanUse() && !isCasting)
        {
            StartCoroutine(PullRoutine(movement));
            Execute();
        }
    }

    private void Update()
    {
        if (isCasting) return;

        if (mainCam == null) mainCam = Camera.main;
        if (mainCam == null) return;

        scanTimer += Time.deltaTime;
        if (scanTimer >= scanInterval)
        {
            scanTimer = 0f;
            ScanTarget();
        }
    }

    // ---------------- TARGETING ----------------

    private void ScanTarget()
    {
        Ray ray = mainCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        // OPTIMIZATION: TryGetComponent allocates 0 garbage on failure
        if (Physics.Raycast(ray, out RaycastHit hit, radius, pullLayer))
        {
            if (hit.collider.TryGetComponent<Highlightable>(out var newTarget))
            {
                if (currentTarget != null && currentTarget != newTarget)
                {
                    currentTarget.RemoveHighlight();
                }

                currentTarget = newTarget;
                currentTarget.Highlight(Color.green);
                return;
            }
        }

        ClearTarget();
    }

    private void ClearTarget()
    {
        if (currentTarget != null)
        {
            currentTarget.RemoveHighlight();
            currentTarget = null;
        }
    }

    // ---------------- EXECUTION ----------------

    private IEnumerator PullRoutine(PlayerMovement movement)
    {
        SoundManager.PlaySound(SoundType.PULL_ABILITY);
        isCasting = true;

        yield return new WaitForSeconds(delay);

        if (currentTarget == null)
        {
            isCasting = false;
            yield break;
        }

        Highlightable target = currentTarget;
        currentTarget = null;

        target.Highlight(Color.cyan);

        yield return new WaitForSeconds(0.1f);

        if (target == null)
        {
            isCasting = false;
            yield break;
        }

        GameObject targetObj = target.gameObject;
        Vector3 pullPoint = movement.transform.position;

        if (targetObj.TryGetComponent<EnemyAI>(out var enemy))
        {
            enemy.ApplyPull(pullPoint, force, pullDuration);
            enemy.Stun(pullDuration + stunDuration);
        }
        else if (targetObj.TryGetComponent<IPullable>(out var pullable))
        {
            pullable.Pull(pullPoint, force);
        }

        if (target != null)
        {
            target.RemoveHighlight();
        }

        isCasting = false;
    }

    // ---------------- DEBUG ----------------

    private void OnDrawGizmosSelected()
    {
        if (player == null) return;

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(player.position, radius);
    }
}