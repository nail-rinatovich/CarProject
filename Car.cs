using System;
using System.Collections.Generic;
using RacingGame.Interfaces;

namespace RacingGame
{
    public abstract class Car : IDriveable
    {
        public string Name { get; protected set; }
        public double Acceleration { get; set; }
        public double Distance { get; protected set; }

        private double _fuel;
        public double Fuel
        {
            get => _fuel;
            // Инкапсуляция: лимит 100 литров
            protected set => _fuel = Math.Clamp(value, 0, 100);
        }

        // Инвентарь запчастей/улучшений
        public List<IUpgrade> Upgrades { get; private set; } = new List<IUpgrade>();

        protected Car(string name, double fuel, double acceleration)
        {
            Name = name;
            _fuel = fuel;
            Acceleration = acceleration;
        }

        public abstract void Move();

        public virtual void ConsumeFuel()
        {
            Fuel -= 10;
        }

        public void InstallUpgrade(IUpgrade upgrade)
        {
            Console.WriteLine($"На {Name} установлено улучшение: {upgrade.Name}");
            upgrade.Apply(this);
            Upgrades.Add(upgrade);
        }
    }
}