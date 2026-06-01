using CupidContracts.Models;
using CupidServer.Services;
using CupidServer.Workers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CupidServer
{
    class Program
    {
        static void Main(string[] args)
        {
            ServiceHost host = new ServiceHost(typeof(CupidService));

            host.Open();

            Console.WriteLine("Cupid Server started.");
            
            CupidWorker.Start();

            Console.ReadLine();

            host.Close();
        }
    }
}