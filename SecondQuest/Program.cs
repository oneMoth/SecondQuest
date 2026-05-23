using SecondQuest;
using System;

class Program
{
    static void Main(string[] args)
    {
        Contract currentContract = null;

        while (true)
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Создать договор");
            Console.WriteLine("2. Перевести договор в статус Исполнение");
            Console.WriteLine("3. Добавить документ приема");
            Console.WriteLine("4. Добавить документ оплаты");
            Console.WriteLine("5. Закрыть договор");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите предмет договора: ");
                    string subject = Console.ReadLine();

                    Console.Write("Введите сумму договора: ");
                    decimal totalAmount;
                    while (!decimal.TryParse(Console.ReadLine(), out totalAmount) || totalAmount <= 0)
                    {
                        Console.Write("Ошибка ввода. Введите корректную сумму (число больше 0): ");
                    }

                    Console.Write("Введите дату заключения: ");
                    string signDate = Console.ReadLine();

                    Console.Write("Введите срок: ");
                    string deadline = Console.ReadLine();

                    currentContract = new Contract(
                        subject: subject,
                        totalAmount: totalAmount,
                        signDate: signDate,
                        deadline: deadline,
                        type: ContractType.Purchase
                    );
                    Console.WriteLine("Договор успешно создан.");
                    break;

                case "2":
                    if (currentContract != null)
                    {
                        currentContract.SetToInProgress();
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Сначала создайте договор.");
                    }
                    break;

                case "3":
                    if (currentContract != null)
                    {
                        Console.Write("Введите дату приема: ");
                        string recDate = Console.ReadLine();

                        Console.Write("Введите описание (например, 'Привезено 5 тонн'): ");
                        string desc = Console.ReadLine();

                        currentContract.AddReception(new ReceptionDocument(recDate, desc));
                        Console.WriteLine("Документ приема добавлен.");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Сначала создайте договор.");
                    }
                    break;

                case "4":
                    if (currentContract != null)
                    {
                        Console.Write("Введите дату оплаты: ");
                        string payDate = Console.ReadLine();

                        Console.Write("Введите сумму оплаты: ");
                        decimal payAmount;
                        while (!decimal.TryParse(Console.ReadLine(), out payAmount) || payAmount <= 0)
                        {
                            Console.Write("Ошибка ввода. Введите корректную сумму (число больше 0): ");
                        }

                        currentContract.AddPayment(new PaymentDocument(payDate, payAmount));
                        Console.WriteLine("Документ оплаты добавлен.");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Сначала создайте договор.");
                    }
                    break;

                case "5":
                    if (currentContract != null)
                    {
                        currentContract.CloseContract();
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: Сначала создайте договор.");
                    }
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Неверный ввод, попробуйте снова.");
                    break;
            }
        }
    }
}