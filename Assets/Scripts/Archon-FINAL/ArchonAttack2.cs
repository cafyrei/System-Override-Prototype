using UnityEngine;

public class ArchonAttack2 : MonoBehaviour
{
    [SerializeField] Transform[] bulletLocations;
    [SerializeField] GameObject bulletPrefab;

    public float interval = 2f;
    public float resetInterval = 2f;

    // Update is called once per frame
    void Update()
    {
        if (interval <= 0f)
        {
            Shoot();
            interval = resetInterval;
        }
        else
        {
            interval -= Time.deltaTime;
        }
    }

    void Shoot()
    {
        foreach (var bulletLocation in bulletLocations)
        {
            GameObject bullet = Instantiate(bulletPrefab, bulletLocation.position, bulletLocation.rotation);
            SoundManager.PlaySound(SoundType.ARCHON_SHOOT);
        }
    }
}
