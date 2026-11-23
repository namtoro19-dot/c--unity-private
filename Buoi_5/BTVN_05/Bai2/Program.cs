using System;
using System.Collections.Generic;

namespace Bai_2
{
    public interface IGetHit
    {
        void GetHit(int damage);
    }

    public class Tank : IGetHit
    {
        public string Name { get; }
        public int Hp { get; private set; }

        public Tank(string name, int hp)
        {
            Name = name;
            Hp = hp;
        }

        public void GetHit(int damage)
        {
            if (damage <= 0) return;
            Hp = Math.Max(0, Hp - damage);
        }
    }

    public class WoodenCrate : IGetHit
    {
        public string Name { get; }
        public int Hp { get; private set; }

        public WoodenCrate(string name, int hp)
        {
            Name = name;
            Hp = hp;
        }

        public void GetHit(int damage)
        {
            if (damage <= 0) return;
            Hp = Math.Max(0, Hp - damage);
        }
    }

    internal class Program
    {
        static void HitAll<T>(List<T> targets, int damage) where T : IGetHit
        {
            foreach (T target in targets)
            {
                target.GetHit(damage);
            }
        }

        public static void Main(string[] args)
        {
            List<Tank> tanks = new List<Tank>
            {
                new Tank("Alpha", 100),
                new Tank("Beta", 60)
            };

            List<WoodenCrate> crates = new List<WoodenCrate>
            {
                new WoodenCrate("Box", 10)
            };

            HitAll(tanks, 20);
            HitAll(crates, 20);

            foreach (Tank tank in tanks)
            {
                Console.WriteLine($"{tank.Name}: {tank.Hp}");
            }

            foreach (WoodenCrate crate in crates)
            {
                Console.WriteLine($"{crate.Name}: {crate.Hp}");
            }
        }
    }
}