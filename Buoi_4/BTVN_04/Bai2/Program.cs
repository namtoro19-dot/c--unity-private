using System;
using System.Collections.Generic;

namespace Bai_2
{
    public abstract class MissionTank
    {
        public string Name { get; }

        protected MissionTank(string name)
        {
            Name = name;
        }

        public abstract int PerformMission();

        public virtual string Describe()
        {
            return $"Xe: {Name}";
        }
    }

    public class ScoutTank : MissionTank
    {
        public ScoutTank(string name) : base(name) { }

        public override int PerformMission()
        {
            return 20;
        }

        public override string Describe()
        {
            return base.Describe() + " [Trinh sat]";
        }
    }

    public class RepairTank : MissionTank
    {
        public RepairTank(string name) : base(name) { }

        public override int PerformMission()
        {
            return 35;
        }

        public override string Describe()
        {
            return base.Describe() + " [Sua chua]";
        }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            List<MissionTank> fleet = new List<MissionTank>
            {
                new ScoutTank("Swift"),
                new RepairTank("Fixer")
            };

            int totalScore = 0;

            foreach (MissionTank tank in fleet)
            {
                int score = tank.PerformMission();
                totalScore += score;
                Console.WriteLine($"{tank.Describe()} | Diem: {score}");
            }

            Console.WriteLine($"Tong diem: {totalScore}");
        }
    }
}