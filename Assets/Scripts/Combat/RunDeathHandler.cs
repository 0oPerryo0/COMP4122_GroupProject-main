using UnityEngine;

namespace COMP4122.Combat
{
    /// <summary>
    /// Freezes the run when the player dies. Time-based gameplay stops (player, enemies,
    /// projectiles, coins), while the HUD keeps the last snapshot on screen. The run-flow
    /// layer can restore Time.timeScale when it starts a new run.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RunDeathHandler : MonoBehaviour
    {
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private PlayerController playerController;

        private void Awake()
        {
            if (playerHealth != null)
            {
                playerHealth.Died += HandleDied;
            }
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.Died -= HandleDied;
            }
        }

        private void HandleDied()
        {
            if (playerController != null)
            {
                playerController.InputEnabled = false;
            }

            Time.timeScale = 0f;
        }
    }
}
