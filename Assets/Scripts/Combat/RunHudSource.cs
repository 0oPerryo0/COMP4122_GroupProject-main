using System;
using COMP4122.UI.Contracts;
using UnityEngine;

namespace COMP4122.Combat
{
    /// <summary>
    /// The single <see cref="IRunHudEventSource"/> for the run. It aggregates the health,
    /// wallet and wave state and publishes a complete snapshot whenever any of them changes.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RunHudSource : MonoBehaviour, IRunHudEventSource
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private CoinWallet wallet;
        [SerializeField] private WaveDirector waveDirector;

        public event Action<HudSnapshot> HudChanged;

        private void OnEnable()
        {
            if (playerHealth != null)
            {
                playerHealth.HealthChanged += OnHealthChanged;
            }

            if (wallet != null)
            {
                wallet.Changed += OnWalletChanged;
            }

            if (waveDirector != null)
            {
                waveDirector.WaveChanged += OnWaveChanged;
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.HealthChanged -= OnHealthChanged;
            }

            if (wallet != null)
            {
                wallet.Changed -= OnWalletChanged;
            }

            if (waveDirector != null)
            {
                waveDirector.WaveChanged -= OnWaveChanged;
            }
        }

        private void Start()
        {
            Publish();
        }

        private void OnHealthChanged(float current, float maximum)
        {
            Publish();
        }

        private void OnWalletChanged(int coins)
        {
            Publish();
        }

        private void OnWaveChanged(int current, int total)
        {
            Publish();
        }

        private void Publish()
        {
            HudChanged?.Invoke(new HudSnapshot(
                playerHealth != null ? playerHealth.CurrentHealth : 0f,
                playerHealth != null ? playerHealth.MaximumHealth : 0f,
                wallet != null ? wallet.Coins : 0,
                waveDirector != null ? waveDirector.CurrentWave : 1,
                waveDirector != null ? waveDirector.TotalWaves : 1));
        }
    }
}
