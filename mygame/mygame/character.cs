using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace character
{
    internal class character
    {
        private string _name;
        private int _health;
        private int _power;
        private int _speed;
        private string _weapon;
        //
        public character()
        {
            _name = "Unknown";
            _health = 100;
            _power = 10;
            _speed = 5;
            _weapon = "Fists";
        }

        public character(string name, int health, int power, int speed, string weapon)
        {
            _name = name;
            _health = health;
            _power = power;
            _speed = speed;
            _weapon = weapon;
        }
        // 
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Health
        {
            get { return _health; }
            set { if (value >= 0) _health = value; }
        }

        public int Power
        {
            get { return _power; }
            set { if (value >= 0) _power = value; }
        }

        public int Speed
        {
            get { return _speed; }
            set { if (value >= 0) _speed = value; }
        }

        public string Weapon
        {
            get { return _weapon; }
            set { _weapon = value; }
        }
 
        public void Attack()
        {
            Console.WriteLine($"{_name} attacks with {_weapon} and power {_power}!");
        }

        public void Heal(int amount)
        {
            _health += amount;
            Console.WriteLine($"{_name} heals {amount} points. Health is now {_health}.");
        }

        public string ShowCharacter()
        {
            return $"Name: {_name}, Health: {_health}, Power: {_power}, Speed: {_speed}, Weapon: {_weapon}";
        }
    }

}

