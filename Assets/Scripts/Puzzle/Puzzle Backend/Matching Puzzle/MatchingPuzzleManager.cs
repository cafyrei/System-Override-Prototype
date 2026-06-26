using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MatchingPuzzleManager : MonoBehaviour
{
    public static MatchingPuzzleManager Instance;
    [Header("Puzzle Cubes")]
    [SerializeField] GameObject[] cubes;

    [Header("Cube Prefab Block to Spawn")]
    [SerializeField] GameObject cubePrefab;
    
    [Header("Spawn Point")]
    [SerializeField] Transform spawnPoint;

    List<float> correctRotations = new List<float>();
    // public List<float> rotateCubes = new List<float>();
    List<RotateCube> rotateCubeScripts = new List<RotateCube>();

    public static bool isPuzzleSolved;
    bool isFinished = false;

    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        
        foreach (GameObject child in cubes)
        {
            CorrectRotation correctRotationScript = child.GetComponent<CorrectRotation>();
            RotateCube rotateCubeScript = child.GetComponent<RotateCube>();

            correctRotations.Add(correctRotationScript.correctRotation);
            rotateCubeScripts.Add(rotateCubeScript);
        }
    }

    void Update()
    {
        if (isFinished) return;

        if (isPuzzleSolved)
        {
            ObjectiveManager.Instance.NextObjective();
            SpawnPrefab();
            isFinished = true;
        }
    }
    public bool CheckPuzzle()
    {
        isPuzzleSolved = true;
        
        for (int i = 0; i < correctRotations.Count; i++)
        {
            if (rotateCubeScripts[i].targetAngle != correctRotations[i])
            {
                isPuzzleSolved = false;
            }
        }
        return isPuzzleSolved;
    }

    void SpawnPrefab()
    {
        Instantiate(cubePrefab, spawnPoint.position, Quaternion.identity);
    }
}
