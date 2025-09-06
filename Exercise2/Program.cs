using System;
interface ILogger
{
    void LogMessage(string message);
}

class FileLogger : ILogger
{
    public void LogMessage(string message)
    {
        File.AppendAllText("gamelog.txt", message + Environment.NewLine);
    }
}

class GameManager
{
    private readonly ILogger _logger;
    public GameManager(ILogger logger)
    {
        _logger = logger;
    }
    public void LogGameEvent(string eventMessage)
    {
        _logger.LogMessage(eventMessage);
    }
}
interface IMonster
{
    void Walk();
    void Fly();
    void Swim();
}

interface IWalkable
{
    void Walk();
}

interface IFlyable
{
    void Fly();
}

interface ISwimmable
{
    void Swim();
}

class Dragon : IWalkable, IFlyable
{
    public void Walk()
    {
        Console.WriteLine("Dragon walks on land.");
    }
    public void Fly()
    {
        Console.WriteLine("Dragon flies in the sky.");
    }
}

class Fish : ISwimmable
{
    public void Swim()
    {
        Console.WriteLine("Fish swims in water.");
    }
}

class Creature
{
    public virtual void Eat()
    {
        Console.WriteLine("Creature eats.");
    }
}

class Carnivore : Creature
{
    public override void Eat()
    {
        Console.WriteLine("Carnivore eats meat.");
    }
}

class Herbivore : Creature
{
    public override void Eat()
    {
        Console.WriteLine("Herbivore eats plants.");
    }
}
abstract class Attack
{
    public abstract void PerformAttack();
}

class SwordAttack : Attack
{
    public override void PerformAttack()
    {
        Console.WriteLine("Player swings a sword!");
    }
}

class MagicAttack : Attack
{
    public override void PerformAttack()
    {
        Console.WriteLine("Player casts a magic spell!");
    }
}

class Player
{
    public void ExecuteAttack(Attack attack)
    {
        attack.PerformAttack();
    }
}
class MonsterCreator
{
    public Monster CreateMonster(string name, int health)
    {
        return new Monster(name, health);
    }
}
class MonsterSaver
{
    public void SaveToFile(Monster monster)
    {
        string filePath = "monstfile.json";
        string json = System.Text.Json.JsonSerializer.Serialize(monster);
        File.WriteAllText(filePath, json);
    }
}
class Monster(string name, int health)
{
    public string Name { get; set; } = name;
    public int Health { get; set; } = health;
}



class Program
{
    static void Main(string[] args)
    {
        MonsterCreator mc = new MonsterCreator();
        Monster orc = mc.CreateMonster("Orc", 100);
        MonsterSaver ms = new MonsterSaver();
        try
        {
            ms.SaveToFile(orc);
            Console.WriteLine("Monster saved successfully.");
        }
        catch (Exception)
        {
            Console.WriteLine("Error saving monster.");
            throw;
        }


        Player player = new Player();
        player.ExecuteAttack(new SwordAttack());
        player.ExecuteAttack(new MagicAttack());


        var creatures = new List<Creature>
        {
            new Carnivore(),
            new Herbivore()
        };
        foreach (Creature creature in creatures)
        {
            creature.Eat();
        }

        Dragon dragon = new Dragon();
        dragon.Walk();
        dragon.Fly();
        Fish fish = new Fish();
        fish.Swim();

        GameManager gameManager = new GameManager(new FileLogger());
        gameManager.LogGameEvent("Game started");
    }
}