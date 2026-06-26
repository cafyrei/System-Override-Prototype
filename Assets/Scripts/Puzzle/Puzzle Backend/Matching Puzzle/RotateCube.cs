using UnityEngine;

public class RotateCube : MonoBehaviour
{
    [SerializeField] private float rotateAmount = 90f;
    [SerializeField] private float rotateSpeed = 300f;

    public float currentAngle = 0f;
    public float targetAngle = 0f;
    private bool isRotating = false;

    void Start()
    {
        currentAngle = transform.eulerAngles.y;
        targetAngle = currentAngle;
    }
    void Update()
    {
        if (!isRotating) return;

        Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );

        if (Quaternion.Angle(transform.rotation, targetRotation) <= 0.1f)
        {
            transform.rotation = targetRotation;
            currentAngle = targetAngle;
            isRotating = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (MatchingPuzzleManager.isPuzzleSolved) return;

        if (other.CompareTag("Bullet"))
        {
            if (!isRotating)
            {
                RotateObject();
            }

            Destroy(other.gameObject);
        }
    }

    void RotateObject()
    {
        targetAngle = currentAngle + rotateAmount;

        targetAngle = Mathf.Repeat(targetAngle + 180f, 360f) - 180f;

        isRotating = true;
        MatchingPuzzleManager.Instance.CheckPuzzle();
    }
}