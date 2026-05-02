using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cs_Hw10
{
    public record Item(string Name, int Volume);
    public class Backpack
    {
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Fabric { get; set; }
        public double Weight { get; set; }
        public int Capacity { get; set; }

        private int currentVolume = 0;

        public delegate void AddHandler(Item item);
        public event AddHandler OnAdd;

        public Backpack(int capacity)
        {
            Capacity = capacity;
        }

        public void Add(Item item)
        {
            if (currentVolume + item.Volume > Capacity)
                throw new Exception("Backpack overflow");

            currentVolume += item.Volume;

            OnAdd?.Invoke(item);
        }
    }
}
