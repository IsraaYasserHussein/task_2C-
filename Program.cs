namespace Task_2
{
    public class BankAccount
    {
        //Constant field
        public const string BankCode = "BNK001";

        //Readonly field (set only once in constructor)
        public readonly DateTime CreatedDate;

        //Private fields
        private int _accountNumber;
        private string _fullName;
        private string _nationalID;
        private string _phoneNumber;
        private string _address;
        private decimal _balance;


        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full_name cannot be empty");
                _fullName = value;
            }
        }

        public string NationalID
        {
            get => _nationalID;
            set
            {
                if (!IsValidNationalID(value))
                    throw new ArgumentException("National ID must be exactly 14 digits");
                _nationalID = value;
            }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (!IsValidPhoneNumber(value))
                    throw new ArgumentException("Phone number must start with '01' and be 11 digits long.");
                _phoneNumber = value;
            }
        }

        public string Address
        {
            get => _address;
            set => _address = value; // Optional, no validation
        }

        public decimal Balance
        {
            get => _balance;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Balance cannot be negative.");
                _balance = value;
            }
        }

        // Constructors
        //Default constructor
        public BankAccount()
        {
            CreatedDate = DateTime.Now;
            _accountNumber = 0;
            FullName = "Unknown";
            NationalID = "00000000000000";
            PhoneNumber = "01000000000";
            Address = "N/A";
            Balance = 0;
        }

        // 2️⃣ Parameterized constructor
        public BankAccount(string fullName, string nationalID, string phoneNumber, string address, decimal balance)
        {
            CreatedDate = DateTime.Now;
            _accountNumber = new Random().Next(1000, 9999); // Temporary random number
            FullName = fullName;
            NationalID = nationalID;
            PhoneNumber = phoneNumber;
            Address = address;
            Balance = balance;
        }

        //Overloaded constructor (no balance, set to 0)
        public BankAccount(string fullName, string nationalID, string phoneNumber, string address)
            : this(fullName, nationalID, phoneNumber, address, 0) { }

      
        // Methods

        public void ShowAccountDetails()
        {
            Console.WriteLine("===== Account Details =====");
            Console.WriteLine($"Bank Code: {BankCode}");
            Console.WriteLine($"Account Number: {_accountNumber}");
            Console.WriteLine($"Full Name: {FullName}");
            Console.WriteLine($"National ID: {NationalID}");
            Console.WriteLine($"Phone Number: {PhoneNumber}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"Balance: {Balance} EGP");
            Console.WriteLine($"Created Date: {CreatedDate}");
            Console.WriteLine("===========================");
        }

        public bool IsValidNationalID(string id)
        {
            return !string.IsNullOrEmpty(id) && id.Length == 14 && long.TryParse(id, out _);
        }

        public bool IsValidPhoneNumber(string phone)
        {
            return !string.IsNullOrEmpty(phone) && phone.Length == 11 && phone.StartsWith("01") && long.TryParse(phone, out _);
        }
    }

    public class Program
    {
        public static void Main()
        {
            //Object 1 using parameterized constructor
            BankAccount acc1 = new BankAccount(
                "Israa Yasser",
                "12345678901234",
                "01208786642",
                "Cairo,Egypt",
                5000
            );

            //Object 2 using overloaded constructor (balance = 0)
            BankAccount acc2 = new BankAccount(
                "Basmala Adel",
                "98765432109876",
                "01234567890",
                "Cairo,Egypt"
            );

            // Display details
            acc1.ShowAccountDetails();
            acc2.ShowAccountDetails();
        }
    }

}