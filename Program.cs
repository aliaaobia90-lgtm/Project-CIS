using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_CIS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter tunnel");
            string tunnel = Console.ReadLine();



            string[] arr = new string[tunnel.Length];
            for (int i = 0; i < tunnel.Length; i++)
            {
                arr[i] = tunnel[i].ToString();


            }
            int ice_block_melted = 0;
            for (int i = 0; i < tunnel.Length-3; i++)
            {
                if (arr[i] == "_" && arr[i + 1] == "_" && arr[i + 2] == "_" && arr[i + 3] == "I")
                {
                    ice_block_melted++;
                    arr[i + 3] = "_";


                }
            }
            Console.WriteLine(ice_block_melted);

        }
    }
}
