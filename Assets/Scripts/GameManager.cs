using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TraverseLight
{
    public enum GameState
    {
        Playing,
        Won,
        Lost
    }

    /// <summary>
    /// Owns the wave, win/lose rules, and restart.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public int WaveSize = 8;
        public float SpawnInterval = 1.1f;
        public float EnemyHealth = 30f;
        public float EnemySpeed = 1.55f;

        public GameState State { get; private set; } = GameState.Playing;
        public bool IsPlaying => State == GameState.Playing;
        public IReadOnlyList<Enemy> ActiveEnemies => _activeEnemies;
        public int EnemiesRemaining => Mathf.Max(0, WaveSize - _defeated);
        public int EnemiesAlive => _activeEnemies.Count;

        readonly List<Enemy> _activeEnemies = new List<Enemy>();
        EnemyPath _path;
        HudController _hud;
        Sprite _enemySprite;
        int _spawned;
        int _defeated;
        float _spawnTimer;
        bool _leakHappened;

        public void Initialize(EnemyPath path, HudController hud)
        {
            _path = path;
            _hud = hud;
            _enemySprite = PlaceholderVisuals.CreateCircle(new Color(0.85f, 0.25f, 0.3f), 64);
            State = GameState.Playing;
            _spawnTimer = 0.35f;
            _hud.ShowPlaying(EnemiesRemaining);
        }

        void Update()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            SpawnTick();
            _hud.ShowPlaying(EnemiesRemaining);
            CleanupDestroyed();
            TryWin();
        }

        void SpawnTick()
        {
            if (_spawned >= WaveSize)
            {
                return;
            }

            _spawnTimer -= Time.deltaTime;
            if (_spawnTimer > 0f)
            {
                return;
            }

            _spawnTimer = SpawnInterval;
            SpawnEnemy();
        }

        void SpawnEnemy()
        {
            var go = new GameObject($"Enemy_{_spawned + 1}");
            var enemy = go.AddComponent<Enemy>();
            enemy.Initialize(_path, EnemyHealth, EnemySpeed, _enemySprite, new Color(0.85f, 0.25f, 0.3f));
            enemy.Died += OnEnemyDied;
            enemy.ReachedEnd += OnEnemyReachedEnd;
            _activeEnemies.Add(enemy);
            _spawned++;
        }

        void OnEnemyDied(Enemy enemy)
        {
            enemy.Died -= OnEnemyDied;
            enemy.ReachedEnd -= OnEnemyReachedEnd;
            _activeEnemies.Remove(enemy);
            _defeated++;
        }

        void OnEnemyReachedEnd(Enemy enemy)
        {
            enemy.Died -= OnEnemyDied;
            enemy.ReachedEnd -= OnEnemyReachedEnd;
            _activeEnemies.Remove(enemy);
            _leakHappened = true;
            Lose();
        }

        void CleanupDestroyed()
        {
            for (int i = _activeEnemies.Count - 1; i >= 0; i--)
            {
                if (_activeEnemies[i] == null)
                {
                    _activeEnemies.RemoveAt(i);
                }
            }
        }

        void TryWin()
        {
            if (_leakHappened)
            {
                return;
            }

            if (_spawned >= WaveSize && _activeEnemies.Count == 0 && _defeated >= WaveSize)
            {
                State = GameState.Won;
                _hud.ShowResult(won: true);
            }
        }

        void Lose()
        {
            if (State != GameState.Playing)
            {
                return;
            }

            State = GameState.Lost;
            _hud.ShowResult(won: false);
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
