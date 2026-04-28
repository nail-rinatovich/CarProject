using System;
using System.Collections.Generic;
using System.Linq;
using RacingGame;
using RacingGame.Upgrades;

class Program
{
    static void Main()
    {
        // Генерируем 5 случайных машин
        var raceParticipants = GameDataGenerator.GenerateRandomFleet(150);

        Console.WriteLine("=== Список участников заезда ===");
        foreach (var car in raceParticipants)
        {
            Console.WriteLine($"Участник: {car.Name} [Ускорение: {car.Acceleration:F1}, Топливо: {car.Fuel:F1}]");
        }

        // Дальше запускается твой цикл гонки...
        //новый комментарий
    }
}