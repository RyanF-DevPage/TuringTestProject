using UnityEngine;
using UnityEngine.Audio;

namespace TuringTest
{
    public class SoundManager : MonoBehaviour
    {

        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip pickupSFX;
        [SerializeField] private AudioClip interactSFX;
        [SerializeField] private AudioClip doorOpenSFX;
        [SerializeField] private AudioClip deadSFX;
        [SerializeField] private AudioClip gameWinSFX;

        #region Singleton
        public static SoundManager instance;
        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
        }

        public static SoundManager GetInstance()
        {
            return instance;
        }
        #endregion

        public void PlayDoorOpen()
        {
            audioSource.PlayOneShot(doorOpenSFX);
        }

        public void PlayInteraction()
        {
            audioSource.PlayOneShot(interactSFX);
        }

        public void PlayPickUp()
        {
            audioSource.PlayOneShot(pickupSFX);
        }

        public void PlayDead()
        {
            audioSource.PlayOneShot(deadSFX);
        }

        public void PlayGameWin()
        {
            audioSource.PlayOneShot(gameWinSFX);
        }
    }
}
