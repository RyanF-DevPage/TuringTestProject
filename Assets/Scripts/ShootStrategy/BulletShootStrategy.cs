using UnityEngine;

namespace TuringTest
{
    public class BulletShootStrategy : IShootStrategy
    {
        PlayerShoot playerShoot;
        Transform shootPoint;

        public BulletShootStrategy(PlayerShoot shootStrategy)
        {
            playerShoot = shootStrategy;
            shootPoint = playerShoot.ShootCrossHair;

        }

        public void Shoot()
        {
            PooledObject poolBullet = playerShoot.BulletPool.GetPooledObject();
            poolBullet.gameObject.SetActive(true);
            Rigidbody bullet = poolBullet.GetComponent<Rigidbody>();

            bullet.linearVelocity = Vector3.zero;
            bullet.transform.SetPositionAndRotation(shootPoint.position, shootPoint.rotation);

            bullet.AddForce(shootPoint.forward * playerShoot.ShootForceMultiplier);
            playerShoot.BulletPool.DestroyPooledObject(poolBullet, 5f);
        }
    }
}
