using System;

namespace Bai_1
{
    public class Magazine
    {
        private readonly int _capacity;
        private int _ammo;

        public string Name { get; }
        public int Capacity => _capacity;
        public int Ammo => _ammo;

        public Magazine(string name, int capacity)
        {
            Name = name;
            _capacity = capacity;
            _ammo = capacity; // Khi tạo, băng đạn đầy
        }

        public void Shoot(int amount)
        {
            if (amount <= 0) return;

            _ammo -= amount;
            if (_ammo < 0)
            {
                _ammo = 0;
            }
        }

        public void Reload(int amount)
        {
            if (amount <= 0) return;

            _ammo += amount;
            if (_ammo > _capacity)
            {
                _ammo = _capacity;
            }
        }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            Magazine armor = new Magazine("Armor", 6);
            Magazine swift = new Magazine("Swift", 4);

            Console.WriteLine($"{armor.Name}: {armor.Ammo}/{armor.Capacity}");

            armor.Shoot(2);
            Console.WriteLine($"{armor.Name}: {armor.Ammo}/{armor.Capacity}");

            armor.Reload(5);
            Console.WriteLine($"{armor.Name}: {armor.Ammo}/{armor.Capacity}");

            armor.Shoot(10);
            Console.WriteLine($"{armor.Name}: {armor.Ammo}/{armor.Capacity}");

            armor.Reload(-1);
            Console.WriteLine($"{armor.Name}: {armor.Ammo}/{armor.Capacity}");

            Console.WriteLine($"{swift.Name}: {swift.Ammo}/{swift.Capacity}");
        }
    }
}