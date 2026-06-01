using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using CupidContracts.Models;

namespace CupidContracts.Contracts
{
    [ServiceContract(CallbackContract = typeof(ICupidCallback))]
    public interface ICupidService
    {
        [OperationContract]
        bool InitSinglePerson(Person person);

        [OperationContract]
        bool Ping();

        [OperationContract]
        void ConfirmLetter(string username);

        [OperationContract]
        bool BlockUser(string requesterUsername, string blockedUsername);
    }
}