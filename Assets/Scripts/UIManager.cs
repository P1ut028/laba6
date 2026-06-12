using UnityEngine;
using UnityEngine.UI;

namespace GravityHook
{
    public class UIManager : MonoBehaviour
    {
        private Font _font;
        private Canvas _canvas;

        private Text _scoreText, _bestText, _hpText, _energyText, _goScore, _goBest;
        private Image _energyFill;
        private GameObject _pausePanel, _gameOverPanel;
        private PlayerController _player;

        private static readonly Color Accent = new Color(0.2f, 0.6f, 0.9f);

        private void Start()
        {
            _font = UIBuilder.GetFont();
            UIBuilder.EnsureEventSystem();
            _canvas = UIBuilder.CreateCanvas("HUDCanvas");

            BuildHud();
            BuildPausePanel();
            BuildGameOverPanel();

            var gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnStateChanged += HandleState;
                gm.OnLivesChanged += HandleLives;
                HandleState(gm.State);
                HandleLives(gm.Lives);
            }
        }

        private void OnDestroy()
        {
            var gm = GameManager.Instance;
            if (gm != null)
            {
                gm.OnStateChanged -= HandleState;
                gm.OnLivesChanged -= HandleLives;
            }
        }

        private void Update()
        {
            var sm = ScoreManager.Instance;
            if (sm != null)
            {
                if (_scoreText) _scoreText.text = $"SCORE  {sm.Score}";
                if (_bestText) _bestText.text = $"BEST  {sm.Best}";
            }

            if (_player == null) _player = FindObjectOfType<PlayerController>();
            if (_player != null)
            {
                float f = _player.Energy / _player.MaxEnergy;
                if (_energyFill) _energyFill.fillAmount = f;
                if (_energyText) _energyText.text = $"ENERGY  {Mathf.RoundToInt(f * 100)}%";
            }
        }

        private void HandleState(GameState s)
        {
            if (_pausePanel) _pausePanel.SetActive(s == GameState.Paused);
            if (_gameOverPanel) _gameOverPanel.SetActive(s == GameState.GameOver);

            if (s == GameState.GameOver)
            {
                var sm = ScoreManager.Instance;
                if (sm != null)
                {
                    if (_goScore) _goScore.text = $"SCORE  {sm.Score}";
                    if (_goBest) _goBest.text = $"BEST  {sm.Best}";
                }
            }
        }

        private void HandleLives(int lives)
        {
            if (_hpText == null) return;
            int max = GameManager.Instance != null ? GameManager.Instance.MaxLives : lives;
            var sb = new System.Text.StringBuilder("HP  ");
            for (int i = 0; i < max; i++) sb.Append(i < lives ? "● " : "○ ");
            _hpText.text = sb.ToString();
        }

        private void BuildHud()
        {
            var c = _canvas.transform;

            var srt = UIBuilder.Rect(c, "Score", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(30, -25), new Vector2(460, 50));
            _scoreText = UIBuilder.Label(srt, _font, "SCORE  0", 40, TextAnchor.UpperLeft, Color.white);

            var brt = UIBuilder.Rect(c, "Best", new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1),
                new Vector2(30, -78), new Vector2(460, 40));
            _bestText = UIBuilder.Label(brt, _font, "BEST  0", 28, TextAnchor.UpperLeft, new Color(1, 1, 1, 0.7f));

            var hrt = UIBuilder.Rect(c, "HP", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -25), new Vector2(520, 50));
            _hpText = UIBuilder.Label(hrt, _font, "HP", 36, TextAnchor.UpperCenter, new Color(1f, 0.5f, 0.55f));

            var ebg = UIBuilder.Rect(c, "EnergyBG", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1),
                new Vector2(0, -82), new Vector2(360, 26));
            UIBuilder.Panel(ebg, new Color(0, 0, 0, 0.4f));
            var efill = UIBuilder.Rect(ebg, "Fill", Vector2.zero, Vector2.one, new Vector2(0, 0.5f), Vector2.zero, Vector2.zero);
            _energyFill = UIBuilder.Panel(efill, new Color(0.4f, 0.9f, 1f, 0.9f));
            _energyFill.type = Image.Type.Filled;
            _energyFill.fillMethod = Image.FillMethod.Horizontal;
            _energyFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            _energyFill.fillAmount = 1f;
            var elab = UIBuilder.Rect(ebg, "EnergyLabel", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            _energyText = UIBuilder.Label(elab, _font, "ENERGY  100%", 18, TextAnchor.MiddleCenter, Color.white);

            var prt = UIBuilder.Rect(c, "PauseBtn", new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1),
                new Vector2(-25, -25), new Vector2(90, 60));
            var pimg = UIBuilder.Panel(prt, new Color(0.15f, 0.15f, 0.2f, 0.85f));
            var pbtn = prt.gameObject.AddComponent<Button>();
            pbtn.targetGraphic = pimg;
            var plab = UIBuilder.Rect(prt, "L", Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            UIBuilder.Label(plab, _font, "II", 34, TextAnchor.MiddleCenter, Color.white);
            pbtn.onClick.AddListener(() => GameManager.Instance?.PauseGame());

            var hint = UIBuilder.Rect(c, "Hint", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0),
                new Vector2(0, 35), new Vector2(1100, 40));
            UIBuilder.Label(hint, _font, "HOLD  Space / Mouse / Touch  to swing on anchors  —  release to fly",
                24, TextAnchor.LowerCenter, new Color(1, 1, 1, 0.55f));
        }

        private void BuildPausePanel()
        {
            var full = UIBuilder.Rect(_canvas.transform, "PausePanel", Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            _pausePanel = full.gameObject;
            UIBuilder.Panel(full, new Color(0, 0, 0, 0.6f));

            var title = UIBuilder.Rect(full, "T", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 180), new Vector2(600, 80));
            UIBuilder.Label(title, _font, "PAUSED", 60, TextAnchor.MiddleCenter, Color.white);

            UIBuilder.TextButton(full, _font, "Resume", new Vector2(0, 60), new Vector2(320, 70),
                () => GameManager.Instance?.ResumeGame(), new Color(0.2f, 0.7f, 0.5f));
            UIBuilder.TextButton(full, _font, "Restart", new Vector2(0, -30), new Vector2(320, 70),
                () => GameManager.Instance?.RestartGame(), Accent);
            UIBuilder.TextButton(full, _font, "Quit", new Vector2(0, -120), new Vector2(320, 70),
                () => GameManager.Instance?.GoToMenu(), new Color(0.75f, 0.3f, 0.3f));

            _pausePanel.SetActive(false);
        }

        private void BuildGameOverPanel()
        {
            var full = UIBuilder.Rect(_canvas.transform, "GameOverPanel", Vector2.zero, Vector2.one,
                new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            _gameOverPanel = full.gameObject;
            UIBuilder.Panel(full, new Color(0.05f, 0.02f, 0.08f, 0.85f));

            var title = UIBuilder.Rect(full, "T", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 210), new Vector2(800, 100));
            UIBuilder.Label(title, _font, "GAME OVER", 70, TextAnchor.MiddleCenter, new Color(1f, 0.4f, 0.4f));

            var s = UIBuilder.Rect(full, "S", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 110), new Vector2(600, 50));
            _goScore = UIBuilder.Label(s, _font, "SCORE  0", 44, TextAnchor.MiddleCenter, Color.white);

            var b = UIBuilder.Rect(full, "B", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0, 55), new Vector2(600, 40));
            _goBest = UIBuilder.Label(b, _font, "BEST  0", 32, TextAnchor.MiddleCenter, new Color(1, 1, 1, 0.8f));

            UIBuilder.TextButton(full, _font, "Restart", new Vector2(0, -40), new Vector2(340, 75),
                () => GameManager.Instance?.RestartGame(), new Color(0.2f, 0.7f, 0.5f));
            UIBuilder.TextButton(full, _font, "Quit", new Vector2(0, -135), new Vector2(340, 75),
                () => GameManager.Instance?.GoToMenu(), new Color(0.75f, 0.3f, 0.3f));

            _gameOverPanel.SetActive(false);
        }
    }
}
