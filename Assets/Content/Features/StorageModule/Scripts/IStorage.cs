using System;
using System.Collections.Generic;

namespace Content.Features.StorageModule.Scripts
{
    public interface IStorage
    {
        public List<Item> GetAllItems();

        public void AddItem(Item item);
        public void AddItems(List<Item> items);

        public void RemoveItem(Item item);
        public void RemoveItems(List<Item> items);

        public void RemoveAllItems();

        public float MaxWeight { get; }
        public float CurrentWeight { get; }
        public bool CanAdd(Item item);

        public event Action<Item> OnItemAdded;
        public event Action<Item> OnItemRemoved;
    }
}