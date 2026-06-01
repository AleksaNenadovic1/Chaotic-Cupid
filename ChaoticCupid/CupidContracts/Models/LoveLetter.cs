using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace CupidContracts.Models
{
    [DataContract]
    public class LoveLetter
    {
        [DataMember]
        public string SenderUsername { get; set; }

        [DataMember]
        public string SenderCity { get; set; }

        [DataMember]
        public int SenderAge { get; set; }

        [DataMember]
        public string SenderPhone { get; set; }

        [DataMember]
        public string Message { get; set; }
    }
}
