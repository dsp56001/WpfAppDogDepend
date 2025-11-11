using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DogLibrary
{
    public class Cat : Mammal
    {

        public Cat() : this("Bella", 1, 2, "Meow!")
        {

        }

        public Cat(string Name, int Age, int Weight, string BarkSound)
        {
            this.Age = Age;
            this.Weight = Weight;
            this.Sound = BarkSound;
            this.Name = Name;
            
        }

        public int MeowSound
        {
            get;
            set;
        }

        public string Meow()
        {
            return this.MakeSound();
        }
    }
}