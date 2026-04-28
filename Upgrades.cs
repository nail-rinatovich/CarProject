using RacingGame.Interfaces;

namespace RacingGame.Upgrades
{
    public class Nitro : IUpgrade
    {
        public string Name => "Закись азота (Nitro)";
        public void Apply(Car car)
        {
            car.Acceleration += 10; // Навсегда увеличивает ускорение
        }
    }

    public class ExtraTank : IUpgrade
    {
        public string Name => "Дополнительный бак";
        public void Apply(Car car)
        {
            // Здесь могла бы быть логика расширения лимита Math.Clamp
            Console.WriteLine("Бак оптимизирован для дальних поездок.");
        }
    }
}