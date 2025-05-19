using Content.Features.DamageablesModule.Scripts;
using UnityEngine;
using Zenject;

namespace Content.Features.StorageModule
{
    [RequireComponent(typeof(MonoDamageable))]
    public class PlayerDamageSyncAdapter: MonoBehaviour
    {
        private MonoDamageable _damageable;
        private PlayerHealthModel _healthModel;

        [Inject]
        public void InjectDependencies(PlayerHealthModel healthModel)
        {
            _healthModel = healthModel;
        }

        private void Awake()
        {
            _damageable = GetComponent<MonoDamageable>();
            _damageable.SetHealth(_healthModel.CurrentHP);

            _healthModel.OnHPChanged += OnHPChanged;
            _damageable.OnDamaged += OnDamaged;
        }

        private void OnDestroy()
        {
            if (_healthModel != null)
                _healthModel.OnHPChanged -= OnHPChanged;
            if (_damageable != null)
                _damageable.OnDamaged -= OnDamaged;
        }

        private void OnHPChanged(float current, float max)
        {
            _damageable.SetHealth(current);
        }

        private void OnDamaged()
        {
            _healthModel.Damage(_damageable.LastDamage);
        }
    }
}