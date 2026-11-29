using Content.Features.DamageablesModule.Scripts;
using UnityEngine;
using Zenject;

namespace Content.Features.PlayerStatsModule.Scripts
{
    [RequireComponent(typeof(MonoDamageable))]
    public class PlayerDamageSyncAdapter : MonoBehaviour
    {
        [SerializeField] 
        private MonoDamageable _damageable;
        
        private PlayerHealthModel _healthModel;

        [Inject]
        public void InjectDependencies(PlayerHealthModel healthModel) =>
            _healthModel = healthModel;

        private void Awake()
        {
            _damageable.SetHealth(_healthModel.Health);

            _healthModel.OnHealthChanged += OnHealthChanged;
            _damageable.OnDamaged += OnDamaged;
        }

        private void OnDestroy()
        {
            _healthModel.OnHealthChanged -= OnHealthChanged;
            _damageable.OnDamaged -= OnDamaged;
        }

        private void OnHealthChanged(float current, float max) =>
            _damageable.SetHealth(current);

        private void OnDamaged(float damage) =>
            _healthModel.Damage(damage);

        private void OnValidate()
        {
            if (_damageable == null)
                _damageable = GetComponent<MonoDamageable>();
        }
    }
}