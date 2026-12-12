using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public abstract class PopUp : MonoBehaviour
    {
        [SerializeField] private AudioClip _pickUpSound;
        [SerializeField] private float _volume;

        public AudioClip PickUpSound => _pickUpSound;
        public float Volume => _volume;

        public virtual void Use()
        {
            gameObject.SetActive(false);
        }
    }
}
