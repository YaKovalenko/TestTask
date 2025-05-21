using System.Collections.Generic;
using System.Linq;
using Content.Features.StorageModule.Scripts;
using UnityEngine;

namespace Content.Features.ShopModule.Scripts
{
    public class Trader : MonoBehaviour
    {
        public int SellAllItemsFromStorage(IStorage storage)
        {
            int sumOfMoney = 0;

            var items = storage.GetAllItems();

            foreach (int price in items.Select(item => item.Price))
                sumOfMoney += price;

            storage.RemoveItems(items);

            Debug.Log("Recieved " + sumOfMoney);
            return sumOfMoney;
        }
        
        public int SellWithoutPotionsFromStorage(IStorage storage)
        {
            int sumOfMoney = 0;

            var items = storage.GetAllItems().FindAll(x=>x.ItemType != ItemType.Potion);

            foreach (int price in items.Select(item => item.Price))
                sumOfMoney += price;

            storage.RemoveItems(items);

            Debug.Log("Recieved " + sumOfMoney);
            return sumOfMoney;
        }

        public int SellItemFromStorage(Item item, IStorage storage)
        {
            storage.RemoveItem(item);

            return item.Price;
        }

        public int SellItemsFromStorage(List<Item> items, IStorage storage)
        {
            storage.RemoveItems(items);

            int sumOfMoney = 0;
            foreach (int price in items.Select(item => item.Price))
                sumOfMoney += price;

            return sumOfMoney;
        }
    }
}