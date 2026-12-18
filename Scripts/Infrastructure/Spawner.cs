using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts.Infrastructure
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private PrefabsCatalog _catalog;

        [Header("ObjectsInScene")]
        [SerializeField] private List<Gate> _gates;
        [SerializeField] private List<Transform> _cauldrons;
        [SerializeField] private Transform _bonusPlatform;
        [SerializeField] private AudioSystem _audio;

        private Fabrica _fabrica;
        private Pool _pool;

        private int _wave = 1;
        private bool _isGameOver = false;

        public event Action EnemyEscaped;

        private void OnDestroy()
        {
            UnsubscribeFromEnemiesEvents();
        }

        public void Init(Pool pool, Fabrica fabrica)
        {
            _pool = pool;
            _fabrica = fabrica;
        }

        public void StartGame()
        {
            _pool.AddEnemies(_fabrica.CreateEnemies(_audio, _cauldrons, _catalog.Enemy));
            _pool.AddSkulls(_fabrica.CreateSkulls(_catalog.Skull, _catalog.SkullsAmount));
            _pool.AddPopUps(_fabrica.CreatePopUps(_catalog.PopUps, _bonusPlatform));

            SubscribeToEnemiesEvents();
            ActivateEnemies(_gates, _wave);
        }

        public void StopGame()
        {
            _isGameOver = true;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                ActivatePopUp();
            }
        }

        private void ActivateEnemies(List<Gate> gates, int wave)
        {
            if (_isGameOver) return;

            //возможно передавать в гейм менеджер для отрисовки 
            ActivatePopUp();
            _wave++;

            foreach (Enemy enemy in _pool.Enemies)
            {
                Transform randomGate = gates[UnityEngine.Random.Range(0, gates.Count)].transform;
                enemy.InitGates(randomGate);
                enemy.UpdatePosition();
                enemy.IncreaseSpeed(wave);
                enemy.gameObject.SetActive(true);
            }
        }

        private void SubscribeToEnemiesEvents()
        {
            foreach (Enemy enemy in _pool.Enemies)
            {
                enemy.EnemyKilled += OnEnemyKilled;
                enemy.EnemyEscaped += OnEnemyEscaped;
            }
        }

        private void UnsubscribeFromEnemiesEvents()
        {
            if (_pool == null) return;

            foreach (Enemy enemy in _pool.Enemies)
            {
                enemy.EnemyKilled -= OnEnemyKilled;
                enemy.EnemyEscaped -= OnEnemyEscaped;
            }
        }

        private void OnEnemyKilled(Enemy enemy)
        {
            SpawnSkull(enemy);

            if (!_pool.HasActiveEnemies()) ActivateEnemies(_gates, _wave);
        }

        private void SpawnSkull(Enemy enemy)
        {
            Skull newSkull = _pool.GetInactiveSkull();

            if (newSkull == null)
            {
                newSkull = _fabrica.CreateNewSkull(_catalog.Skull);
                _pool.AddSkull(newSkull);
            }

            newSkull.transform.position = enemy.transform.position;
            newSkull.gameObject.SetActive(true);
        }

        private void OnEnemyEscaped()
        {
            EnemyEscaped?.Invoke();
            if (!_pool.HasActiveEnemies()) ActivateEnemies(_gates, _wave);
        }

        private void ActivatePopUp()
        {
            if (_bonusPlatform.childCount <= _pool.CountActivePopUps()) return;

            var newPopUp = _pool.GetInactivePopUp();

            if (newPopUp == null) return;

            var spawnPos = ChooseSpawnPose();

            if (spawnPos == null) return;

            newPopUp.transform.position = spawnPos.position;
            newPopUp.gameObject.SetActive(true);
        }

        private Transform ChooseSpawnPose()
        {
            foreach (Transform child in _bonusPlatform.transform)
            {
                bool isOccupied = false;

                foreach (var popUp in _pool.PopUps)
                {
                    if (popUp.gameObject.activeSelf && popUp.transform.position == child.position)
                    {
                        isOccupied = true;
                        break;
                    }
                }

                if (!isOccupied) return child;
            }

            return null;
        }
    }
}
