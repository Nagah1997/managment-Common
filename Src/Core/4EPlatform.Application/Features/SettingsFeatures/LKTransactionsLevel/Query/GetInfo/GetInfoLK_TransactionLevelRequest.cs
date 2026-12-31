using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.SettingsFeatures.LKTransactionsLevel.Query.GetInfo
{
    public class GetInfoLK_TransactionLevelRequest
    {
        public GetInfoLK_TransactionLevelRequest request { get; set;}
        public GetInfoLK_TransactionLevelRequest(GetInfoLK_TransactionLevelRequest request)
        {
            this.request = request;
        }


    }
}
