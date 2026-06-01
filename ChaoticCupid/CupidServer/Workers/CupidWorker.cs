using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using CupidServer.Services;

namespace CupidServer.Workers
{
    public static class CupidWorker
    {
        public static void Start()
        {
            Thread thread = new Thread(Run);
            thread.IsBackground = true;
            thread.Start();
        }

        private static void Run()
        {
            while (true)
            {
                Thread.Sleep(10000);
                CupidEngine.ProcessMatches();
            }
        }
    }
}
