using UnityEngine;

namespace TraverseLight
{
    /// <summary>
    /// Drag to aim a cone of light. Hold pointer/finger to keep it on.
    /// Enemies inside the active cone take damage and show lit feedback.
    /// </summary>
    public class PlayerLight : MonoBehaviour
    {
        public float Range = 7.5f;
        public float HalfAngleDegrees = 22f;
        public float DamagePerSecond = 18f;

        bool _isOn;
        Vector2 _aimDirection = Vector2.up;
        MeshFilter _meshFilter;
        MeshRenderer _meshRenderer;
        GameManager _game;

        public void Initialize(GameManager game, Vector3 origin)
        {
            _game = game;
            transform.position = origin;
            BuildVisual();
            SetActiveVisual(false);

            var lamp = new GameObject("Lamp");
            lamp.transform.SetParent(transform, false);
            var sr = lamp.AddComponent<SpriteRenderer>();
            sr.sprite = PlaceholderVisuals.CreateCircle(new Color(1f, 0.92f, 0.45f), 48);
            sr.sortingOrder = 20;
            lamp.transform.localScale = Vector3.one * 0.55f;
        }

        void BuildVisual()
        {
            var visual = new GameObject("Cone");
            visual.transform.SetParent(transform, false);
            _meshFilter = visual.AddComponent<MeshFilter>();
            _meshRenderer = visual.AddComponent<MeshRenderer>();
            _meshRenderer.material = new Material(Shader.Find("Sprites/Default"));
            _meshRenderer.sortingOrder = 5;
            _meshFilter.mesh = BuildConeMesh();
        }

        Mesh BuildConeMesh()
        {
            const int segments = 16;
            var mesh = new Mesh { name = "LightCone" };
            var vertices = new Vector3[segments + 2];
            var colors = new Color[segments + 2];
            var triangles = new int[segments * 3];

            vertices[0] = Vector3.zero;
            colors[0] = new Color(1f, 0.95f, 0.4f, 0.55f);

            float halfRad = HalfAngleDegrees * Mathf.Deg2Rad;
            for (int i = 0; i <= segments; i++)
            {
                float t = i / (float)segments;
                float angle = Mathf.Lerp(-halfRad, halfRad, t);
                vertices[i + 1] = new Vector3(Mathf.Sin(angle) * Range, Mathf.Cos(angle) * Range, 0f);
                colors[i + 1] = new Color(1f, 0.9f, 0.2f, 0.12f);
            }

            for (int i = 0; i < segments; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }

            mesh.vertices = vertices;
            mesh.colors = colors;
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            return mesh;
        }

        void Update()
        {
            if (_game == null || !_game.IsPlaying)
            {
                _isOn = false;
                SetActiveVisual(false);
                ClearLitState();
                return;
            }

            bool held = IsPointerHeld();
            if (held)
            {
                _aimDirection = GetAimDirection();
                _isOn = true;
            }
            else
            {
                _isOn = false;
            }

            float angle = Mathf.Atan2(_aimDirection.x, _aimDirection.y) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, -angle);
            SetActiveVisual(_isOn);

            ApplyLightToEnemies();
        }

        void ApplyLightToEnemies()
        {
            var enemies = _game.ActiveEnemies;
            // Walk backwards: damage can remove enemies from this list mid-loop.
            for (int i = enemies.Count - 1; i >= 0; i--)
            {
                Enemy enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive)
                {
                    continue;
                }

                bool lit = _isOn && IsInsideCone(enemy.transform.position);
                enemy.SetLit(lit);
                if (lit)
                {
                    enemy.TakeDamage(DamagePerSecond * Time.deltaTime);
                }
            }
        }

        void ClearLitState()
        {
            if (_game == null)
            {
                return;
            }

            var enemies = _game.ActiveEnemies;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i] != null)
                {
                    enemies[i].SetLit(false);
                }
            }
        }

        bool IsInsideCone(Vector3 worldPoint)
        {
            Vector2 toTarget = (Vector2)(worldPoint - transform.position);
            float distance = toTarget.magnitude;
            if (distance > Range || distance < 0.01f)
            {
                return false;
            }

            float angle = Vector2.Angle(_aimDirection, toTarget.normalized);
            return angle <= HalfAngleDegrees;
        }

        Vector2 GetAimDirection()
        {
            Vector3 screen = Input.mousePosition;
            if (Input.touchCount > 0)
            {
                screen = Input.GetTouch(0).position;
            }

            Vector3 world = Camera.main.ScreenToWorldPoint(screen);
            world.z = 0f;
            Vector2 dir = ((Vector2)world - (Vector2)transform.position);
            if (dir.sqrMagnitude < 0.0001f)
            {
                return _aimDirection;
            }

            return dir.normalized;
        }

        static bool IsPointerHeld()
        {
            if (Input.touchCount > 0)
            {
                var phase = Input.GetTouch(0).phase;
                return phase == TouchPhase.Began
                    || phase == TouchPhase.Moved
                    || phase == TouchPhase.Stationary;
            }

            return Input.GetMouseButton(0);
        }

        void SetActiveVisual(bool on)
        {
            if (_meshRenderer != null)
            {
                _meshRenderer.enabled = on;
            }
        }
    }
}
