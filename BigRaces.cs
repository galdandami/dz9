using System;
using System.Collections.Generic;

class Team
{
    public string Name;
    public int Count = 15;
    public int Score;

    public Team(string name)
    {
        Name = name;
    }
}

abstract class Game
{
    protected static Random random = new Random();

    public string Name;

    public Game(string name)
    {
        Name = name;
    }

    public abstract int Play(Team team);
}

class Beach : Game
{
    public Beach() : base("Пляж")
    {
    }

    public override int Play(Team team)
    {
        int sum = 0;
        for (int i = 0; i < team.Count; i++)
        {
            sum += random.Next(0, 100);
        }
        return sum;
    }
}

class Mousetrap : Game
{
    public Mousetrap() : base("Мышеловка")
    {
    }

    public override int Play(Team team)
    {
        int sum = 0;
        for (int i = 0; i < team.Count; i++)
        {
            sum += random.Next(0, 100);
        }
        return sum;
    }
}

class Sea : Game
{
    public Sea() : base("Море")
    {
    }

    public override int Play(Team team)
    {
        int sum = 0;
        for (int i = 0; i < team.Count; i++)
        {
            sum += random.Next(0, 100);
        }
        return sum;
    }
}

class Fishing : Game
{
    public Fishing() : base("Рыбалка")
    {
    }

    public override int Play(Team team)
    {
        int sum = 0;
        for (int i = 0; i < team.Count; i++)
        {
            sum += random.Next(0, 100);
        }
        return sum;
    }
}

class Postmen : Game
{
    public Postmen() : base("Почтальоны")
    {
    }

    public override int Play(Team team)
    {
        int sum = 0;
        for (int i = 0; i < team.Count; i++)
        {
            sum += random.Next(0, 100);
        }
        return sum;
    }
}

class Slide : Game
{
    public Slide() : base("Горка")
    {
    }

    public override int Play(Team team)
    {
        int sum = 0;
        for (int i = 0; i < team.Count; i++)
        {
            sum += random.Next(0, 100);
        }
        return sum;
    }
}

class Dota2 : Game
{
    public Dota2() : base("Дота2")
    {
    }

    public override int Play(Team team)
    {
        int sum = 0;
        for (int i = 0; i < team.Count; i++)
        {
            sum += random.Next(0, 100);
        }
        return sum;
    }
}

class BigRace
{
    private List<Team> teams = new List<Team>();
    private List<Game> games = new List<Game>();
    private Random random = new Random();

    public void AddTeam(Team team)
    {
        teams.Add(team);
    }

    public void AddGame(Game game)
    {
        games.Add(game);
    }

    public void Start()
    {
        List<Game> pool = new List<Game>(games);
        List<Game> chosen = new List<Game>();
        while (chosen.Count < 6 && pool.Count > 0)
        {
            int index = random.Next(pool.Count);
            chosen.Add(pool[index]);
            pool.RemoveAt(index);
        }

        for (int i = 0; i < chosen.Count; i++)
        {
            Console.WriteLine("Игра " + (i + 1) + ": " + chosen[i].Name);
            for (int j = 0; j < teams.Count; j++)
            {
                int points = chosen[i].Play(teams[j]);
                teams[j].Score += points;
                Console.WriteLine("  " + teams[j].Name + ": " + points);
            }
            Console.WriteLine();
        }
        ShowResults();
    }

    private void ShowResults()
    {
        Console.WriteLine("Итоги:");
        Team winner = teams[0];
        for (int i = 0; i < teams.Count; i++)
        {
            Console.WriteLine("  " + teams[i].Name + ": " + teams[i].Score);
            if (teams[i].Score > winner.Score)
            {
                winner = teams[i];
            }
        }
        Console.WriteLine("Победитель: " + winner.Name);
    }
}

class Program
{
    static void Main()
    {
        BigRace race = new BigRace();

        for (int i = 1; i <= 4; i++)
        {
            race.AddTeam(new Team(ReadName(i)));
        }

        race.AddGame(new Beach());
        race.AddGame(new Mousetrap());
        race.AddGame(new Sea());
        race.AddGame(new Fishing());
        race.AddGame(new Postmen());
        race.AddGame(new Slide());
        race.AddGame(new Dota2());

        Console.WriteLine();
        race.Start();
    }

    static string ReadName(int number)
    {
        Console.Write("Введите название команды " + number + ": ");
        string name = Console.ReadLine();
        return name;
    }
}