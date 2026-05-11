using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace pr3.Models
{
    /// <summary>
    /// Модель элемента корзины
    /// </summary>
    public class CartItem
    {
        public int ItemId { get; set; }          // ID блюда
        public string Name { get; set; }          // Название блюда
        public decimal Price { get; set; }        // Цена за единицу
        public int Quantity { get; set; }         // Количество
        public decimal Total => Price * Quantity; // Общая сумма (вычисляемое поле)
    }

    /// <summary>
    /// Модель корзины заказов
    /// </summary>
    public class OrderCart
    {
        public List<CartItem> Items { get; set; } = new List<CartItem>();

        /// <summary>
        /// Общая сумма корзины
        /// </summary>
        public decimal TotalAmount
        {
            get
            {
                decimal total = 0;
                foreach (var item in Items)
                {
                    total += item.Total;
                }
                return total;
            }
        }

        /// <summary>
        /// Количество позиций в корзине
        /// </summary>
        public int ItemCount
        {
            get
            {
                int count = 0;
                foreach (var item in Items)
                {
                    count += item.Quantity;
                }
                return count;
            }
        }

        /// <summary>
        /// Добавить блюдо в корзину
        /// </summary>
        public void AddItem(int itemId, string name, decimal price, int quantity = 1)
        {
            // Проверяем, есть ли уже такое блюдо в корзине
            var existingItem = Items.Find(i => i.ItemId == itemId);

            if (existingItem != null)
            {
                // Если есть - увеличиваем количество
                existingItem.Quantity += quantity;
            }
            else
            {
                // Если нет - добавляем новое
                Items.Add(new CartItem
                {
                    ItemId = itemId,
                    Name = name,
                    Price = price,
                    Quantity = quantity
                });
            }
        }

        /// <summary>
        /// Удалить блюдо из корзины
        /// </summary>
        public void RemoveItem(int itemId)
        {
            Items.RemoveAll(i => i.ItemId == itemId);
        }

        /// <summary>
        /// Обновить количество блюда в корзине
        /// </summary>
        public void UpdateQuantity(int itemId, int quantity)
        {
            var item = Items.Find(i => i.ItemId == itemId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    RemoveItem(itemId);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }
        }

        /// <summary>
        /// Очистить корзину
        /// </summary>
        public void Clear()
        {
            Items.Clear();
        }
    }
}