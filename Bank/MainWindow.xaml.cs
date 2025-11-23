using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace BankIS_NoDB
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private BankDataService dataService = new BankDataService();

        public MainWindow()
        {
            InitializeComponent();
            dataService.InitializeSampleData();
            AppendOutput("Система запущена. Добро пожаловать в банковскую систему.");
        }

        private void AppendOutput(string text)
        {
            TxtOutput.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
            TxtOutput.ScrollToEnd();
        }

        private void Btn_ShowCustomers_Click(object sender, RoutedEventArgs e)
        {
            ContentTitle.Text = "Список клиентов";
            var customers = dataService.GetAllCustomers().ToList();
            MainDataGrid.ItemsSource = customers;
            AppendOutput("Загружен список клиентов");
        }

        private void Btn_ShowAccounts_Click(object sender, RoutedEventArgs e)
        {
            ContentTitle.Text = "Список счетов";
            var accounts = dataService.GetAllAccounts().ToList();
            MainDataGrid.ItemsSource = accounts;
            AppendOutput("Загружен список счетов");
        }

        private void Btn_ShowEmployees_Click(object sender, RoutedEventArgs e)
        {
            ContentTitle.Text = "Список сотрудников";
            var employees = dataService.GetAllEmployees().ToList();
            MainDataGrid.ItemsSource = employees;
            AppendOutput("Загружен список сотрудников");
        }

        private void Btn_Schedule_Click(object sender, RoutedEventArgs e)
        {
            ContentTitle.Text = "Расписание встреч";
            var appointments = dataService.GetAllAppointments().ToList();
            MainDataGrid.ItemsSource = appointments;
            AppendOutput("Загружено расписание встреч");
        }

        private void Btn_ShowTransactions_Click(object sender, RoutedEventArgs e)
        {
            ContentTitle.Text = "История транзакций";
            var transactions = dataService.GetAllTransactions().ToList();
            MainDataGrid.ItemsSource = transactions;
            AppendOutput("Загружена история транзакций");
        }

        private void Btn_CreateTransaction_Click(object sender, RoutedEventArgs e)
        {
            var accounts = dataService.GetAllAccounts().ToList();
            if (accounts.Count >= 2)
            {
                var from = accounts[0];
                var to = accounts[1];
                decimal amount = 1000m;

                var result = dataService.ProcessTransaction(from, to, amount, "Тестовая транзакция");
                if (result.IsSuccess)
                {
                    AppendOutput($"Транзакция выполнена: {amount:C2} с {from.AccountNumber} на {to.AccountNumber}");
                    Btn_ShowAccounts_Click(null, null);
                    Btn_ShowTransactions_Click(null, null);
                }
                else
                {
                    AppendOutput($"Ошибка: {result.ErrorMessage}");
                }
            }
            else
            {
                AppendOutput("Недостаточно счетов для транзакции");
            }
        }

        private void Btn_GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            ContentTitle.Text = "Финансовый отчет";

            var reportData = new List<ReportItem>();
            var accounts = dataService.GetAllAccounts();
            var customers = dataService.GetAllCustomers();

            foreach (var customer in customers)
            {
                var customerAccounts = accounts.Where(a => a.Owner.Id == customer.Id).ToList();
                var totalBalance = customerAccounts.Sum(a => a.Balance);

                reportData.Add(new ReportItem
                {
                    ClientName = customer.Name,
                    AccountCount = customerAccounts.Count,
                    TotalBalance = totalBalance
                });
            }

            MainDataGrid.ItemsSource = reportData;
            AppendOutput("Сгенерирован финансовый отчет");
        }

        private void Btn_Exit_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из системы?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Класс для отчетов
    public class ReportItem
    {
        public string ClientName { get; set; }
        public int AccountCount { get; set; }
        public decimal TotalBalance { get; set; }
    }

    // Сервис данных
    public class BankDataService
    {
        private List<Customer> customers = new List<Customer>();
        private List<Employee> employees = new List<Employee>();
        private List<Account> accounts = new List<Account>();
        private List<Appointment> appointments = new List<Appointment>();
        private List<Transaction> transactions = new List<Transaction>();

        private int nextCustomerId = 1;
        private int nextEmployeeId = 1;
        private int nextAccountId = 1;
        private int nextAppointmentId = 1;
        private int nextTransactionId = 1;

        public void InitializeSampleData()
        {
            // Клиенты
            var customer1 = new Customer(nextCustomerId++, "Иванов Иван Иванович", "+7 (900) 111-22-33", "15.05.1985", "4508 123456");
            var customer2 = new Customer(nextCustomerId++, "Петрова Анна Сергеевна", "+7 (900) 222-33-44", "20.11.1990", "4512 654321");
            var customer3 = new Customer(nextCustomerId++, "ООО 'Ромашка'", "+7 (495) 123-45-67", "10.03.2010", "7701234567");
            customers.AddRange(new[] { customer1, customer2, customer3 });

            // Сотрудники
            var employee1 = new Employee(nextEmployeeId++, "Сидоров Алексей Петрович", "Менеджер");
            var employee2 = new Employee(nextEmployeeId++, "Козлова Мария Ивановна", "Старший менеджер");
            employees.AddRange(new[] { employee1, employee2 });

            // Счета
            var account1 = new Account(nextAccountId++, customer1, "40817810000000000001", AccountType.Checking, 50000.00m);
            var account2 = new Account(nextAccountId++, customer1, "40817810000000000002", AccountType.Savings, 100000.50m);
            var account3 = new Account(nextAccountId++, customer2, "40817810000000000003", AccountType.Checking, 75000.75m);
            var account4 = new Account(nextAccountId++, customer3, "40702810000000000004", AccountType.Corporate, 500000.00m);
            accounts.AddRange(new[] { account1, account2, account3, account4 });

            // Встречи
            var appointment1 = new Appointment(nextAppointmentId++, employee1, customer1, DateTime.Now.AddDays(1).Date.AddHours(10));
            var appointment2 = new Appointment(nextAppointmentId++, employee2, customer3, DateTime.Now.AddDays(2).Date.AddHours(14));
            appointments.AddRange(new[] { appointment1, appointment2 });

            // Транзакции
            var transaction1 = new Transaction(nextTransactionId++, account1, account3, 5000.00m, "Перевод средств");
            var transaction2 = new Transaction(nextTransactionId++, account4, account1, 10000.00m, "Оплата услуг");
            transactions.AddRange(new[] { transaction1, transaction2 });
        }

        public IEnumerable<Customer> GetAllCustomers() => customers;
        public IEnumerable<Account> GetAllAccounts() => accounts;
        public IEnumerable<Employee> GetAllEmployees() => employees;
        public IEnumerable<Appointment> GetAllAppointments() => appointments;
        public IEnumerable<Transaction> GetAllTransactions() => transactions;

        public void AddCustomer(Customer customer) => customers.Add(customer);
        public void AddAccount(Account account) => accounts.Add(account);
        public void AddEmployee(Employee employee) => employees.Add(employee);
        public void AddAppointment(Appointment appointment) => appointments.Add(appointment);

        public TransactionResult ProcessTransaction(Account from, Account to, decimal amount, string note)
        {
            if (from.Balance < amount)
                return TransactionResult.Failure("Недостаточно средств на счете отправителя");

            from.Balance -= amount;
            to.Balance += amount;

            var transaction = new Transaction(nextTransactionId++, from, to, amount, note);
            transactions.Add(transaction);

            return TransactionResult.Success();
        }
    }

    // Модели данных
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Contact { get; set; }
        public string BirthOrRegDate { get; set; }
        public string DocumentNumber { get; set; }

        public Customer(int id, string name, string contact, string birthOrRegDate, string documentNumber)
        {
            Id = id;
            Name = name;
            Contact = contact;
            BirthOrRegDate = birthOrRegDate;
            DocumentNumber = documentNumber;
        }
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }

        public Employee(int id, string name, string position)
        {
            Id = id;
            Name = name;
            Position = position;
        }
    }

    public enum AccountType
    {
        Checking,       // Текущий
        Savings,        // Сберегательный  
        Corporate       // Корпоративный
    }

    public class Account
    {
        public int Id { get; set; }
        public Customer Owner { get; set; }
        public string AccountNumber { get; set; }
        public AccountType Type { get; set; }
        public decimal Balance { get; set; }
        public bool IsBlocked { get; set; }

        public Account(int id, Customer owner, string accountNumber, AccountType type, decimal balance)
        {
            Id = id;
            Owner = owner;
            AccountNumber = accountNumber;
            Type = type;
            Balance = balance;
            IsBlocked = false;
        }
    }

    public class Transaction
    {
        public int Id { get; set; }
        public Account From { get; set; }
        public Account To { get; set; }
        public decimal Amount { get; set; }
        public string Note { get; set; }
        public DateTime Created { get; set; }

        public Transaction(int id, Account from, Account to, decimal amount, string note)
        {
            Id = id;
            From = from;
            To = to;
            Amount = amount;
            Note = note;
            Created = DateTime.Now;
        }
    }

    public class Appointment
    {
        public int Id { get; set; }
        public Employee Employee { get; set; }
        public Customer Client { get; set; }
        public DateTime DateTime { get; set; }
        public string Notes { get; set; }

        public Appointment(int id, Employee employee, Customer client, DateTime dateTime, string notes = "")
        {
            Id = id;
            Employee = employee;
            Client = client;
            DateTime = dateTime;
            Notes = notes;
        }
    }

    public class TransactionResult
    {
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }

        public static TransactionResult Success() => new TransactionResult { IsSuccess = true };
        public static TransactionResult Failure(string error) => new TransactionResult { IsSuccess = false, ErrorMessage = error };
    }
}