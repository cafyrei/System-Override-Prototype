using UnityEngine;

public class MinimapScript : MonoBehaviour
{
    [SerializeField] GameObject player;

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = new Vector3(player.transform.position.x, 40, player.transform.position.z);
    }
}
