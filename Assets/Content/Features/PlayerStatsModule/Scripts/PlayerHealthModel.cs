using System;

namespace Content.Features.PlayerStatsModule.Scripts
{
    public class PlayerHealthModel
    {
        public float CurrentHP { get; private set; }
        public float MaxHP { get; private set; }

        public event Action<float, float> OnHPChanged;

        public PlayerHealthModel(float maxHP)
        {
            MaxHP = maxHP;
            CurrentHP = maxHP;
        }

        public void Damage(float value)
        {
            CurrentHP = Math.Max(0, CurrentHP - value);
            OnHPChanged?.Invoke(CurrentHP, MaxHP);
        }

        public void Heal(float value)
        {
            CurrentHP = Math.Min(MaxHP, CurrentHP + value);
            OnHPChanged?.Invoke(CurrentHP, MaxHP);
        }
    }
}