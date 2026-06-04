using UnityEngine;

public class BulletMiniGame : MonoBehaviour
{
    [SerializeField] private float speed = 25f;

    private void Start()
    {
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Wall"))
        {
            Destroy(this.gameObject);
            return;
        }

        other.GetComponent<BlockCollision>()?.Hit();

        Destroy(gameObject);
    }

    private void Update()
    {
        transform.position +=
            transform.forward * speed * Time.deltaTime;
    }
}
