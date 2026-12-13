using UnityEngine;
using UnityEngine.UI;

namespace TraverseLight
{
    /// <summary>
    /// Simple on-screen status and win/lose restart UI.
    /// </summary>
    public class HudController : MonoBehaviour
    {
        Text _statusText;
        GameObject _resultPanel;
        Text _resultText;
        GameManager _game;

        public void Initialize(GameManager game)
        {
            _game = game;
            BuildUi();
        }

        void BuildUi()
        {
            var canvasGo = new GameObject("HUD_Canvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasGo.AddComponent<GraphicRaycaster>();

            if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            _statusText = CreateText(canvasGo.transform, "Status", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -36f), 28, TextAnchor.UpperCenter);
            _statusText.text = "Hold and drag to shine the light";

            _resultPanel = new GameObject("ResultPanel");
            _resultPanel.transform.SetParent(canvasGo.transform, false);
            var panelRect = _resultPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = Vector2.zero;
            panelRect.anchorMax = Vector2.one;
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            var panelImage = _resultPanel.AddComponent<Image>();
            panelImage.color = new Color(0f, 0f, 0f, 0.55f);

            _resultText = CreateText(_resultPanel.transform, "Result", new Vector2(0.5f, 0.58f), new Vector2(0.5f, 0.58f),
                Vector2.zero, 48, TextAnchor.MiddleCenter);

            var buttonGo = new GameObject("RestartButton");
            buttonGo.transform.SetParent(_resultPanel.transform, false);
            var buttonRect = buttonGo.AddComponent<RectTransform>();
            buttonRect.anchorMin = new Vector2(0.5f, 0.42f);
            buttonRect.anchorMax = new Vector2(0.5f, 0.42f);
            buttonRect.sizeDelta = new Vector2(240f, 64f);
            var buttonImage = buttonGo.AddComponent<Image>();
            buttonImage.color = new Color(0.95f, 0.8f, 0.25f, 1f);
            var button = buttonGo.AddComponent<Button>();
            button.targetGraphic = buttonImage;
            button.onClick.AddListener(() => _game.Restart());

            var buttonLabel = CreateText(buttonGo.transform, "RestartLabel", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                Vector2.zero, 30, TextAnchor.MiddleCenter);
            buttonLabel.text = "Restart";
            buttonLabel.color = new Color(0.12f, 0.12f, 0.12f, 1f);
            var labelRect = buttonLabel.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            _resultPanel.SetActive(false);
        }

        public void ShowPlaying(int remaining)
        {
            if (_resultPanel != null)
            {
                _resultPanel.SetActive(false);
            }

            _statusText.text = $"Enemies left: {remaining}   |   Hold & drag to aim light";
        }

        public void ShowResult(bool won)
        {
            _resultPanel.SetActive(true);
            _resultText.text = won ? "Wave cleared — you win!" : "An enemy reached the end — you lose";
            _statusText.text = won ? "Win" : "Lose";
        }

        static Text CreateText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos,
            int fontSize, TextAnchor alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = new Vector2(900f, 80f);
            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (text.font == null)
            {
                text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
