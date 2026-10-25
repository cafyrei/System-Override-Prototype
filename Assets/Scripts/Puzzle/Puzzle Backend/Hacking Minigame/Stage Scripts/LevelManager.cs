using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Layouts")]
    [SerializeField]
    private GameObject[] layouts;

    [Header("Gameplay Prefabs")]
    [SerializeField]
    private GameObject corePrefab;

    [SerializeField]
    private GameObject breakablePrefab;
    [SerializeField]
    private GameObject wallPrefab;

    private GameObject currentLayout;

    private void Start()
    {
        SpawnRandomLayout();
    }

    void SpawnRandomLayout()
    {
        int randomIndex = Random.Range(0, layouts.Length);

        currentLayout = Instantiate(layouts[randomIndex]);

        Debug.Log("Spawned Layout: " + currentLayout.name + "index" + randomIndex);
        SetupLayout();
    }

    void SetupLayout()
    {
        SpawnPoint[] points = currentLayout.GetComponentsInChildren<SpawnPoint>();

        foreach (SpawnPoint point in points)
        {
            switch (point.spawnType)
            {
                case SpawnType.Core:
                    Instantiate(
                        corePrefab,
                        point.transform.position,
                        Quaternion.identity,
                        currentLayout.transform
                    );
                    break;

                case SpawnType.Breakable:
                    Instantiate(
                        breakablePrefab,
                        point.transform.position,
                        Quaternion.identity,
                        currentLayout.transform
                    );
                    break;

                case SpawnType.Unbreakable:
                    Instantiate(
                        wallPrefab,
                        point.transform.position,
                        Quaternion.identity,
                        currentLayout.transform
                    );
                    break;
            }
        }
    }

    public void DestroyCurrentLayout()
    {
        if (currentLayout != null)
        {
            Destroy(currentLayout);
            currentLayout = null;
        }
    }
}