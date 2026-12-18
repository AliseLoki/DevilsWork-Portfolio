using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.MyLearnProject.Scripts
{
    public class AudioSystem : MonoBehaviour
    {
        [SerializeField] private AudioSource _effectsSource;
        [SerializeField] private AudioClip _hitAudio;

        public void PlayAttackEffect()
        {
            _effectsSource.PlayOneShot(_hitAudio);
        }

        public void PlaySoundEffect(AudioClip pickUpSound, float volume)
        {
            _effectsSource.PlayOneShot(pickUpSound, volume);
        }
    }
}
