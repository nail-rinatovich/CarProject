namespace RacingGame
{
    public class BMW : Car
    {
        public BMW(string name) : base(name, 100, 20) { }

        public override void Move()
        {
            if (Fuel > 0)
            {
                Distance += Acceleration * 1.5;
                Console.WriteLine($"{Name} несется по трассе!");
                ConsumeFuel();
            }
        }

        public override void ConsumeFuel()
        {
            // Используем base, но удваиваем расход
            Fuel -= 20;
        }
    }

    public class Audi : Car
    {
        public Audi(string name) : base(name, 80, 15) { }

        public override void Move()
        {
            if (Fuel > 0)
            {
                Distance += Acceleration;
                Console.WriteLine($"{Name} уверенно набирает ход.");
                ConsumeFuel();
            }
        }

        public override void ConsumeFuel()
        {
            // У Audi своя логика: она восстанавливает топливо
            Fuel += 5;
            Console.WriteLine($"{Name}: Рекуперация энергии (+5л).");
        }
    }
}