using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SpaceShooter
{
    public class ScoreText : MonoBehaviour
    {
        [SerializeField] private Text m_Text;

        private int lastScoreText;

        private void Update()
        {
            int score = Player.Instance.Score;

            if ((lastScoreText != score))
            {
                m_Text.text = "score : " + score.ToString();
                lastScoreText = score;
            }
        }
    }
}

