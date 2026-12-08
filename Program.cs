// Завдання 1


//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("1 - Десяткова в двійкову");
//        Console.WriteLine("2 - Двійкова в десяткову");
//        Console.WriteLine("3 - Десяткова у вісімкову");
//        Console.WriteLine("4 - Вісімкова в десяткову");
//        Console.WriteLine("5 - Десяткова в шістнадцяткову");
//        Console.WriteLine("6 - Шістнадцяткова в десяткову");

//        Console.Write("Ваш вибір: ");
//        int choice = Convert.ToInt32(Console.ReadLine());

//        int from = 10;
//        int to = 2;

//        switch (choice)
//        {
//            case 1: from = 10; to = 2; break;
//            case 2: from = 2; to = 10; break;
//            case 3: from = 10; to = 8; break;
//            case 4: from = 8; to = 10; break;
//            case 5: from = 10; to = 16; break;
//            case 6: from = 16; to = 10; break;
//            default:
//                Console.WriteLine("Неправильний вибір!");
//                return;
//        }

//        try
//        {
//            Console.Write("Введіть число: ");
//            string number = Console.ReadLine();

//            int result = Convert.ToInt32(number, from);

//            Console.WriteLine("Результат: " +
//                Convert.ToString(result, to).ToUpper());
//        }
//        catch (FormatException)
//        {
//            Console.WriteLine("Неправильне введення!");
//        }
//        catch (OverflowException)
//        {
//            Console.WriteLine("Число виходить за межі int!");
//        }
//    }
//}


// Завдання 2


//using System;

//class Program
//{
//    static void Main()
//    {
//        Console.Write("Введіть цифру словами: ");
//        string word = Console.ReadLine().ToLower();

//        switch (word)
//        {
//            case "zero":
//                Console.WriteLine(0);
//                break;
//            case "one":
//                Console.WriteLine(1);
//                break;
//            case "two":
//                Console.WriteLine(2);
//                break;
//            case "three":
//                Console.WriteLine(3);
//                break;
//            case "four":
//                Console.WriteLine(4);
//                break;
//            case "five":
//                Console.WriteLine(5);
//                break;
//            case "six":
//                Console.WriteLine(6);
//                break;
//            case "seven":
//                Console.WriteLine(7);
//                break;
//            case "eight":
//                Console.WriteLine(8);
//                break;
//            case "nine":
//                Console.WriteLine(9);
//                break;
//            default:
//                Console.WriteLine("Неправильне слово!");
//                break;
//        }
//    }
//}


// Завдання 3


//using System;

//class Passport
//{
//    private string number;
//    private string fullName;
//    private DateTime issueDate;
//    private string authority;

//    public Passport(string number, string fullName,
//        DateTime issueDate, string authority)
//    {
//        if (string.IsNullOrWhiteSpace(number))
//            throw new ArgumentException("Номер паспорта неправильний!");

//        if (string.IsNullOrWhiteSpace(fullName))
//            throw new ArgumentException("ПІБ не може бути порожнім!");

//        if (issueDate > DateTime.Now)
//            throw new ArgumentException("Неправильна дата!");

//        if (string.IsNullOrWhiteSpace(authority))
//            throw new ArgumentException("Вкажіть орган видачі!");

//        this.number = number;
//        this.fullName = fullName;
//        this.issueDate = issueDate;
//        this.authority = authority;
//    }

//    public void Show()
//    {
//        Console.WriteLine("Номер: " + number);
//        Console.WriteLine("ПІБ: " + fullName);
//        Console.WriteLine("Дата видачі: " + issueDate.ToShortDateString());
//        Console.WriteLine("Орган видачі: " + authority);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        try
//        {
//            Passport passport = new Passport(
//                "123456789",
//                "Іваненко Іван Іванович",
//                new DateTime(2024, 5, 10),
//                "Державна міграційна служба"
//            );

//            passport.Show();
//        }
//        catch (ArgumentException ex)
//        {
//            Console.WriteLine("Помилка: " + ex.Message);
//        }
//    }
//}


// Завдання 4


//using System;
//using System.Text.RegularExpressions;

//class Program
//{
//    static void Main()
//    {
//        try
//        {
//            Console.Write("Введіть вираз: ");
//            string expression = Console.ReadLine();

//            Match match = Regex.Match(expression,
//                @"^(-?\d+)(<=|>=|==|!=|<|>)(-?\d+)$");

//            if (!match.Success)
//                throw new FormatException("Неправильний вираз!");

//            int a = int.Parse(match.Groups[1].Value);
//            string operation = match.Groups[2].Value;
//            int b = int.Parse(match.Groups[3].Value);

//            bool result = false;

//            switch (operation)
//            {
//                case "<":
//                    result = a < b;
//                    break;
//                case ">":
//                    result = a > b;
//                    break;
//                case "<=":
//                    result = a <= b;
//                    break;
//                case ">=":
//                    result = a >= b;
//                    break;
//                case "==":
//                    result = a == b;
//                    break;
//                case "!=":
//                    result = a != b;
//                    break;
//            }

//            Console.WriteLine(result);
//        }
//        catch (FormatException ex)
//        {
//            Console.WriteLine("Помилка: " + ex.Message);
//        }
//        catch (OverflowException)
//        {
//            Console.WriteLine("Число виходить за межі int!");
//        }
//    }
//}


// Завдання 5


using System;

class BankAccount
{
    private float balance;

    // Відкриття рахунку
    public BankAccount(float balance)
    {
        if (balance < 0)
            throw new ArgumentException("Неправильний баланс!");

        this.balance = balance;
    }

    // Поповнення рахунку
    public void Deposit(float amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Сума повинна бути більше нуля!");

        balance += amount;
        Console.WriteLine("Рахунок поповнено!");
    }

    // Зняття коштів
    public void Withdraw(float amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Неправильна сума!");

        if (amount > balance)
            throw new InvalidOperationException("Недостатньо коштів!");

        balance -= amount;
        Console.WriteLine("Гроші знято!");
    }

    // Перевірка балансу
    public void ShowBalance()
    {
        Console.WriteLine("Баланс: " + balance);
    }
}

class Program
{
    static void Main()
    {
        try
        {
            BankAccount account = new BankAccount(1000);

            account.ShowBalance();

            account.Deposit(500);
            account.ShowBalance();

            account.Withdraw(300);
            account.ShowBalance();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }
    }
}
