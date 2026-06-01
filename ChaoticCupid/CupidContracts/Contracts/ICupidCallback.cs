using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using CupidContracts.Models;

namespace CupidContracts.Contracts
{
    public interface ICupidCallback
    {
        [OperationContract(IsOneWay = true)]
        void ReceiveLetter(LoveLetter letter);
    }
}
