using UnityEngine;

public class ShooterBullet : Shooter
{
    public GameObject bulletInstance;
    public Transform bulletSpawnPoint;
    void Start()
    {

    }

    void Update()
    {

    }
    public override void Shoot()
    {
        if (bulletInstance != null && bulletSpawnPoint != null)
        {
            Instantiate(bulletInstance, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
        }

    }
}