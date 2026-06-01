using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using CupidContracts.Models;
using CupidServer.Services;

namespace CupidServer
{
    public static class CupidEngine
    {
        public static void ProcessMatches()
        {
            lock (CupidService.Locker)
            {
                var people = CupidService.People.Values
                    .Select(x => x.Person)
                    .ToList();

                foreach (var person in people)
                {
                    var receiver = CupidService.People[person.Username];

                    if (receiver.WaitingForConfirmation)
                        continue;

                    var best = people
                        .Where(p => p.Username != person.Username && !receiver.BlockedUsers.Contains(p.Username))
                        .Select(p => new
                        {
                            Person = p,
                            Score = CalculateScore(person, p)
                        })
                        .OrderByDescending(x => x.Score)
                        .FirstOrDefault();

                    if (best == null)
                        continue;

                    SendLetter(best.Person, person);
                }
            }
        }
        
        private static void SendLetter(Person from, Person to)
        {
            if (!CupidService.People.ContainsKey(to.Username))
            {
                Console.WriteLine($"User {to.Username} not found.");
                return;
            }

            var receiver = CupidService.People[to.Username];

            var messages = new[]
            {
                "Radujem se nasem susretu!",
                "Zelim da se upoznamo.",
                "Nisam zainteresovan/a za upoznavanje."
            };

            try
            {
                int msgChoice = GetRandomNumber(0, 2);

                var letter = new LoveLetter
                {
                    SenderUsername = from.Username,
                    SenderCity = from.City,
                    SenderAge = from.Age,
                    SenderPhone = from.Phone,
                    Message = messages[msgChoice]
                };

                if (msgChoice == 2)
                {
                    letter.SenderPhone = string.Empty;
                }

                receiver.Callback.ReceiveLetter(letter);
                receiver.WaitingForConfirmation = true;

                Console.WriteLine($"Letter sent: {from.Username} -> {to.Username}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to send letter: {to.Username} disconnected");

                lock (CupidService.Locker)
                {
                    CupidService.People.Remove(to.Username);
                }

                Console.WriteLine($"Removed user: {to.Username}");
            }
        }

        private static int CalculateScore(Person a, Person b)
        {
            int score = 0;

            if (a.City == b.City)
                score += 30;

            if (Math.Abs(a.Age - b.Age) <= 2)
                score += 20;

            score += GetRandomNumber(0, 100);

            return score;
        }

        private static int GetRandomNumber(int min, int max)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] data = new byte[4];
                rng.GetBytes(data);
                int value = Math.Abs(BitConverter.ToInt32(data, 0));

                return (value % (max - min + 1)) + min;
            }
        }
}
}