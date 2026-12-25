using System;
using UnityEngine;

namespace CorruptState.Economy
{
    [Serializable]
    public sealed class BankAccount
    {
        [SerializeField] private string accountId;
        [SerializeField] private long balance;
        public string AccountId => accountId;
        public long Balance => balance;

        public BankAccount(string id)
        {
            accountId = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N") : id;
            balance = 0;
        }

        public bool Deposit(Wallet wallet, long amount)
        {
            if (wallet == null || amount <= 0 || !wallet.TrySpend(amount)) return false;
            balance = amount > long.MaxValue - balance ? long.MaxValue : balance + amount;
            return true;
        }

        public bool Withdraw(Wallet wallet, long amount)
        {
            if (wallet == null || amount <= 0 || amount > balance) return false;
            balance -= amount;
            wallet.Credit(amount);
            return true;
        }
    }
}