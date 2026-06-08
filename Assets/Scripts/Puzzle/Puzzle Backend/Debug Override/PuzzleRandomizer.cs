using Unity.VisualScripting;
using UnityEngine;

public class PuzzleRandomizer : MonoBehaviour
{
    [SerializeField] PuzzleSet[] puzzleSets;
    PuzzleSet currentPuzzle;
    public GameObject PickRandomPuzzle()
    {
        foreach (var puzzle in puzzleSets)
        {
            puzzle.gameObject.SetActive(false);
        }

        int index = Random.Range(0, puzzleSets.Length);

        return puzzleSets[index].gameObject;
    }
}
