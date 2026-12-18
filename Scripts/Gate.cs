using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class Gate : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _escapeSmoke;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.TryGetComponent(out Enemy enemy))
            {
                print("Work");
                _escapeSmoke.Play();
            }
        }
    }
}
