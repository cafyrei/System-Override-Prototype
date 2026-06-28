using UnityEngine;

public class ObjChecker : MonoBehaviour
{
    [SerializeField] GameObject[] toDisable;
    ObjectiveManager objectiveManager;
    void Start()
    {
        objectiveManager = FindAnyObjectByType<ObjectiveManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (objectiveManager.CurrentIndex == 3)
        {
            foreach (GameObject obj in toDisable)
            {
                obj.SetActive(false);
            }
            gameObject.SetActive(false);
        }
    }
}
