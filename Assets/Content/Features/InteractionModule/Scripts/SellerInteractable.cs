using Content.Features.AIModule.Scripts.Entity;
using Content.Features.AIModule.Scripts.Entity.EntityBehaviours;
using Content.Features.ShopModule.Scripts;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Content.Features.InteractionModule
{
    [RequireComponent(typeof(PotionShop))]
    public class SellerInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] 
        private PotionShop _trader;
        private IEntityBehaviourFactory _entityBehaviourFactory;

        [Inject]
        public void InjectDependencies(IEntityBehaviourFactory entityBehaviourFactory) =>
            _entityBehaviourFactory = entityBehaviourFactory;

        public void Interact(IEntity entity)
        {
            BuyItemsEntityBehaviour buyItemsEntityBehaviour =
                _entityBehaviourFactory.GetEntityBehaviour<BuyItemsEntityBehaviour>();
            buyItemsEntityBehaviour.SetSeller(_trader);
            entity.SetBehaviour(buyItemsEntityBehaviour);
        }
    }
}