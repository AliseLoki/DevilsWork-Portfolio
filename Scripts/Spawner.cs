using System.Collections.Generic;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private List<PopUp> _popUps;
        [SerializeField] private List<PopUp> _popUpsToActivate;
        [SerializeField] private List<Scull> _sculls;
        [SerializeField] private List<Enemy> _enemies;
        [SerializeField] private List<Transform> _cauldron;
        [SerializeField] private List<Transform> _gates;

        [SerializeField] private Enemy _enemyPrefab;
        [SerializeField] private Scull _scullPrefab;

        [SerializeField] private Player _player;
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private GameObject _bonusPlatform;

        [SerializeField] private int _enemiesAmount = 5;
        [SerializeField] private int _gatesAmount = 2;
        [SerializeField] private int _scullsAmount;
        [SerializeField] private float _enemiesWave = 1;
        [SerializeField] private float _speedModifier = 0.3f;
        private float _bonusHeightOffset = 0.2f;

        private void OnEnable()
        {
            SpawnSculls();
            SpawnEnemies();
            SpawnPopUps();
            ActivatePopUp();
        }

        private void OnEnemyKilled(Enemy enemy)
        {
            ActivateScull(enemy.transform);

            if (!CheckActiveEnemies()) ActivateEnemies();
        }

        private bool CheckActiveEnemies()
        {
            foreach (var enemy in _enemies)
            {
                if (enemy.gameObject.activeSelf)
                    return true;
            }

            return false;
        }

        private void SpawnEnemies()
        {
            for (int i = 0; i < _enemiesAmount; i++)
            {
                Enemy enemy = Instantiate(_enemyPrefab);
                _enemies.Add(enemy);

                _enemies[i].Init(_gates[Random.Range(0, _gatesAmount)], _enemiesWave,_gameManager);
                _enemies[i].transform.position = _cauldron[i].position;
                _enemies[i].EnemyKilled += OnEnemyKilled;
                _enemies[i].EnemyEscaped += OnEnemyEscaped;
            }
        }

        private void OnEnemyEscaped()
        {
            _gameManager.UpdateHearts();
            if (!CheckActiveEnemies()) ActivateEnemies();
        }

        private void SpawnSculls()
        {
            for (int i = 0; i < _scullsAmount; i++)
            {
                Scull scull = Instantiate(_scullPrefab);
                _sculls.Add(scull);
                _sculls[i].gameObject.SetActive(false);
            }
        }

        private void ActivateScull(Transform skullTransform)
        {
            Scull newScull = null;

            foreach (var scull in _sculls)
            {
                if (!scull.gameObject.activeSelf)
                {
                    scull.transform.position = skullTransform.position;
                    scull.gameObject.SetActive(true);
                    newScull = scull;
                    return;
                }
            }

            if (newScull == null)
            {
                Scull scull = Instantiate(_scullPrefab);
                scull.transform.position = skullTransform.position;
                _sculls.Add(scull);
                scull.gameObject.SetActive(true);
            }
        }

        private void ActivateEnemies()
        {
            _enemiesWave += _speedModifier;
            ActivatePopUp();

            for (int i = 0; i < _enemies.Count; i++)
            {
                _enemies[i].Init(_gates[Random.Range(0, _gatesAmount)], _enemiesWave,_gameManager);
                _enemies[i].transform.position = _cauldron[i].position;
                _enemies[i].gameObject.SetActive(true);
            }
        }

        private void SpawnPopUps()
        {
            foreach (var item in _popUps)
            {
                var newPopUp = Instantiate(item);
                item.gameObject.SetActive(false);
                _popUpsToActivate.Add(newPopUp);
            }
        }

        private void ActivatePopUp()
        {
            var newPopUp = _popUpsToActivate[Random.Range(0, _popUps.Count)];
            newPopUp.transform.position = new(_bonusPlatform.transform.position.x,_bonusPlatform.transform.position.y + _bonusHeightOffset,_bonusPlatform.transform.position.z);
            
            newPopUp.gameObject.SetActive(true);
        }
    }
}
