namespace cau3
{
    public class Character
    {
        private int _id;
        private int _hp;
        private string _name;
        private int _damage;

        public Character()
            : this(0, "unknown", 100, 10)
        {
        }

        public Character(int id, string name, int hp, int damage)
        {
            if (hp < 1 || hp > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(hp), "hp phai o giua 1-100");
            }

            if (damage < 1 || damage > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(damage), "sat thuong phai o giua 1-100");
            }

            _id = id;
            _name = name;
            _hp = hp;
            _damage = damage;
        }

        public int Id => _id;
        public string Name => _name;
        public int Hp => _hp;
        public int Damage => _damage;

        public virtual string GetInfo()
        {
            return $"ID: {_id}, Name: {_name}, HP: {_hp}, Damage: {_damage}";
        }

        public void TakeDamage(int damage)
        {
            if (damage > 0)
            {
                _hp = Math.Max(0, _hp - damage);
            }
        }

        public void Attack(Character target)
        {
            target.TakeDamage(_damage);
        }
        static void Main(string[] args)
        {
            Dictionary<int, Character> characters = new Dictionary<int, Character>();
            characters.Add(1, new Character(1, "knight", 100, 30));
            characters.Add(2, new Character(2, "goblin", 50, 10));

            foreach (var character in characters.Values)
            {
                Console.WriteLine(character.GetInfo());
            }

            Character knight = characters[1];
            Character goblin = characters[2];

            for (int turn = 1; turn <= 2; turn++)
            {
                knight.Attack(goblin);
                Console.WriteLine($"lan danh {turn}: knight danh goblin.");
                Console.WriteLine(goblin.GetInfo());
            }

            Console.Write("nhap id can tim: ");
            if (int.TryParse(Console.ReadLine(), out int searchId))
            {
                if (characters.ContainsKey(searchId))
                {
                    var character = characters[searchId];
                    Console.WriteLine(character.GetInfo());
                }
                else
                {
                    Console.WriteLine("none");
                }
            }
        }
    }
}
