using Bogus;
using RacingGame;
using RacingGame.Upgrades;

public class GameDataGenerator
{
    public static List<Car> GenerateRandomFleet(int count)
    {
        // Настраиваем генератор для BMW
        var bmwGenerator = new Faker<BMW>()
            // Используем библиотеку названий машин Bogus
            .CustomInstantiator(f => new BMW($"{f.Vehicle.Manufacturer()} {f.Vehicle.Model()} (M-Series)"))
            .RuleFor(c => c.Acceleration, f => f.Random.Double(15, 25))
            .RuleFor(c => c.Fuel, f => f.Random.Double(80, 100));

        // Настраиваем генератор для Audi
        var audiGenerator = new Faker<Audi>()
            .CustomInstantiator(f => new Audi($"{f.Vehicle.Manufacturer()} {f.Vehicle.Model()} (Quattro)"))
            .RuleFor(c => c.Acceleration, f => f.Random.Double(12, 20))
            .RuleFor(c => c.Fuel, f => f.Random.Double(70, 90));

        var fleet = new List<Car>();

        for (int i = 0; i < count; i++)
        {
            // Случайно выбираем, какую машину создать
            if (new Random().Next(0, 2) == 0)
                fleet.Add(bmwGenerator.Generate());
            else
                fleet.Add(audiGenerator.Generate());
        }

        return fleet;
    }
}