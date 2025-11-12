using System;

namespace character
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //سااخت شخصیت های بازی!
            character hero = new character("Ghost", 120, 25, 10, "knife");
            character enemy = new character();

            Console.WriteLine("Hero: " + hero.ShowCharacter());
            Console.WriteLine("Enemy: " + enemy.ShowCharacter());
            //
            hero.Attack();
            //
            enemy.Heal(120);
            //
            enemy.Name = "steve";
            enemy.Health = 80;
            enemy.Power = 15;
            enemy.Speed = 7;
            enemy.Weapon = "sword";
            //
            Console.WriteLine("Update Enemy:" + enemy.ShowCharacter());
            Console.ReadKey();
        }
    }
}
    