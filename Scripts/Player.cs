using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.MyLearnProject.Scripts
{
    public class Player : MonoBehaviour
    {
        private static readonly int IsAttackingHash = Animator.StringToHash("IsAttacking");
        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");
        [SerializeField] private InputAction _moveAction;

        [SerializeField] private Animator _animator;
        [SerializeField] private float _moveSpeed = 5;
        [SerializeField] private float _turnSpeed = 30;
        [SerializeField] private float _leftBound = 24;
        [SerializeField] private float _forwardBound = 10;
        [SerializeField] private int _speedModifier = 2;
        [SerializeField] private int _speedUpDuration = 5;
        [SerializeField] private float _animationDuration =1.17f;

        [SerializeField] private AudioSource _audio;
        [SerializeField] private AudioClip _hitAudio;
        [SerializeField] private AudioClip _popUpAudio;

        private bool _isAttacking;
        private Coroutine _speedUpRoutine;

        public event Action ScullIsPicked;
        public event Action HeartIsPicked;

        private void OnEnable()
        {
            _moveAction.Enable();
        }

        private void Update()
        {
            if (!_isAttacking)
            {
                MovePlayer();
            }

            KeepPlayerInBounds();
        }

        private IEnumerator SpeedUpRoutine()
        {
            _moveSpeed *= _speedModifier;
            yield return new WaitForSeconds(_speedUpDuration);
            _moveSpeed /= _speedModifier;
            _speedUpRoutine = null;
        }

        private void MovePlayer()
        {
          
            Vector2 inputVector = _moveAction.ReadValue<Vector2>().normalized;
            Vector3 moveVector = new(inputVector.x, 0, inputVector.y);

            if (moveVector != Vector3.zero)
            {
                _animator.SetBool(IsWalkingHash, true);
                Quaternion targetRotation = Quaternion.LookRotation(moveVector);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _turnSpeed * Time.deltaTime);

                transform.Translate(_moveSpeed * Time.deltaTime * moveVector, Space.World);
            }
            else
            {
                _animator.SetBool(IsWalkingHash, false);
            }
        }

        private void KeepPlayerInBounds()
        {
            if (transform.position.x > _leftBound)
            {
                transform.position = new(_leftBound, transform.position.y, transform.position.z);
            }
            if (transform.position.x < -_leftBound)
            {
                transform.position = new(-_leftBound, transform.position.y, transform.position.z);
            }
            if (transform.position.z > _forwardBound)
            {
                transform.position = new(transform.position.x, transform.position.y, _forwardBound);
            }
            if (transform.position.z < -_forwardBound)
            {
                transform.position = new(transform.position.x, transform.position.y, -_forwardBound);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if(other.TryGetComponent(out Heart heart))
            {
                _audio.PlayOneShot(heart.PickUpSound, heart.Volume);
                heart.Use();
                HeartIsPicked?.Invoke();
            }

            if (other.TryGetComponent(out SpeedUp speedUp))
            {
                _audio.PlayOneShot(speedUp.PickUpSound,speedUp.Volume);
                speedUp.Use();
                _speedUpRoutine ??= StartCoroutine(SpeedUpRoutine());
            }

            if (other.TryGetComponent(out Scull scull))
            {
                _audio.PlayOneShot(scull.PickUpSound,scull.Volume);
                scull.Use();
                ScullIsPicked?.Invoke();
            }

            if (other.TryGetComponent(out Enemy enemy)&& !_isAttacking)
            {
                _audio.PlayOneShot(_hitAudio);
                _isAttacking = true;
                Vector3 lookDirection = (enemy.transform.position - transform.position).normalized;
                lookDirection.y = 0;
                transform.rotation = Quaternion.LookRotation(lookDirection);

                _animator.SetBool(IsWalkingHash, false);
                _animator.SetTrigger(IsAttackingHash);
                enemy.Die();
                Invoke(nameof(ChangeAttackState), _animationDuration);
            }
        }

        private void ChangeAttackState()
        {
            _isAttacking = false;
        }
    }
}

