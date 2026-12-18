using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class Rotator: MonoBehaviour
    {
       [SerializeField] private float _rotationSpeed = 130;

        private void Update()
        {
            transform.Rotate(Vector3.up* Time.deltaTime*_rotationSpeed);
        }
    }
}
