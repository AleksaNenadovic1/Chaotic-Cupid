using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CupidContracts.Models;
using CupidContracts.Contracts;

namespace CupidServer.Models
{
    public class ConnectedPerson
    {
        public Person Person { get; set; }

        public ICupidCallback Callback { get; set; }

        public bool WaitingForConfirmation { get; set; }

        public HashSet<string> BlockedUsers { get; set; } = new HashSet<string>();
    }
}