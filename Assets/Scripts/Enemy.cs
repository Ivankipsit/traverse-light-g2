using System;
using UnityEngine;

namespace TraverseLight
{
    /// <summary>
    /// Path-following enemy with health and lit visual feedback.
    /// </summary>
    public class Enemy : MonoBehaviour
    {
        public float MaxHealth = 30f;
        public float MoveSpeed = 1.6f;

        public float CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0f;

        public event Action<Enemy> Died;
        public event Action<Enemy> ReachedEnd;

        EnemyPath _path;
        int _waypointIndex;
        SpriteRenderer _renderer;
        Color _baseColor;
        Color _litColor;
        bool _isLit;

        public void Initialize(EnemyPath path, float maxHealth, float moveSpeed, Sprite sprite, Color baseColor)
        {
            _path = path;
            MaxHealth = maxHealth;
            MoveSpeed = moveSpeed;
            CurrentHealth = maxHealth;
            _waypointIndex = 0;
            _baseColor = baseColor;
            _litColor = Color.Lerp(baseColor, Color.yellow, 0.75f);

            _renderer = gameObject.GetComponent<SpriteRenderer>();
            if (_renderer == null)
            {
                _renderer = gameObject.AddComponent<SpriteRenderer>();
            }

            _renderer.sprite = sprite;
            _renderer.color = _baseColor;
            _renderer.sortingOrder = 10;

            transform.position = path.GetWaypoint(0);
            gameObject.tag = "Enemy";
        }

        public void SetLit(bool lit)
        {
            if (!IsAlive)
            {
                return;
            }

            _isLit = lit;
            _renderer.color = lit ? _litColor : _baseColor;
            transform.localScale = lit ? Vector3.one * 1.15f : Vector3.one;
        }

        public void TakeDamage(float amount)
        {
            if (!IsAlive || amount <= 0f)
            {
                return;
            }

            CurrentHealth -= amount;
            if (CurrentHealth <= 0f)
            {
                CurrentHealth = 0f;
                Died?.Invoke(this);
                Destroy(gameObject);
            }
        }

        void Update()
        {
            if (!IsAlive || _path == null || _path.Waypoints.Length == 0)
            {
                return;
            }

            Vector3 target = _path.GetWaypoint(_waypointIndex);
            transform.position = Vector3.MoveTowards(transform.position, target, MoveSpeed * Time.deltaTime);

            if ((transform.position - target).sqrMagnitude > 0.0001f)
            {
                return;
            }

            if (_path.IsLast(_waypointIndex))
            {
                ReachedEnd?.Invoke(this);
                Destroy(gameObject);
                return;
            }

            _waypointIndex++;
        }
    }
}
