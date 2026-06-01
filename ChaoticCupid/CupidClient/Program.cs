using CupidClient.Callbacks;
using CupidContracts.Contracts;
using CupidContracts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CupidClient
{
    class Program
    {
        private static Person CurrentUser;
        static void Main(string[] args)
        {
            var callback = new CupidCallback();
            var context = new InstanceContext(callback);

            var binding = new NetTcpBinding();
            binding.ReceiveTimeout = TimeSpan.FromHours(1);
            binding.SendTimeout = TimeSpan.FromMinutes(5);
            binding.OpenTimeout = TimeSpan.FromMinutes(1);
            binding.CloseTimeout = TimeSpan.FromMinutes(1);

            var factory = new DuplexChannelFactory<ICupidService>(
                context,
                binding,
                new EndpointAddress("net.tcp://localhost:9000/CupidService"));
            ICupidService proxy = factory.CreateChannel();

            Thread.Sleep(2000);

            bool connected = false;
            while (!connected)
            {
                try
                {
                    connected = proxy.Ping();
                }
                catch
                {
                    Console.WriteLine("Server not ready, retrying...");
                    Thread.Sleep(3000);
                }
            }

            bool registered = false;
            while (!registered)
            {
                Person person = ReadPerson();
                registered = proxy.InitSinglePerson(person);

                if (!registered)
                {
                    Console.WriteLine("Username already exists.");
                }
                else
                {
                    CurrentUser = person;
                    Console.WriteLine("Registration successful!");
                }
            }

            while (true)
            {
                string command = Console.ReadLine();
                if (command == "/confirm")
                {
                    try
                    {
                    proxy.ConfirmLetter(CurrentUser.Username);
                    Console.WriteLine("Letter confirmed.");
                    }
                    catch
                    {
                        Console.WriteLine("Server cannot be reached");
                    }
                    
                }
                else if (command.StartsWith("/block "))
                {
                    try 
                    {
                        string username = command.Substring(7).Trim();
                        bool success = proxy.BlockUser(CurrentUser.Username, username);
                    
                        if (success)
                        {
                            Console.WriteLine($"Blocked: {username}");
                        }
                        else
                        {
                            Console.WriteLine($"Unable to block: {username}");
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Server cannot be reached");
                    }
                }
            }
        }

        private static Person ReadPerson()
        {
            return new Person
            {
                Username = ReadValidString("Username"),
                City = ReadValidString("City"),
                Age = ReadPositiveInt("Age"),
                Phone = ReadValidString("Phone")
            };
        }

        private static string ReadValidString(string fieldName)
        {
            while (true)
            {
                Console.Write($"{fieldName}: ");
                string input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                    return input;

                Console.WriteLine($"{fieldName} cannot be empty.");
            }
        }

        private static int ReadPositiveInt(string fieldName)
        {
            while (true)
            {
                Console.Write($"{fieldName}: ");
                string input = Console.ReadLine();

                int value;

                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine($"{fieldName} must be a number.");
                    continue;
                }

                if (value < 0)
                {
                    Console.WriteLine($"{fieldName} cannot be negative.");
                    continue;
                }

                return value;
            }
        }


    }
}
