using UnityEngine;

namespace TuringTest
{
    public class PooledObject : MonoBehaviour
    {
        private float timer;
        private bool setToDestroy;
        private float destroyTime = 0f;

        ObjectPool associatedPool;

        private void Update()
        {
            if (setToDestroy)
            {
                timer += Time.deltaTime;

                if (timer >= destroyTime)
                {
                    setToDestroy = false;
                    timer = 0f;
                    Destroy();
                }
            }
        }

        public void SetObjectPool(ObjectPool pool)
        {
            associatedPool = pool;
            timer = 0f;
            destroyTime = 0f;
            setToDestroy = false;
        }

        public void Destroy()
        {
            if (associatedPool != null) 
            {
                associatedPool.RestoreObject(this);
            }
        }

        public void Destroy(float time)
        {
            setToDestroy = true;
            destroyTime = time;
        }


    }
}