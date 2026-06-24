using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace calculator
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("welcom to the calculator program!");
            Console.WriteLine("pleas entrer your first nember");
            var nember1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("pleas entrer your second  nember");
            var nember2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("your first nember is :" + nember1);
            Console.WriteLine("your second nember is :" + nember2);

            calculater ob = new calculater();
            ob.operation(nember1, nember2);


            Console.ReadKey();
        }
    }
    class calculater
    {
        private string answer;


        public void operation(int ob1, int ob2)
        {
            while (true)
            {
                Console.WriteLine("entrer your operation");
                answer = Console.ReadLine();
                switch (answer)
                {
                    case "+":
                        Console.WriteLine("the resukt is :" + (ob1 + ob2));

                        break;
                    case "-":
                        if (ob1 % 2 == 0)
                        {
                            Console.WriteLine("the result is :" + (ob1 - ob2));
                        }
                        else
                        {
                            Console.WriteLine("this is imposibel");
                        }
                        break;

                    case "*":
                        Console.WriteLine("the result is :" + (ob1 * ob2));
                        break;
                    case "/":
                        Console.WriteLine("the result is :" + (ob1 / ob2));
                        break;

                    default:
                        Console.WriteLine("ivalide operation");
                        break;

                }


            }
        }


    }

}
