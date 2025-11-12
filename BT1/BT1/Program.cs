using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BT1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            
            Console.WriteLine("========== GIẢI PHƯƠNG TRÌNH BẬC 2 ==========");
            PTB2 ptb2 = new PTB2();
            ptb2.Input();
            ptb2.Output();
            ptb2.Solve();
        }
    }
}
