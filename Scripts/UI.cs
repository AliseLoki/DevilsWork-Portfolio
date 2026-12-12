using TMPro;
using UnityEngine;

namespace Assets.MyLearnProject.Scripts
{
    public class UI : MonoBehaviour
    {
        [SerializeField] private TMP_Text _scullText;
        [SerializeField] private TMP_Text _heartText;
        [SerializeField] private TMP_Text _gameOverText;


        private void Start()
        {
            _gameOverText.gameObject.SetActive(false);
        }

        public void UpdateScullsText(int value)
        {
            _scullText.text = "Skulls: " + value;
        }

        public void UpdateHeartText(int heart)
        {
            _heartText.text = "Hearts: " + heart;
        }

        public void ShowGameOverText()
        {
            _gameOverText.gameObject.SetActive(true);   
        }
    }
}
