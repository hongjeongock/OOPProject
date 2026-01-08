using System;
using System.Collections.Generic;
using System.Text;

namespace _20260107
{
    internal class Inventory
    {
       private List<Item> _items = new List<Item> ();
       public bool IsActive {  get; set; }

        public void Add(Item item)
        {
            if (_items.Count >= 10) return;

            _items.Add(item);
        }

        public void Remove(int index)
        {
            if(index < 0 || _items.Count <= index) return;

            _items.RemoveAt(index);
        }

        public void Use(int index)
        {
            _items[index].Use();
            Remove(index);
        }
        public void Render()
        {
            if(!IsActive) return;

            
        }

    }
}
