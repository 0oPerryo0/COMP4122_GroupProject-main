using System;
using UnityEngine;

namespace COMP4122.Combat
{
    /// <summary>
    /// Run currency. Combat adds coins from drops; the shop layer spends them.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CoinWallet : MonoBehaviour
    {
        [SerializeField, Min(0)] private int startingCoins;

        /// <summary>Raised with the new total whenever coins change.</summary>
        public event Action<int> Changed;

        public int Coins { get; private set; }

        private void Awake()
        {
            Coins = Mathf.Max(0, startingCoins);
        }

        public void Add(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            Coins += amount;
            Changed?.Invoke(Coins);
        }

        /// <summary>Spends coins if the wallet can cover the price.</summary>
        public bool TrySpend(int amount)
        {
            if (amount <= 0 || Coins < amount)
            {
                return false;
            }

            Coins -= amount;
            Changed?.Invoke(Coins);
            return true;
        }
    }
}
