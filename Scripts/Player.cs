using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.MyLearnProject.Scripts
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private InputAction _moveAction;
        [SerializeField] private Animator _animator;
        [SerializeField] private AnimationClip _attackClip;
        [SerializeField] private AudioSystem _audioSystem;
        [SerializeField] private ParticleSystem _particleSystem;

        [SerializeField] private float _baseSpeed = 5f;
        [SerializeField] private float _turnSpeed = 30;
        [SerializeField] private float _xBound = 24;
        [SerializeField] private float _zBound = 10;
        [SerializeField] private int _speedModifier = 2;
        [SerializeField] private int _speedUpDuration = 5;
      
        private float _moveSpeed;
        private bool _isAttacking;

        private Coroutine _speedUpRoutine;
        private PlayerAnimator _playerAnimator;

        public event Action SkullIsPicked;
        public event Action HeartIsPicked;

        private void Awake()
        {
            _playerAnimator = new(_animator);
        }

        private void OnEnable()
        {
            _moveSpeed = _baseSpeed;
            _moveAction.Enable();
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            ResetPlayer();
        }

        private void Update()
        {
            if (!_isAttacking)
            {
                MovePlayer();
            }

            KeepPlayerInBounds(_xBound, _zBound);
        }

        private IEnumerator SpeedUpRoutine()
        {
            _particleSystem.Play();
            _moveSpeed = _baseSpeed * _speedModifier;
            yield return new WaitForSeconds(_speedUpDuration);
            _moveSpeed = _baseSpeed;
            _speedUpRoutine = null;
            _particleSystem.Stop();
        }

        private void MovePlayer()
        {
            Vector2 inputVector = _moveAction.ReadValue<Vector2>().normalized;
            Vector3 moveVector = new(inputVector.x, 0, inputVector.y);

            if (moveVector != Vector3.zero)
            {
                _playerAnimator.SetWalkAnimation(true);
                Quaternion targetRotation = Quaternion.LookRotation(moveVector);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _turnSpeed * Time.deltaTime);

                transform.Translate(_moveSpeed * Time.deltaTime * moveVector, Space.World);
            }
            else
            {
                _playerAnimator.SetWalkAnimation(false);
            }
        }

        private void KeepPlayerInBounds(float xBound, float zBound)
        {
            transform.position = new(Mathf.Clamp(transform.position.x, -xBound, xBound),
                transform.position.y,
                Mathf.Clamp(transform.position.z, -zBound, zBound));
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isActiveAndEnabled) { return; }

            if (other.TryGetComponent(out PopUp popUp))
            {
                PickUpPopUp(popUp);
            }

            if (other.TryGetComponent(out Enemy enemy))
            {
                Attack(enemy);
            }
        }

        private void PickUpPopUp(PopUp popUp)
        {
            popUp.Use();
            _audioSystem.PlaySoundEffect(popUp.PickUpSound, popUp.Volume);

            switch (popUp)
            {
                case Heart:
                    HeartIsPicked?.Invoke();
                    break;
                case Skull:
                    SkullIsPicked?.Invoke();
                    break;
                case SpeedUp:
                    _speedUpRoutine ??= StartCoroutine(SpeedUpRoutine());
                    break;
            }
        }

        private void Attack(Enemy enemy)
        {
            if (_isAttacking) { return; }

            _audioSystem.PlayAttackEffect();
            _isAttacking = true;
            TurnTo(enemy.transform);
            _playerAnimator.SetAttackAnimation();
            enemy.Die();
            Invoke(nameof(ChangeAttackState), _attackClip.length);
        }

        private void TurnTo(Transform target)
        {
            Vector3 lookDirection = target.position - transform.position;
            lookDirection.y = 0;

            if (lookDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }
        }

        private void ChangeAttackState()
        {
            _isAttacking = false;
        }

        private void ResetPlayer()
        {
            CancelInvoke();
            StopAllCoroutines();
            _speedUpRoutine = null;
            ChangeAttackState();
            _playerAnimator.ResetAttackAnimation();
        }
    }
}

