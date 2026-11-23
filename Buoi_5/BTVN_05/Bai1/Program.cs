using System;

namespace Bai_1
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

            Hp -= damage;
            if (Hp < 0)
            {
                Hp = 0;
            }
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

            Hp -= damage;
            if (Hp < 0)
            {
                Hp = 0;
            }
        }
    }

    internal class Program
    {
        static void ApplyDamage(IGetHit target, int damage)
        {
            target.GetHit(damage);
        }

        public static void Main(string[] args)
        {
            Tank hitTank = new Tank("HIT", 100);
            WoodenCrate box = new WoodenCrate("Box", 30);

            ApplyDamage(hitTank, 40);
            ApplyDamage(box, 40);

            Console.WriteLine($"{hitTank.Name}: {hitTank.Hp}");
            Console.WriteLine($"{box.Name}: {box.Hp}");
        }
    }
}