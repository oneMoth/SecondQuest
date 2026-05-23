using System;
using System.Collections.Generic;
using System.Text;

namespace SecondQuest
{
    internal class Contract
    {
        public string Subject { get; set; }
        public decimal TotalAmount { get; set; }
        public string SignDate { get; set; }
        public string Deadline { get; set; }
        public ContractType Type { get; set; }
        public ContractStatus Status { get; set; }


        public List<ReceptionDocument> Receptions {  get; set; }
        public List<PaymentDocument> Payments  { get; set; }


        public Contract(string subject, decimal totalAmount, string signDate, string deadline, ContractType type)
        {
            Subject = subject;
            TotalAmount = totalAmount;
            SignDate = signDate;
            Deadline = deadline;
            Type = type;
            Status = ContractStatus.Created;
            Receptions = new List<ReceptionDocument>();
            Payments = new List<PaymentDocument>();
        }
        public void AddReception(ReceptionDocument reception)
        {
            Receptions.Add(reception);
        }
        public void AddPayment(PaymentDocument payment)
        {
            Payments.Add(payment);
        }
        public void SetToInProgress()
        {
            Status = ContractStatus.InProgress;
            Console.WriteLine($"Контракт '{Subject}' теперь в статусе исполнение");

        }
        public void CloseContract()
        {
            decimal totalPaid = 0;
            foreach (var payment in Payments)
            {
                totalPaid += payment.Amount;
            }

            if (totalPaid == TotalAmount)
            {
                Status = ContractStatus.Closed;
                Console.WriteLine($"Контракт '{Subject}' теперь в статусе закрыт, оплачено {totalPaid} из {TotalAmount}");
            }
            else
            {
                Console.WriteLine($"Невозможно закрыть контракт '{Subject}', оплачено {totalPaid} из {TotalAmount}");
            }
        }




    }
}
