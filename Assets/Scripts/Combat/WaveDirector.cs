using System;
using UnityEngine;

namespace COMP4122.Combat
{
    /// <summary>
    /// Runs the timed combat phase: each level is a sequence of waves of a fixed
    /// duration. Enemies are taken from a pool and dropped coins are pooled too, so
    /// nothing is instantiated or destroyed during play.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WaveDirector : MonoBehaviour
    {
        [Header("Run structure")]
        [SerializeField, Min(1)] private int totalWaves = 3;
        [SerializeField, Min(5f)] private float waveDuration = 60f;
        [SerializeField, Min(0f)] private float restBetweenWaves = 4f;

        [Header("Enemies")]
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField, Min(1)] private int enemyPrewarm = 240;
        [SerializeField, Min(1)] private int enemyCapacity = 300;
        [SerializeField, Min(1)] private int baseMaxAlive = 90;
        [SerializeField, Min(0)] private int maxAliveIncreasePerWave = 40;
        [SerializeField, Min(0.02f)] private float baseSpawnInterval = 0.38f;
        [SerializeField, Min(0.01f)] private float spawnIntervalDecreasePerWave = 0.05f;
        [SerializeField] private EnemyStats[] enemyTypes;
        [SerializeField, Min(0f)] private float spawnMargin = 1.5f;
        [SerializeField] private Vector2 playfieldHalfExtents = new Vector2(9.6f, 5.4f);

        [Header("Coins")]
        [SerializeField] private Coin coinPrefab;
        [SerializeField, Min(1)] private int coinPrewarm = 200;
        [SerializeField, Min(1)] private int coinCapacity = 400;

        [Header("References")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private CoinWallet wallet;

        /// <summary>Raised with (currentWave, totalWaves) whenever a wave starts.</summary>
        public event Action<int, int> WaveChanged;

        public int CurrentWave { get; private set; } = 1;

        public int TotalWaves => totalWaves;

        public bool RunComplete { get; private set; }

        private ComponentPool<Enemy> enemies;
        private ComponentPool<Coin> coins;
        private Transform playerTransform;
        private float waveTimer;
        private float spawnTimer;
        private float restTimer;
        private bool waveActive;

        private void Awake()
        {
            if (enemyPrefab == null || coinPrefab == null)
            {
                Debug.LogError("WaveDirector requires enemy and coin prefabs.", this);
                enabled = false;
                return;
            }

            if (playerHealth == null)
            {
                playerHealth = FindObjectOfType<PlayerHealth>();
            }

            if (wallet == null)
            {
                wallet = FindObjectOfType<CoinWallet>();
            }

            playerTransform = playerHealth != null ? playerHealth.transform : null;

            GameObject enemyContainer = new GameObject("Enemies");
            enemies = new ComponentPool<Enemy>(enemyPrefab, enemyContainer.transform, enemyPrewarm, enemyCapacity);

            GameObject coinContainer = new GameObject("Coins");
            coins = new ComponentPool<Coin>(coinPrefab, coinContainer.transform, coinPrewarm, coinCapacity);
        }

        private void Start()
        {
            BeginWave(1);
        }

        private void Update()
        {
            if (RunComplete || !enabled)
            {
                return;
            }

            if (!waveActive)
            {
                restTimer -= Time.deltaTime;
                if (restTimer <= 0f)
                {
                    BeginWave(CurrentWave + 1);
                }

                return;
            }

            waveTimer -= Time.deltaTime;
            spawnTimer -= Time.deltaTime;

            int maxAlive = Mathf.Min(enemyCapacity, baseMaxAlive + ((CurrentWave - 1) * maxAliveIncreasePerWave));
            if (spawnTimer <= 0f && Enemy.Active.Count < maxAlive)
            {
                spawnTimer = CurrentSpawnInterval();
                SpawnEnemy();
            }

            if (waveTimer <= 0f)
            {
                EndWave();
            }
        }

        private float CurrentSpawnInterval()
        {
            float interval = baseSpawnInterval - ((CurrentWave - 1) * spawnIntervalDecreasePerWave);
            return Mathf.Max(0.05f, interval);
        }

        private void BeginWave(int wave)
        {
            CurrentWave = Mathf.Clamp(wave, 1, totalWaves);
            waveActive = true;
            waveTimer = waveDuration;
            spawnTimer = 0f;
            WaveChanged?.Invoke(CurrentWave, totalWaves);
        }

        private void EndWave()
        {
            waveActive = false;

            if (CurrentWave >= totalWaves)
            {
                RunComplete = true;
                Debug.Log($"[WaveDirector] Run complete: {totalWaves} waves cleared.");
                return;
            }

            restTimer = restBetweenWaves;
        }

        private void SpawnEnemy()
        {
            Enemy enemy = enemies.Get();
            if (enemy == null)
            {
                return;
            }

            enemy.Died += HandleEnemyDied;
            enemy.Spawn(RandomEdgePosition(), PickEnemyType(), playerTransform, playerHealth);
        }

        private EnemyStats PickEnemyType()
        {
            if (enemyTypes == null || enemyTypes.Length == 0)
            {
                return null;
            }

            float totalWeight = 0f;
            for (int i = 0; i < enemyTypes.Length; i++)
            {
                EnemyStats stats = enemyTypes[i];
                if (stats != null && stats.minWave <= CurrentWave)
                {
                    totalWeight += stats.spawnWeight;
                }
            }

            if (totalWeight <= 0f)
            {
                return null;
            }

            float roll = UnityEngine.Random.value * totalWeight;
            for (int i = 0; i < enemyTypes.Length; i++)
            {
                EnemyStats stats = enemyTypes[i];
                if (stats == null || stats.minWave > CurrentWave)
                {
                    continue;
                }

                roll -= stats.spawnWeight;
                if (roll <= 0f)
                {
                    return stats;
                }
            }

            return null;
        }

        private Vector2 RandomEdgePosition()
        {
            float halfX = playfieldHalfExtents.x + spawnMargin;
            float halfY = playfieldHalfExtents.y + spawnMargin;

            switch (UnityEngine.Random.Range(0, 4))
            {
                case 0:
                    return new Vector2(UnityEngine.Random.Range(-halfX, halfX), halfY);
                case 1:
                    return new Vector2(UnityEngine.Random.Range(-halfX, halfX), -halfY);
                case 2:
                    return new Vector2(-halfX, UnityEngine.Random.Range(-halfY, halfY));
                default:
                    return new Vector2(halfX, UnityEngine.Random.Range(-halfY, halfY));
            }
        }

        private void HandleEnemyDied(Enemy enemy)
        {
            if (enemy == null)
            {
                return;
            }

            enemy.Died -= HandleEnemyDied;

            if (coinPrefab != null && wallet != null)
            {
                Coin coin = coins.Get();
                if (coin != null)
                {
                    coin.Bind(coins.Release);
                    coin.Spawn(enemy.transform.position, playerTransform, wallet, enemy.Stats.coinReward);
                }
            }

            enemies.Release(enemy);
        }
    }
}
