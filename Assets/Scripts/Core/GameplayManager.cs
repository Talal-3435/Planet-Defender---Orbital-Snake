using System;
using TMPro;
using UnityEngine;

namespace Core
{
    public class GameplayManager : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;

        private int _score;

        private void Start()
        {
            UpdateScore(0);
        }

        public void UpdateScore(int score)
        {
            _score += score;
            scoreText.text = $"Score: {_score}";
        }
    }
}