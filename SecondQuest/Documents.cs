using System;
using System.Collections.Generic;
using System.Text;

namespace SecondQuest
{
    public class ReceptionDocument
    {
        public string Date { get; set; }
        public string Description { get; set; }

        public ReceptionDocument(string date, string description)
        {
            Date = date;
            Description = description;
        }
    }

    public class PaymentDocument
    {
        public string Date { get; set; }
        public decimal Amount { get; set; }

        public PaymentDocument(string date, decimal amount)
        {
            Date = date;
            Amount = amount;
        }
    }
}
