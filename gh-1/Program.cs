using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gh_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person("Катерина", 17);
            person.SayHello(); // Вывод: Привет, я Катерина, мне 17 лет!
        }
    }
}
