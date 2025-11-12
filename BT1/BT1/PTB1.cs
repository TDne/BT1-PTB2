using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT1
{
    internal class PTB1
    {
        protected double a;
        protected double b;

        public PTB1(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public virtual void Solve()
        {
            if (a == 0)
            {
                if (b == 0)
                {
                    Console.WriteLine("Phương trình có vô số nghiệm");
                }
                else
                {
                    Console.WriteLine("Phương trình vô nghiệm");
                }
            }
            else
            {
                double x = -b / a;
                Console.WriteLine($"Phương trình bậc 1 có nghiệm: x = {x:F2}");
            }
        }

        public virtual void Input()
        {
            Console.WriteLine("Nhập hệ số a: ");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập hệ số b: ");
            b = double.Parse(Console.ReadLine());
        }

        public virtual void Output()
        {
            Console.WriteLine($"Phương trình: {a}x + {b} = 0");
        }
    }
}
