using System;

namespace Content.Features.PlayerStatsModule.Scripts
{
    public class PlayerCurrencyModel
    {
        public int Coins { get; private set; }
        public event Action<int> OnCoinsChanged;

        public void AddCoins(int value)
        {
            Coins += value;
            OnCoinsChanged?.Invoke(Coins);
        }

        public void SpendCoins(int value)
        {
            Coins = Math.Max(0, Coins - value);
            OnCoinsChanged?.Invoke(Coins);
        }
    }
}