using UnityEngine;

namespace TraverseLight
{
    /// <summary>
    /// Builds the one MVP level at runtime: path, wave, player light, HUD.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        void Awake()
        {
            SetupCamera();
            CreateBackground();

            var pathGo = new GameObject("EnemyPath");
            var path = pathGo.AddComponent<EnemyPath>();
            path.Waypoints = new[]
            {
                new Vector3(-7.5f, 2.2f, 0f),
                new Vector3(-3.5f, 2.2f, 0f),
                new Vector3(-3.5f, -0.6f, 0f),
                new Vector3(1.5f, -0.6f, 0f),
                new Vector3(1.5f, 2.0f, 0f),
                new Vector3(7.2f, 2.0f, 0f)
            };
            path.DrawAsLine(new Color(0.35f, 0.45f, 0.55f, 0.9f), 0.12f);

            // Goal marker
            var goal = new GameObject("Goal");
            goal.transform.position = path.Waypoints[path.Waypoints.Length - 1];
            var goalSr = goal.AddComponent<SpriteRenderer>();
            goalSr.sprite = PlaceholderVisuals.CreateSquare(new Color(0.3f, 0.75f, 0.45f), 32);
            goalSr.sortingOrder = 2;
            goal.transform.localScale = new Vector3(0.7f, 0.7f, 1f);

            var root = new GameObject("GameRoot");
            var game = root.AddComponent<GameManager>();
            var hud = root.AddComponent<HudController>();
            hud.Initialize(game);
            game.Initialize(path, hud);

            var lightGo = new GameObject("PlayerLight");
            var light = lightGo.AddComponent<PlayerLight>();
            light.Initialize(game, new Vector3(0f, -4.2f, 0f));
        }

        static void SetupCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("Main Camera");
                cam = camGo.AddComponent<Camera>();
                cam.tag = "MainCamera";
                camGo.AddComponent<AudioListener>();
            }

            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.backgroundColor = new Color(0.09f, 0.11f, 0.15f, 1f);
            cam.clearFlags = CameraClearFlags.SolidColor;
        }

        static void CreateBackground()
        {
            var bg = new GameObject("Background");
            bg.transform.position = Vector3.zero;
            var sr = bg.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderVisuals.CreateSquare(new Color(0.12f, 0.15f, 0.2f), 16);
            sr.sortingOrder = -20;
            bg.transform.localScale = new Vector3(20f, 12f, 1f);
        }
    }

    /// <summary>
    /// Starts the MVP automatically when Play is pressed in any loaded scene.
    /// </summary>
    public static class AutoStart
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (Object.FindFirstObjectByType<GameBootstrap>() != null
                || Object.FindFirstObjectByType<GameManager>() != null)
            {
                return;
            }

            var go = new GameObject("Bootstrap");
            go.AddComponent<GameBootstrap>();
        }
    }
}
