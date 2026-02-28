using UnityEngine;

namespace TuringTest
{
    public class RocketShootStrategy : IShootStrategy
    {
        PlayerShoot playerShoot;
        Transform shootPoint;
        private float extraSpeed = 1.2f;

        public RocketShootStrategy(PlayerShoot shootStrategy)
        {
            playerShoot = shootStrategy;
            shootPoint = playerShoot.ShootCrossHair;

        }

        public void Shoot()
        {
            PooledObject poolRocket = playerShoot.RocketPool.GetPooledObject();
            poolRocket.gameObject.SetActive(true);
            Rigidbody rocket = poolRocket.GetComponent<Rigidbody>();

            rocket.linearVelocity = Vector3.zero;
            rocket.transform.SetPositionAndRotation(shootPoint.position, shootPoint.rotation);

            rocket.AddForce(shootPoint.forward * playerShoot.ShootForceMultiplier * extraSpeed);
            playerShoot.RocketPool.DestroyPooledObject(poolRocket, 5f);
        }
    }
}
