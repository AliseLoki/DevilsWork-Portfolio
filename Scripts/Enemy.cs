using System;
using System.Collections;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private AudioClip _deathSound;
        [SerializeField] private AudioClip _escapeSound;
        [SerializeField] private float _volume;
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

        private EnemyAnimator _enemyAnimator;
        private Transform _gatesTransform;
        private AudioSystem _audioSystem;
        private Transform _startTransform;
        private bool _isDying;

        public event Action<Enemy> EnemyKilled;
        public event Action EnemyEscaped;

        private void Awake()
        {
            _enemyAnimator = new(_animator);
        }

        private void OnEnable()
        {
            _isDying = false;
            _collider.enabled = true;
            int pause = UnityEngine.Random.Range(_minEscapeDelay, _maxEscapeDelay);
            Invoke(nameof(StartEscapingLoop), pause);
        }

        private void OnDisable()
        {
            CancelInvoke();
            StopAllCoroutines();
        }

        public void InitPrefab(AudioSystem audioSystem, Transform spawnPos)
        {
            _audioSystem = audioSystem;
            _startTransform = spawnPos;
        }

        public void InitGates( Transform gate)
        {
            _gatesTransform = gate;
        }

        public void UpdatePosition()
        {
            transform.position = _startTransform.position;
        }

        public void IncreaseSpeed(int wave)
        {
            _enemySpeed *= wave;
        }

        public void Init(Transform gates, float waveNumber, AudioSystem audioSystem)
        {
            _audioSystem = audioSystem;
            _gatesTransform = gates;
            _enemySpeed *= waveNumber;
        }

        public void Die()
        {
            _collider.enabled = false;
            _isDying = true;
            _enemyAnimator.SetDyingAnimation();
            Invoke(nameof(DeactivateEnemy), _deactivateTime);
        }

        private void StartEscapingLoop()
        {
            _enemyAnimator.SetEscapingAnimation();
            StartCoroutine(MoveUpRoutine(_height, _stickingOutDuration));
        }

        private void DeactivateEnemy()
        {
            _audioSystem.PlaySoundEffect(_deathSound, _volume);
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
            _enemyAnimator.SetWalkingAnimation();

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

            _audioSystem.PlaySoundEffect(_escapeSound, _volume);
            gameObject.SetActive(false);
            EnemyEscaped?.Invoke();

        }

        private void MoveUpDown(float height)
        {
            transform.position = new(transform.position.x, transform.position.y + height, transform.position.z);
        }
    }
}
