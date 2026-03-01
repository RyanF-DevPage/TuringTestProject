using UnityEngine;

namespace TuringTest
{
    public class PlayerShoot : MonoBehaviour
    {
        private PlayerInput input;

        [Header("Gun")]
        public MeshRenderer gunRenderer;
        public Color bulletGunColor;
        public Color rocketGunColor;

        [Header("Pools")]
        [field: SerializeField] public ObjectPool BulletPool { get; private set; }
        [field: SerializeField] public ObjectPool RocketPool { get; private set; }

        [Header("etc.")]
        [field: SerializeField] public Transform ShootCrossHair { get; private set; }
        [field: SerializeField] public float ShootForceMultiplier { get; private set; }

        private bool isSwitched;
        private IShootStrategy currentShootStrategy;

        private void Awake()
        {
            
            input = PlayerInput.GetInstance();
        }

        // Update is called once per frame
        void Update()
        {
            ShootStrategy();
        }

        private void ShootStrategy()
        {
            currentShootStrategy ??= new BulletShootStrategy(this); // redundant


            if (input.NextPressed)
            {
                isSwitched = !isSwitched;
            }

            if (isSwitched)
            {
                UIManager.GetInstance().ShowWeaponType("Bullet");
                gunRenderer.material.color = bulletGunColor;
                if (input.isShooting)
                {
                    currentShootStrategy = new BulletShootStrategy(this);
                    currentShootStrategy.Shoot();

                }
            }
            else
            {
                UIManager.GetInstance().ShowWeaponType("Rocket");
                gunRenderer.material.color = rocketGunColor;
                if (input.isShooting)
                {
                    currentShootStrategy = new RocketShootStrategy(this);
                    currentShootStrategy.Shoot();

                }
            }
        }
    }
}
