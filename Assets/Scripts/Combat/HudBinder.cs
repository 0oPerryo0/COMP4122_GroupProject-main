using COMP4122.UI;
using UnityEngine;

namespace COMP4122.Combat
{
    /// <summary>
    /// Connects C's <see cref="HudPresenter"/> to A's <see cref="RunHudSource"/> in the scene.
    /// Replaces the preview harness for real data.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HudBinder : MonoBehaviour
    {
        [SerializeField] private HudPresenter presenter;

        private void Awake()
        {
            if (presenter == null)
            {
                presenter = GetComponentInChildren<HudPresenter>(true);
            }

            if (presenter == null)
            {
                Debug.LogError("HudBinder could not find a HudPresenter.", this);
                return;
            }

            RunHudSource source = FindObjectOfType<RunHudSource>();
            if (source == null)
            {
                Debug.LogError("HudBinder could not find a RunHudSource.", this);
                return;
            }

            presenter.Bind(source);
        }
    }
}
