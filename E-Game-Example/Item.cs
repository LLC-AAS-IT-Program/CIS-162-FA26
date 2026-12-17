using System;
using System.Collections.Generic;
using System.Text;

namespace Game
{
    public class Item
    {
        public string Name { get; private set; }
        public string Description { get; private set; }

        public Item(string name, string description)
        {
            Name = string.IsNullOrWhiteSpace(name)
                ? "Unnamed Item"
                : name.Trim();
            Description = string.IsNullOrWhiteSpace(description)
                ? "There is no description for this item."
                : description.Trim();
        }
    }
}
