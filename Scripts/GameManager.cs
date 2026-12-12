using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private AudioSource _soundsSource;
        [SerializeField] private Player _player;
        [SerializeField] private UI _ui;
        [SerializeField] private int _score;
        [SerializeField] private int _heart;
        private int _maxHeart = 13;

        private void OnEnable()
        {
            _heart = _maxHeart;
            _player.ScullIsPicked += OnScullIsPicked;
            _player.HeartIsPicked += OnHeartIsPicked;
            
        }

        private void OnDisable()
        {
            _player.ScullIsPicked -= OnScullIsPicked;
            _player.HeartIsPicked -= OnHeartIsPicked;
        }

        private void Start()
        {
            _ui.UpdateHeartText(_heart);
            _ui.UpdateScullsText(_score);
        }

        public void PlayEnemySound(AudioClip clip, float volume)
        {
            _soundsSource.PlayOneShot(clip, volume);
        }

        private void OnHeartIsPicked()
        {
            _heart++;
            _ui.UpdateHeartText(_heart);
        }

        private void OnScullIsPicked()
        {
            _score++;
            _ui.UpdateScullsText(_score);
        }

        public void UpdateHearts()
        {
            
                _heart--;
                _ui.UpdateHeartText(_heart);
           
              if(_heart == 0)  _ui.ShowGameOverText();
           
        }
    }
}
