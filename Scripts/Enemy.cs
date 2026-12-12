using System;
using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class Enemy : MonoBehaviour
    {
        private static readonly int IsEscapingHash = Animator.StringToHash("IsEscaping");
        private static readonly int IsDyingHash = Animator.StringToHash("IsDying");
        private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

        [SerializeField] private GameManager _gameManager;

        [SerializeField] private AudioClip _deathSound;
        [SerializeField] private AudioClip _escapeSound;
        [SerializeField] private float _volume;
        public AudioClip DeathSound => _deathSound;
        public float Volume => _volume;

        [SerializeField] private Animator _animator;
        [SerializeField] private CapsuleCollider _collider;
        [SerializeField] private int _heightChangeValue = 5;
        [SerializeField] private int _moveUpCount = 10;
        [SerializeField] private float _enemySpeed = 2f;
        [SerializeField] private float _height = 0.5f;
        [SerializeField] private float _minDistance = 0.1f;
        [SerializeField] private float _stickingOutDuration = 0.5f;
        [SerializeField] private float _heightMultiplier = 2;
        [SerializeField] private float _deactivateTime = 3;
        [SerializeField] private int _maxEscapeDelay = 5;
        [SerializeField] private int _minEscapeDelay = 0;
        private Transform _gatesTransform;
        private bool _isDying;

        public event Action<Enemy> EnemyKilled;
        public event Action EnemyEscaped;

        private void OnEnable()
        {
            _isDying = false;
            _collider.enabled = true;
            int pause = UnityEngine.Random.Range(_minEscapeDelay, _maxEscapeDelay);
            Invoke(nameof(StartEscapingLoop), pause);
        }

        public void Init(Transform gates, float waveNumber, GameManager gameManager)
        {
            _gameManager = gameManager;
            _gatesTransform = gates;
            _enemySpeed *= waveNumber;
        }

        public void Die()
        {  
            _collider.enabled = false;
            _isDying = true;
            StartCoroutine(PauseRoutine(1.17f));
            _animator.SetBool(IsWalkingHash, false);
            _animator.SetTrigger(IsDyingHash);
          
          

            Invoke(nameof(DeactivateEnemy), _deactivateTime);
        }

        private IEnumerator PauseRoutine(float pause)
        {
            yield return new WaitForSeconds(pause);
        }
        private void StartEscapingLoop()
        {
            _animator.SetTrigger(IsEscapingHash);
            StartCoroutine(MoveUpRoutine(_height, _stickingOutDuration));
        }

        private void DeactivateEnemy()
        {
              _gameManager.PlayEnemySound(_deathSound, _volume);
            gameObject.SetActive(false);
            EnemyKilled?.Invoke(this);
        }

        private IEnumerator MoveUpRoutine(float height, float duration)
        {
            for (int i = 0; i < _moveUpCount; i++)
            {
                if (i == _heightChangeValue) height *= _heightMultiplier;

                MoveUpDown(height);
                yield return new WaitForSeconds(duration);
                MoveUpDown(-height);
                yield return new WaitForSeconds(duration);
            }

            StartCoroutine(EscapeRoutine());
        }

        private IEnumerator EscapeRoutine()
        {
            _animator.SetBool(IsWalkingHash, true);

            while (Vector3.Distance(transform.position, _gatesTransform.position) > _minDistance)
            {
                if (_isDying)
                {
                    yield break;
                }

                Vector3 direction = (_gatesTransform.position - transform.position).normalized;
                direction.y = 0;

                if (direction != Vector3.zero)
                {
                    transform.rotation = Quaternion.LookRotation(-direction);
                }

                transform.position = Vector3.MoveTowards(transform.position, _gatesTransform.position, _enemySpeed * Time.deltaTime);
                yield return null;
            }

            _gameManager.PlayEnemySound(_escapeSound, _volume);
            gameObject.SetActive(false);
            EnemyEscaped?.Invoke();

        }

        private void MoveUpDown(float height)
        {
            transform.position = new(transform.position.x, transform.position.y + height, transform.position.z);
        }
    }
}
