using UnityEngine;
using UnityEngine.SceneManagement;

namespace GravityHook
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string gameScene = "Game";

        private void Start()
        {
            Time.timeScale = 1f;
            var font = UIBuilder.GetFont();
            UIBuilder.EnsureEventSystem();
            var canvas = UIBuilder.CreateCanvas("MenuCanvas");
            var root = canvas.transform;

            var bg = UIBuilder.Rect(root, "BG", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            UIBuilder.Panel(bg, new Color(0.06f, 0.07f, 0.12f, 1f));

            var title = UIBuilder.Rect(root, "Title", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 210), new Vector2(1300, 150));
            UIBuilder.Label(title, font, "GRAVITY HOOK", 96, TextAnchor.MiddleCenter, new Color(0.5f, 0.9f, 1f));

            var sub = UIBuilder.Rect(root, "Sub", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 115), new Vector2(1000, 50));
            UIBuilder.Label(sub, font, "one button  •  swing  •  survive", 32, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.6f));

            var best = UIBuilder.Rect(root, "Best", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 30), new Vector2(900, 55));
            UIBuilder.Label(best, font, $"BEST SCORE   {ScoreManager.LoadBest()}", 40, TextAnchor.MiddleCenter, Color.white);

            UIBuilder.TextButton(root, font, "PLAY", new Vector2(0, -70), new Vector2(360, 90),
                () => SceneManager.LoadScene(gameScene), new Color(0.2f, 0.7f, 0.5f));
            UIBuilder.TextButton(root, font, "QUIT", new Vector2(0, -180), new Vector2(360, 80),
                Quit, new Color(0.75f, 0.3f, 0.3f));
        }

        private void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
