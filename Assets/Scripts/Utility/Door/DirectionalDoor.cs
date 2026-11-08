using UnityEngine;
using System.Collections;

public class DirectionalDoor : MonoBehaviour
{
    public enum OpenDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    [Header("Door Settings")]
    [SerializeField] private string doorID;
    [SerializeField] private OpenDirection openDirection;
    [SerializeField] private float openDistance = 3f;
    [SerializeField] private float openSpeed = 2f;

    private Vector3 closedPosition;
    private Vector3 targetPosition;
    private bool isOpen = false;
    private bool isMoving = false;

    public string DoorID => doorID;

    void Start()
    {
        DoorRegistry.Register(this);

        closedPosition = transform.position;

        Vector3 offset = Vector3.zero;

        switch (openDirection)
        {
            case OpenDirection.Up:
                offset = Vector3.up * openDistance;
                break;

            case OpenDirection.Down:
                offset = Vector3.down * openDistance;
                break;

            case OpenDirection.Left:
                offset = Vector3.left * openDistance;
                break;

            case OpenDirection.Right:
                offset = Vector3.right * openDistance;
                break;
        }

        targetPosition = closedPosition + offset;
    }

    void OnDestroy()
    {
        DoorRegistry.Unregister(this);
    }

    public void Open()
    {
        if (!isOpen && !isMoving)
        {
            StartCoroutine(MoveDoor());
        }
    }

    public void Close()
    {
        if (isOpen && !isMoving)
        {
            StartCoroutine(MoveDoor());
        }
    }

    public void ToggleDoor()
    {
        if (!isMoving)
        {
            StartCoroutine(MoveDoor());
        }
    }

    IEnumerator MoveDoor()
    {
        isMoving = true;

        if (doorID == "000000133255")
        {
            ObjectiveManager.Instance.NextObjective();
        }
        
        Vector3 start = transform.position;
        Vector3 end = isOpen ? closedPosition : targetPosition;

        float time = 0f;
        float duration = 1f / openSpeed;

        while (time < duration)
        {
            float t = time / duration;
            transform.position = Vector3.Lerp(start, end, t);

            time += Time.deltaTime;
            yield return null;
        }

        transform.position = end;
        isOpen = !isOpen;
        isMoving = false;
    }
}