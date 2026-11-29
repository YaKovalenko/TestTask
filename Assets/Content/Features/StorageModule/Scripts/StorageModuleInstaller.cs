using Content.Features.PlayerStatsModule.Scripts;
using Content.Global.Scripts.Generated;
using Core.AssetLoaderModule.Core.Scripts;
using Zenject;

namespace Content.Features.StorageModule.Scripts
{
    public class StorageModuleInstaller : Installer<StorageModuleInstaller>
    {
        public override void InstallBindings()
        {
            IAddressablesAssetLoaderService addressablesAssetLoaderService =
                Container.Resolve<IAddressablesAssetLoaderService>();
            
            Container.Bind<ItemsConfiguration>()
                .FromScriptableObject(
                    addressablesAssetLoaderService.LoadAsset<ItemsConfiguration>(Address.Configurations
                        .ItemsConfiguration_Default))
                .AsSingle();

            Container.Bind<IItemFactory>()
                .To<ItemFactory>()
                .AsSingle();

            Container.Bind<IStorageFactory>()
                .To<StorageFactory>()
                .AsSingle();

            Container.Bind<PlayerInventoryModel>()
                .AsSingle()
                .NonLazy();

            Container.Bind<PlayerHealthModel>().AsSingle().WithArguments(100f);
            Container.Bind<PlayerCurrencyModel>().AsSingle();
        }
    }
}