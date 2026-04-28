namespace RacingGame.Interfaces
{
    // Интерфейс для любого транспортного средства
    public interface IDriveable
    {
        string Name { get; }
        double Distance { get; }
        void Move(); // Аналог атаки в RPG
    }

    // Интерфейс для улучшений (тюнинга)
    public interface IUpgrade
    {
        string Name { get; }
        void Apply(Car car);
    }
}