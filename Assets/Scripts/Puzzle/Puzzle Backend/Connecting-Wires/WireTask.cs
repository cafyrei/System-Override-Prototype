using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class VariableAssignmentData
{
    [Header("Displayed Text")]
    public string valueText; // Example: 25, "Abrion", True
    public string typeText;  // Example: int, str, bool

    [Header("Hidden Matching Key")]
    public string key;       // Example: int, str, bool
}

public class WireTask : MonoBehaviour
{
    [Header("Variable Assignment Values")]
    [SerializeField] private List<VariableAssignmentData> possibleValues = new List<VariableAssignmentData>();

    [Header("Timer")]
    [SerializeField] private float timeLimit = 30f;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Wire Visuals")]
    [SerializeField] private Color neutralWireColor = Color.white;

    [Header("Wires")]
    public List<Wire> leftWires = new List<Wire>();
    public List<Wire> rightWires = new List<Wire>();

    [Header("Line UI")]
    [SerializeField] private UIWireLine linePrefab;
    [SerializeField] private RectTransform lineParent;

    [Header("Canvas")]
    [SerializeField] private Canvas canvas;

    [Header("Current Wire State")]
    public Wire currentDraggedWire;
    public Wire currentHoveredWire;

    private int successfulConnections;
    private int requiredConnections;

    private float currentTime;
    private bool puzzleCompleted;

    private readonly List<UIWireLine> spawnedLines = new List<UIWireLine>();

    private SceneTransition transition;
    private PlayerMovement player;

    private void Awake()
    {
        if (canvas == null)
            canvas = GetComponentInParent<Canvas>();

        if (lineParent == null && canvas != null)
            lineParent = canvas.transform as RectTransform;
    }

    private void Start()
    {
        RandomizeVariableAssignment();

        transition = FindAnyObjectByType<SceneTransition>();
        player = FindAnyObjectByType<PlayerMovement>();
    }

    private void Update()
    {
        if (puzzleCompleted) return;

        currentTime -= Time.deltaTime;
        UpdateTimerText();

        if (currentTime <= 0f)
        {
            RestartPuzzle();
        }
    }

    private void RandomizeVariableAssignment()
    {
        successfulConnections = 0;
        currentDraggedWire = null;
        currentHoveredWire = null;

        foreach (Wire wire in leftWires)
        {
            wire.isLeftWire = true;
            wire.ResetWire();
        }

        foreach (Wire wire in rightWires)
        {
            wire.isLeftWire = false;
            wire.ResetWire();
        }

        int maxPairCount = Mathf.Min(leftWires.Count, rightWires.Count);

        List<VariableAssignmentData> selectedValues = GetRandomUniqueKeyItems(possibleValues, maxPairCount);

        int pairCount = selectedValues.Count;

        requiredConnections = pairCount;
        currentTime = timeLimit;
        puzzleCompleted = false;

        UpdateTimerText();

        List<int> leftIndexes = GetShuffledIndexes(leftWires.Count);
        List<int> rightIndexes = GetShuffledIndexes(rightWires.Count);

        for (int i = 0; i < pairCount; i++)
        {
            VariableAssignmentData data = selectedValues[i];

            Wire leftWire = leftWires[leftIndexes[i]];
            Wire rightWire = rightWires[rightIndexes[i]];

            leftWire.SetData(data.valueText, data.key, neutralWireColor);
            rightWire.SetData(data.typeText, data.key, neutralWireColor);
        }
    }

    private List<VariableAssignmentData> GetRandomUniqueKeyItems(List<VariableAssignmentData> source, int count)
    {
        Dictionary<string, List<VariableAssignmentData>> groupedByKey = new Dictionary<string, List<VariableAssignmentData>>();

        foreach (VariableAssignmentData data in source)
        {
            if (data == null) continue;
            if (string.IsNullOrEmpty(data.key)) continue;

            if (!groupedByKey.ContainsKey(data.key))
                groupedByKey.Add(data.key, new List<VariableAssignmentData>());

            groupedByKey[data.key].Add(data);
        }

        List<string> uniqueKeys = new List<string>(groupedByKey.Keys);
        uniqueKeys = ShuffleList(uniqueKeys);

        int finalCount = Mathf.Min(count, uniqueKeys.Count);

        List<VariableAssignmentData> result = new List<VariableAssignmentData>();

        for (int i = 0; i < finalCount; i++)
        {
            string key = uniqueKeys[i];
            List<VariableAssignmentData> valuesWithSameKey = groupedByKey[key];

            int randomValueIndex = Random.Range(0, valuesWithSameKey.Count);
            result.Add(valuesWithSameKey[randomValueIndex]);
        }

        return result;
    }

    private List<T> ShuffleList<T>(List<T> list)
    {
        List<T> shuffled = new List<T>(list);

        for (int i = 0; i < shuffled.Count; i++)
        {
            int randomIndex = Random.Range(i, shuffled.Count);

            T temp = shuffled[i];
            shuffled[i] = shuffled[randomIndex];
            shuffled[randomIndex] = temp;
        }

        return shuffled;
    }

    private void UpdateTimerText()
    {
        if (timerText == null) return;

        int seconds = Mathf.CeilToInt(currentTime);
        seconds = Mathf.Max(seconds, 0);

        timerText.text = "Time Left: " + seconds.ToString();
    }

    private void RestartPuzzle()
    {
        foreach (UIWireLine line in spawnedLines)
        {
            if (line != null)
                Destroy(line.gameObject);
        }

        spawnedLines.Clear();

        RandomizeVariableAssignment();

        Debug.Log("Time ran out. Wire puzzle restarted.");
    }

    private List<int> GetShuffledIndexes(int count)
    {
        List<int> indexes = new List<int>();

        for (int i = 0; i < count; i++)
            indexes.Add(i);

        for (int i = 0; i < indexes.Count; i++)
        {
            int randomIndex = Random.Range(i, indexes.Count);

            int temp = indexes[i];
            indexes[i] = indexes[randomIndex];
            indexes[randomIndex] = temp;
        }

        return indexes;
    }

    public UIWireLine CreateLine(Wire wire)
    {
        UIWireLine newLine = Instantiate(linePrefab, lineParent);
        newLine.SetColor(neutralWireColor);
        newLine.Show();

        spawnedLines.Add(newLine);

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

        return leftWire.assignmentKey == rightWire.assignmentKey;
    }

    public void RegisterConnection(Wire leftWire, Wire rightWire)
    {
        successfulConnections++;

        Debug.Log("Variable connected: " + successfulConnections + "/" + requiredConnections);

        if (successfulConnections >= requiredConnections)
        {
            puzzleCompleted = true;

            CanvasManager.Instance.SetCanvasState(true);
            ObjectiveManager.Instance.NextObjective();

            if (player != null)
            {
                player.SetMovementState(true);
                player.isInPuzzle = false;
            }

            string sceneName = gameObject.scene.name;

            if (transition != null)
                transition.UnloadScene(sceneName);
        }
    }
}