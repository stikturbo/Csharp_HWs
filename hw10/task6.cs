using System;

public class Monster
{
    public string Name = string.Empty;
    public int HP;

    public event Action<string>? Died;

    public void TakeDamage(int damage)
    {
        if (HP == 0) return;

        HP = Math.Max(0, HP - damage);

        if (HP == 0)
            Died?.Invoke(Name);
    }
}

public class Program
{
    public static void Main()
    {
        Monster goblin = new Monster();
        goblin.HP = 30;
        goblin.Name = "гоблин";


        goblin.Died += (name) => Console.WriteLine($"[Лог] Монстр {name} убит");
        goblin.Died += (name) => Console.WriteLine($"[Опыт] +50 за {name}");

        goblin.TakeDamage(15);
        goblin.TakeDamage(20);
    }
}
