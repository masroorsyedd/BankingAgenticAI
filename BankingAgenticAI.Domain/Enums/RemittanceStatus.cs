using System;
using System.Collections.Generic;
using System.Text;

namespace BankingAgenticAI.Domain.Enums
{
    public enum RemittanceStatus
    {
        Initiated = 1,
        Processing = 2,
        Paid = 3,
        Rejected = 4,
        Cancelled = 5,
        OnHold = 6,
        SettlementPending = 7
    }
}
