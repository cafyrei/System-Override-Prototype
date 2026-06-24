using UnityEngine;

public class MinimapScript : MonoBehaviour
{
    [SerializeField] GameObject player;
    private Quaternion fixedRotation;

    // Update is called once per frame

    void Start()
    {
        fixedRotation = Quaternion.Euler(90f, 0f, 0f);
    }
    void LateUpdate()
    {
        transform.position = new Vector3(player.transform.position.x, 40, player.transform.position.z);
        transform.rotation = fixedRotation;
    }
}
