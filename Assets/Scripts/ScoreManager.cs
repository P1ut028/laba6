using UnityEngine;

namespace GravityHook
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }
        private const string BestKey = "GH_BestScore";

        private int _distance;
        private int _coins;

        public int Score => _distance + _coins;
        public int Best { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            Best = PlayerPrefs.GetInt(BestKey, 0);
        }

        public void ResetScore()
        {
            _distance = 0;
            _coins = 0;
        }

        public void ReportDistance(float worldX)
        {
            int d = Mathf.Max(0, Mathf.FloorToInt(worldX));
            if (d > _distance) _distance = d;
        }

        public void AddScore(int amount)
        {
            if (amount > 0) _coins += amount;
        }

        public void CommitBest()
        {
            if (Score > Best)
            {
                Best = Score;
                PlayerPrefs.SetInt(BestKey, Best);
                PlayerPrefs.Save();
            }
        }

        public static int LoadBest() => PlayerPrefs.GetInt(BestKey, 0);
    }
}
