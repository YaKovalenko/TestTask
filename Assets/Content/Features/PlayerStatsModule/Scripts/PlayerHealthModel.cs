using System;

namespace Content.Features.PlayerStatsModule.Scripts
{
    public class PlayerHealthModel
    {
        private float _health;
        private float _maxHealth;
        
        public float Health => _health;
        public float MaxHealth => _maxHealth;

        public event Action<float, float> OnHealthChanged;

        public PlayerHealthModel(float maxHealth)
        {
            _maxHealth = maxHealth;
            _health = maxHealth;
        }

        public void Damage(float value)
        {
            _health = Math.Max(0, _health - value);
            OnHealthChanged?.Invoke(_health, _maxHealth);
        }

        public void Heal(float value)
        {
            _health = Math.Min(_maxHealth, _health + value);
            OnHealthChanged?.Invoke(_health, _maxHealth);
        }
    }
}