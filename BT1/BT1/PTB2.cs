using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT1
{
    internal class PTB2 : PTB1
    {
        protected double c;

        public PTB2(double a, double b, double c) : base(a, b)
        {
            this.c = c;
        }

        public PTB2() : base(0, 0)
        {
            this.c = 0;
        }

        public override void Input()
        {
            Console.WriteLine("Nhập hệ số a: ");
            a = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập hệ số b: ");
            b = double.Parse(Console.ReadLine());
            Console.WriteLine("Nhập hệ số c: ");
            c = double.Parse(Console.ReadLine());
        }

        public override void Output()
        {
            Console.WriteLine($"Phương trình: {a}x² + {b}x + {c} = 0");
        }

        public override void Solve()
        {
            if (a == 0)
            {
                // Nếu a = 0, đó là phương trình bậc 1
                Console.WriteLine("Đây là phương trình bậc 1, gọi hàm giải phương trình bậc 1:");
                base.Solve();
            }
            else
            {
                double delta = b * b - 4 * a * c;

                if (delta < 0)
                {
                    Console.WriteLine("Phương trình vô nghiệm (Δ < 0)");
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"Phương trình có nghiệm kép: x = {x:F2}");
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
                    Console.WriteLine($"Phương trình có 2 nghiệm phân biệt:");
                    Console.WriteLine($"  x1 = {x1:F2}");
                    Console.WriteLine($"  x2 = {x2:F2}");
                }
            }
        }
    }
}
