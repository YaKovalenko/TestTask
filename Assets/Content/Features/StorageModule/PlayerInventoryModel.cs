using Content.Features.StorageModule.Scripts;

namespace Content.Features.StorageModule
{
    public class PlayerInventoryModel
    {
        public IStorage Storage { get; }

        public PlayerInventoryModel(IStorageFactory storageFactory)
        {
            Storage = storageFactory.GetStorage();
        }
    }
}