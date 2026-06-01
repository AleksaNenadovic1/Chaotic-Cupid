using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CupidContracts.Contracts;
using CupidContracts.Models;

namespace CupidClient.Callbacks
{
    public class CupidCallback : ICupidCallback
    {
        public void ReceiveLetter(LoveLetter letter)
        {
            Console.WriteLine();
            Console.WriteLine("================================");
            Console.WriteLine("NEW LOVE LETTER");
            Console.WriteLine("---------------");

            Console.WriteLine($"Username: {letter.SenderUsername}");
            Console.WriteLine($"City: {letter.SenderCity}");
            Console.WriteLine($"Age: {letter.SenderAge}");
            if (!string.IsNullOrWhiteSpace(letter.SenderPhone))
            {
                Console.WriteLine($"Phone: {letter.SenderPhone}");
            }

            Console.WriteLine();
            Console.WriteLine(letter.Message);
            Console.WriteLine();

            Console.WriteLine("================================");
            Console.WriteLine();
        }
    }
}
