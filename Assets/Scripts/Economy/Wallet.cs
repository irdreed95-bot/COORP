using System;
using UnityEngine;

namespace CorruptState.Economy
{
    public sealed class Wallet : MonoBehaviour
    {
        [SerializeField, Min(0)] private long cash = 10000;
        public long Cash => cash;
        public event Action<long> BalanceChanged;

        public bool TrySpend(long amount)
        {
            if (amount < 0 || amount > cash) return false;
            cash -= amount;
            BalanceChanged?.Invoke(cash);
            return true;
        }

        public void Credit(long amount)
        {
            if (amount <= 0) return;
            cash = amount > long.MaxValue - cash ? long.MaxValue : cash + amount;
            BalanceChanged?.Invoke(cash);
        }

        public void Restore(long amount)
        {
            cash = Math.Max(0, amount);
            BalanceChanged?.Invoke(cash);
        }
    }
}