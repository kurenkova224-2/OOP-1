using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gh_1
{
    internal class Person
    {
        private string name; // Характеристики
        private int age;
        //свойства
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Age
        {
            get { return age; }
            set
            {
                if (value >= 0 && value <= 120)
                    age = value;
            }
        }
        //конструктор
        public Person(string name, int age)
        {
            this.name = name;
            this.age = age >= 0 ? age : 0;
        }
        public void SayHello()
        {
            Console.WriteLine($"Привет, я {name},мне {age} лет!");
        }

    }
}
