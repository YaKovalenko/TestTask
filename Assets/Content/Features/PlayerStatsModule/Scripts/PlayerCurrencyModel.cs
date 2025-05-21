using System;

namespace Content.Features.PlayerStatsModule.Scripts
{
    public class PlayerCurrencyModel
    {
        private int _coinsCurrency;
        public int CoinsCurrency => _coinsCurrency;
        public event Action<int> OnCoinsChanged;

        public void AddCoins(int value)
        {
            _coinsCurrency += value;
            OnCoinsChanged?.Invoke(_coinsCurrency);
        }

        public void SpendCoins(int value)
        {
            _coinsCurrency = Math.Max(0, _coinsCurrency - value);
            OnCoinsChanged?.Invoke(_coinsCurrency);
        }
    }
}