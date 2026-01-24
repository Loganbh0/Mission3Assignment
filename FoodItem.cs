using System;
using System.Collections.Generic;
using System.Text;

namespace Mission3Assignment
{
    internal class FoodItem
    {
        public string itemName { get; set; }
        public string itemCategory { get; set; }
        public int itemQuantity { get; set; }
        public string expirationDate { get; set; }
        public FoodItem(string itemName, string itemCategory, int itemQuantity, string expirationDate)
        {
            this.itemName = itemName;
            this.itemCategory = itemCategory;
            this.itemQuantity = itemQuantity;
            this.expirationDate = expirationDate;
        }
    }
}
