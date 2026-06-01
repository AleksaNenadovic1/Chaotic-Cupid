using CupidContracts.Contracts;
using CupidContracts.Models;
using CupidServer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace CupidServer.Services
{
    public class CupidService : ICupidService
    {
        public static Dictionary<string, ConnectedPerson> People = new Dictionary<string, ConnectedPerson>();
        public static readonly object Locker = new object();

        public bool InitSinglePerson(Person person)
        {
            lock (Locker)
            {
                if (People.ContainsKey(person.Username))
                {
                    Console.WriteLine($"Registration failed: {person.Username}");
                    return false;
                }

                var callback = OperationContext.Current.GetCallbackChannel<ICupidCallback>();

                People.Add(
                    person.Username,
                    new ConnectedPerson
                    {
                        Person = person,
                        Callback = callback
                    });

                Console.WriteLine($"Registered: {person.Username}");
                return true;
            }
        }

        public bool Ping()
        {
            return true;
        }

        public void ConfirmLetter(string username)
        {
            lock (Locker)
            {
                if (!People.ContainsKey(username))
                    return;

                People[username].WaitingForConfirmation = false;

                Console.WriteLine($"{username} confirmed last letter.");
            }
        }

        public bool BlockUser(string requesterUsername, string blockedUsername)
        {
            lock (Locker)
            {
                if (!People.ContainsKey(requesterUsername) || 
                    !People.ContainsKey(blockedUsername) || 
                    requesterUsername == blockedUsername)
                    return false;

                People[requesterUsername]
                    .BlockedUsers
                    .Add(blockedUsername);

                Console.WriteLine($"{requesterUsername} blocked {blockedUsername}");

                return true;
            }
        }

    }
}
