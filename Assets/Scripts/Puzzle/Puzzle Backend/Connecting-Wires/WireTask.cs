using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class WireTask : MonoBehaviour
{
    [Header("Wire Colors")]
    public List<Color> wireColors = new List<Color>();

    [Header("Wires")]
    public List<Wire> leftWires = new List<Wire>();
    public List<Wire> rightWires = new List<Wire>();

    [Header("Line UI")]
    [SerializeField] private UIWireLine linePrefab;
    [SerializeField] private RectTransform lineParent;

    [Header("Canvas")]
    [SerializeField] private Canvas canvas;

    private List<Color> availableColors;
    private List<int> availableLeftWireIndex;
    private List<int> availableRightWireIndex;

    [Header("Current Wire State")]
    public Wire currentDraggedWire;
    public Wire currentHoveredWire;

    private int successfulConnections;

    SceneTransition transition;
    PlayerMovement player;

    private void Awake()
    {
        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        if (lineParent == null)
            lineParent = canvas.transform as RectTransform;
    }

    private void Start()
    {
        RandomizeWires();
        transition = FindAnyObjectByType<SceneTransition>();
        player = FindAnyObjectByType<PlayerMovement>();
    }

    private void RandomizeWires()
    {
        availableColors = new List<Color>(wireColors);
        availableLeftWireIndex = new List<int>();
        availableRightWireIndex = new List<int>();

        for (int i = 0; i < leftWires.Count; i++)
        {
            leftWires[i].isLeftWire = true;
            availableLeftWireIndex.Add(i);
        }

        for (int i = 0; i < rightWires.Count; i++)
        {
            rightWires[i].isLeftWire = false;
            availableRightWireIndex.Add(i);
        }

        while (availableColors.Count > 0 &&
               availableLeftWireIndex.Count > 0 &&
               availableRightWireIndex.Count > 0)
        {
            Color pickedColor = availableColors[Random.Range(0, availableColors.Count)];

            int pickedLeftListIndex = Random.Range(0, availableLeftWireIndex.Count);
            int pickedRightListIndex = Random.Range(0, availableRightWireIndex.Count);

            int leftWireIndex = availableLeftWireIndex[pickedLeftListIndex];
            int rightWireIndex = availableRightWireIndex[pickedRightListIndex];

            leftWires[leftWireIndex].SetColor(pickedColor);
            rightWires[rightWireIndex].SetColor(pickedColor);

            availableColors.Remove(pickedColor);
            availableLeftWireIndex.RemoveAt(pickedLeftListIndex);
            availableRightWireIndex.RemoveAt(pickedRightListIndex);
        }
    }

    public UIWireLine CreateLine(Wire wire)
    {
        UIWireLine newLine = Instantiate(linePrefab, lineParent);
        newLine.SetColor(wire.customColor);
        newLine.Show();

        return newLine;
    }

    public Vector2 ScreenToLineLocalPoint(Vector2 screenPosition)
    {
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            lineParent,
            screenPosition,
            uiCamera,
            out Vector2 localPoint
        );

        return localPoint;
    }

    public Vector2 GetWireLocalPosition(Wire wire)
    {
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(
            uiCamera,
            wire.RectTransform.position
        );

        return ScreenToLineLocalPoint(screenPoint);
    }

    public Wire GetHoveredRightWire(PointerEventData eventData)
    {
        if (EventSystem.current == null)
            return null;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            Wire wire = result.gameObject.GetComponentInParent<Wire>();

            if (wire == null) continue;
            if (wire.isLeftWire) continue;
            if (wire.IsConnected) continue;

            return wire;
        }

        return null;
    }

    public bool CanConnect(Wire leftWire, Wire rightWire)
    {
        if (leftWire == null || rightWire == null) return false;
        if (!leftWire.isLeftWire) return false;
        if (rightWire.isLeftWire) return false;
        if (leftWire.IsConnected || rightWire.IsConnected) return false;

        return ColorsMatch(leftWire.customColor, rightWire.customColor);
    }

    private bool ColorsMatch(Color a, Color b)
    {
        return Mathf.Approximately(a.r, b.r) &&
               Mathf.Approximately(a.g, b.g) &&
               Mathf.Approximately(a.b, b.b) &&
               Mathf.Approximately(a.a, b.a);
    }

    public void RegisterConnection(Wire leftWire, Wire rightWire)
    {
        successfulConnections++;

        Debug.Log("Wire connected: " + successfulConnections + "/" + leftWires.Count);

        if (successfulConnections >= leftWires.Count)
        {
            // GameResultBus.Win();
            CanvasManager.Instance.SetCanvasState(true);
            ObjectiveManager.Instance.NextObjective();
            player.SetMovementState(true);
            player.isInPuzzle = false;
            string sceneName = gameObject.scene.name;
            transition.UnloadScene(sceneName);
        }
    }
}