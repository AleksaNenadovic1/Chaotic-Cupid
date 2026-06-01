using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace CupidContracts.Models
{
    [DataContract]
    public class Person
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string City { get; set; }

        [DataMember]
        public int Age { get; set; }

        [DataMember]
        public string Phone { get; set; }
    }
}
