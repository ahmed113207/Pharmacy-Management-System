using System;
using System.Text;
/*
 * Ibrahim Amr : Program class, main method, and login system.
 * Ahmed Tarek : Medicine, PrescriptionMedicine, OTCMedicine classes.
 * Ahmed Ibrahim : supplier Class.
 * Ibram Sameh : StockRecord Class.
 * Ahmed Shaban : Record ,supplierRecord Class.
 */
// PSMS : Pharmacy Storage Management System
namespace Pharmacy_Storage_management
{
    public abstract class Medicine
    {
        private static int nextId = 1;
        private int id;
        private string name;
        private string category;
        private decimal price;
        private DateOnly expiryDate;   // DateOnly == variable type for dateonly without time
        private string companyname;
        public Medicine(string name, string category, decimal price, DateOnly expiryDate, string companyname) //param  const to enter data to class
        {
            this.id = nextId++;
            this.name = name;
            this.category = category;
            this.price = price;
            this.expiryDate = expiryDate;
            this.companyname = companyname;
        }
        // Getters and Setters
        public int GetId() { return id; }
        public void SetId(int id) { this.id = id; }
        public string GetName() { return name; }
        public void SetName(string name) { this.name = name; }
        public string GetCategory() { return category; }
        public void SetCategory(string category) { this.category = category; }
        public decimal GetPrice() { return price; }
        public void SetPrice(decimal price) { this.price = price; }
        public DateOnly GetExpiryDate() { return expiryDate; }
        public void SetExpiryDate(DateOnly expiryDate) { this.expiryDate = expiryDate; }
        public string Getcompanyname() { return companyname; }
        public void Setcompanyname(string companyname) { this.companyname = companyname; }
        public bool IsExpired()  // true == expired && false == valid
        {
            return expiryDate < DateOnly.FromDateTime(DateTime.Today); //DateTime.Today >>> date of today  && DateOnly.FromDateTime() >>> make date without time
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine("ID: " + id + " | Name: " + name + " | Category: " + category);
            Console.WriteLine("Price: " + price);
            Console.WriteLine("Expiry Date: " + expiryDate.ToShortDateString()); // ToShortDateString() >>> change date to string 
            Console.WriteLine("Company name is " + companyname);
        }
        public override string ToString()
        {
            return $"ID: {id} | Name: {name} | Category: {category}";
        }
    }
    // Subclass 1 
    public class PrescriptionMedicine : Medicine // Doctor's note required
    {

        public PrescriptionMedicine(string name, string category, decimal price, DateOnly expiryDate, string companyname)
            : base(name, category, price, expiryDate, companyname) // send to parent (Medicine)
        {
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();  // compile parent func first then ths child one
            Console.WriteLine("Doctor's note required");
        }
    }
    // Subclass 2
    public class OTCMedicine : Medicine
    {
        private bool requiresAgeCheck;

        public OTCMedicine(string name, string category, decimal price, DateOnly expiryDate, string companyname, bool requiresAgeCheck)
            : base(name, category, price, expiryDate, companyname) // send to parent (Medicine)
        {
            this.requiresAgeCheck = requiresAgeCheck;
        }

        // Getter and Setter
        public bool GetRequiresAgeCheck() { return requiresAgeCheck; }
        public void SetRequiresAgeCheck(bool requiresAgeCheck) { this.requiresAgeCheck = requiresAgeCheck; }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); // compile parent func first then ths child one
            Console.WriteLine("Type: OTC Medicine | Age Check Required: " + requiresAgeCheck);
        }
    }
    public class StockRecord // Current stock
    {
        private Medicine medicine; // create object from class (Medicine)
        private int quantity;
        private int minThreshold;

        public StockRecord(Medicine medicine, int quantity, int minThreshold) // param.  const.
        {
            this.medicine = medicine;
            this.quantity = quantity;
            this.minThreshold = minThreshold; // min quantity must be in stock
        }
        // getter setter
        public Medicine GetMedicine() { return medicine; }
        public void SetMedicine(Medicine medicine) { this.medicine = medicine; }
        public int GetQuantity() { return quantity; }
        public void SetQuantity(int quantity) { this.quantity = quantity; }
        public int GetMinThreshold() { return minThreshold; }
        public void SetMinThreshold(int minThreshold) { this.minThreshold = minThreshold; }

        public bool IsLowStock() // true == short 
        {
            return quantity <= minThreshold;
        }
        public void Displayinfo()
        {
            Console.WriteLine("Quantity in storage = " + quantity + "| Minimum allowed = " + minThreshold);
        }

    }
    public class Supplier
    {
        private static int nextId = 1;

        private int supplierId;
        private string companyName = "";
        private string contactPerson = "";
        private string phoneNumber = "";
        private string email = "";
        private string address = "";

        public Supplier()
        {
            supplierId = nextId++;
        }

        public Supplier(string companyName, string contactPerson, string phoneNumber, string email, string address) // parametrized cons.
        {
            supplierId = nextId++;

            SetCompanyName(companyName);
            SetContactPerson(contactPerson);
            SetPhoneNumber(phoneNumber);
            SetEmail(email);
            SetAddress(address);
        }

        public int GetSupplierId()     // get  id
        {
            return supplierId;
        }

        public void SetSupplierId(int value)      // set id 
        {
            supplierId = value;
        }

        public string GetCompanyName()     // get company 
        {
            return companyName;
        }

        public void SetCompanyName(string value)           // set company 
        {
            if (value == null || value == "")
            {
                Console.WriteLine("Company name cannot be empty.");
            }
            else { companyName = value; }
        }

        public string GetContactPerson()         // get contact pr
        {
            return contactPerson;
        }

        public void SetContactPerson(string value)   // set contact pr
        {
            if (value == null || value == "")
            {
                Console.WriteLine("Contact Person name cannot be empty.");
            }
            else { contactPerson = value; }
        }

        public string GetPhoneNumber()        // get phone
        {
            return phoneNumber;
        }

        public void SetPhoneNumber(string value)   // set phone
        {
            if (value == null || value == "")
            {
                Console.WriteLine("Phone Number cannot be empty.");
            }
            else { phoneNumber = value; }
        }

        public string GetEmail()           // get email
        {
            return email;
        }

        public void SetEmail(string value)     // set email
        {
            if (value == null || value == "")
            {
                Console.WriteLine("Email cannot be empty.");
            }
            else { email = value; }
        }

        public string GetAddress()     // get add
        {
            return address;
        }

        public void SetAddress(string value)    // set add
        {
            if (value == null || value == "")
            {
                Console.WriteLine("Address cannot be empty.");
            }
            else { address = value; }
        }

        public override string ToString()           // display all
        {
            return $"[{GetSupplierId()}] {GetCompanyName()} | " +
                   $"Contact: {GetContactPerson()} | Phone: {GetPhoneNumber()} | " +
                   $"Email: {GetEmail()} | Address: {GetAddress()}";
        }
    }
    public class Record // Transaction history
    {
        private Medicine medicine; // create object from class (Medicine)
        private int quantity;
        private DateOnly date;
        public Record(Medicine medicine, int quantity, DateOnly date)
        {
            this.medicine = medicine;
            this.quantity = quantity;
            this.date = date;
        }
        public Medicine GetMedicine() { return medicine; }
        public void SetMedicine(Medicine medicine) { this.medicine = medicine; }
        public int GetQuantity() { return quantity; }
        public void SetQuantity(int quantity) { this.quantity = quantity; }
        public DateOnly GetDate() { return date; }
        public void SetDate(DateOnly date) { this.date = date; }
        public void DisplayRecord()
        {
            Console.WriteLine($"Medicine: {medicine.GetName()} | Quantity: {quantity} | Date: {date.ToShortDateString()}");
        }
    }
    public class Supplier_Record
    {
        private Supplier supplier;
        private List<Record> transactions; // its size is changable 
        public Supplier_Record(Supplier supplier) // param. const.
        {
            this.supplier = supplier;
            this.transactions = new List<Record>();
        }
        // getter setter
        public Supplier GetSupplier() { return supplier; }
        public void SetSupplier(Supplier supplier) { this.supplier = supplier; }
        public void AddTransaction(Record transaction) { transactions.Add(transaction); } // add one tran. to tran. list 
        public List<Record> GetTransactions() { return transactions; }
        public Medicine GetMedicine()
        {
            if (transactions.Count > 0) // return med. related to trans.
            {
                foreach (Record transaction in transactions)
                {
                    return transaction.GetMedicine();
                }
            }
            return null;
        }
        public void DisplayTransactions() // print all trans.
        {
            Console.WriteLine($"Transactions for Supplier: {supplier.GetCompanyName()}");
            foreach (Record transaction in transactions)
            {
                transaction.DisplayRecord();
            }
        }
    }
    class Program
    {
        public static void RemoveMedicine(Medicine medicine) // remove medicine and its stored data
        {
            stockRecords.RemoveAll(sr => sr.GetMedicine() == medicine);
            sales.RemoveAll(s => s.GetMedicine() == medicine);
            Supplier_Record supplierRecord = supplierRecords.Find(sr => sr.GetSupplier().GetCompanyName() == medicine.Getcompanyname());
            if (supplierRecord != null)
            {
                supplierRecord.GetTransactions().RemoveAll(t => t.GetMedicine() == medicine);
            }
            medicines.Remove(medicine);
        }
        public static Supplier AddnewSupplier(string companyName) // add new supplier 
        {
            Console.WriteLine($"Adding a new supplier: {companyName}");
            Console.Write("Enter contact person: ");
            string contactPerson = Console.ReadLine();
            Console.Write("Enter phone number: ");
            string phoneNumber = Console.ReadLine();
            Console.Write("Enter email: ");
            string email = Console.ReadLine();
            Console.Write("Enter address: ");
            string address = Console.ReadLine();
            Supplier newSupplier = new Supplier(companyName, contactPerson, phoneNumber, email, address); // create ob from class (supplier)
            suppliers.Add(newSupplier); // add new one to suppliers list
            return newSupplier;// return supplier to function that ask to create it 
        }
        public static string SelectCategory()
        {
            Console.WriteLine("Choose category: ");
            Console.WriteLine("--------------------------");
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }
            Console.WriteLine("--------------------------");
            Console.WriteLine("Or Type a new category name to add it to the list.");
            Console.Write("> ");
            string newCategoryChoice = Console.ReadLine(); // create new category 
            if (int.TryParse(newCategoryChoice, out int newCategoryIndex) && newCategoryIndex >= 1 && newCategoryIndex <= categories.Count)
            {
                return categories[newCategoryIndex - 1];
            }
            else
            {
                categories.Add(newCategoryChoice);
                return newCategoryChoice;
            }
        }
        public static Supplier SelectSupplier()
        {
            Console.WriteLine("Choose supplier: ");
            Console.WriteLine("--------------------------");
            for (int i = 0; i < suppliers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {suppliers[i].GetCompanyName()}");
            }
            Console.WriteLine("--------------------------");
            Console.WriteLine("Or Type a new supplier name to add it to the list.");
            Console.Write("> ");
            string newSupplierChoice = Console.ReadLine(); // create new supplier
            if (int.TryParse(newSupplierChoice, out int newSupplierIndex) && newSupplierIndex >= 1 && newSupplierIndex <= suppliers.Count)
            {
                return suppliers[newSupplierIndex - 1];
            }
            else
            {
                Console.Clear(); // clear console page 
                return AddnewSupplier(newSupplierChoice);
            }
        }
        internal static List<string> usernames = new List<string> { "Ibrahim", "Ibram", "Ahmed" };
        internal static List<string> passwords = new List<string> { "a0b1c2", "12345", "00000" };
        public static List<string> categories = new List<string> { "Pills", "Cream", "Gel" };
        internal static List<Supplier> suppliers = new List<Supplier> // create list"like array " from class (Supplier) 
        {
            new Supplier("Eva","Ahmed","01112566544","Ahmed.1998@gmail.com","Mansoura")
        };
        internal static List<Medicine> medicines = new List<Medicine>
        {
            new OTCMedicine("pandol", categories[0],50, new DateOnly(2026,12,3), suppliers[0].GetCompanyName(), false),
            new PrescriptionMedicine("tramadol", categories[0], 250, new DateOnly(2028,12,30), suppliers[0].GetCompanyName()),
            new OTCMedicine("Mebo",categories[1], 70, new DateOnly(2029,5,12), suppliers[0].GetCompanyName(),false)
        };
        internal static List<StockRecord> stockRecords = new List<StockRecord>
        {
            new StockRecord(medicines[0], 30, 40),
            new StockRecord(medicines[1],5,10),
            new StockRecord(medicines[2],100,20)
        };
        //this list will store the records of transactions with suppliers
        internal static List<Supplier_Record> supplierRecords = new List<Supplier_Record>
        {
            new Supplier_Record(suppliers[0])
        };
        //this list will store records of sales transactions with customers
        internal static List<Record> sales = new List<Record>
        {
            new Record(medicines[0], 10, new DateOnly(2023,12,31))
        };
        static void Main(string[] args)
        {
            supplierRecords[0].AddTransaction(new Record(medicines[0], 50, new DateOnly(2023, 12, 1)));
            Console.WriteLine("Welcome to the PSMS!");
            bool isAuthenticated = false; // This variable can be used to track authentication status
        Askagain: // if authentication failed
            Console.WriteLine("Please enter your username and password or type 'exit' to quit:");
            Console.Write("> ");
            string login_details = Console.ReadLine();
            if (login_details == "exit") { }
            else
            {
                string[] parts = login_details.Trim().Split((char[]?)null, 2, StringSplitOptions.RemoveEmptyEntries); // split username and password && Trim() == remove spaces
                if (parts.Length < 2)
                {
                    Console.Clear();
                    Console.WriteLine("Error: enter both username and passwrod");
                    goto Askagain; // return from Askagain
                }
                else
                {
                    string username = parts[0];
                    string password = parts[1];
                    for (int i = 0; i < usernames.Count; i++)
                    {
                        if (usernames[i] == username)
                        {
                            if (passwords[i] == password)
                            {
                                isAuthenticated = true;
                                break;
                            }
                        }
                        if (i == usernames.Count - 1) // username password not on list
                        {
                            Console.Clear();
                            Console.WriteLine("username or password is incorrect. Please try again");
                            goto Askagain;
                        }
                    }
                }
            }
            Console.Clear();
            while (isAuthenticated)
            {   // print options on program
                Console.WriteLine("Please choose an option:");
                Console.WriteLine("1. View storage");
                Console.WriteLine("2. Medicine and supplier management");
                Console.WriteLine("3. Search for item in storage");
                Console.WriteLine("4. Records Management");
                Console.WriteLine("5. Add a new user");
                Console.WriteLine("6. Logout");
                Console.WriteLine("7. Exit");
                Console.Write("> ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        // Logic to view storage
                        Console.Clear();
                        Console.WriteLine("Viewing storage...");
                        for (int i = 0; i < medicines.Count; i++)
                        {
                            if (medicines[i].IsExpired())
                            {
                                Console.WriteLine("**WARNING** The " + medicines[i].GetName() + " is expired. DO NOT SELL ANY. Order a new shipment from " + medicines[i].Getcompanyname());
                                Console.WriteLine("==========================================");
                            }
                        }
                        for (int i = 0; i < stockRecords.Count; i++)
                        {
                            if (stockRecords[i].GetQuantity() <= stockRecords[i].GetMinThreshold())
                            {
                                if (medicines[i].IsExpired()) continue;
                                else
                                {
                                    Console.WriteLine("Alert The " + medicines[i].GetName() + " is about to run out. Order a new shipmet from " + medicines[i].Getcompanyname());
                                    Console.WriteLine("==========================================");
                                }
                            }
                        }
                        for (int i = 0; i < medicines.Count; i++)
                        {
                            medicines[i].DisplayInfo();
                            stockRecords[i].Displayinfo();
                            Console.WriteLine("========================================");
                        }
                        Console.WriteLine("Press enter to return to main menu");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                    case "2":
                        // Logic for medicine and supplier management
                        Console.Clear();
                        while (true)
                        {    // options 
                            Console.WriteLine("-Medicine and supplier management-");
                            Console.WriteLine("Please choose an option:");
                            Console.WriteLine("1. Add a new medicine");
                            Console.WriteLine("2. Update a medicine");
                            Console.WriteLine("3. Remove a medicine");
                            Console.WriteLine("4. View suppliers");
                            Console.WriteLine("5. Add/Update a supplier");
                            Console.WriteLine("6. Remove a supplier");
                            Console.WriteLine("B. Back to main menu");
                            Console.Write("> ");
                            string choice2 = Console.ReadLine();
                            switch (choice2)
                            {
                                case "1":
                                    // Logic to add a new medicine
                                    Console.Clear();
                                    Console.WriteLine("Adding a new medicine...");
                                    Console.WriteLine("Please enter the new medicine name:");
                                    Console.WriteLine("Or type 'B' to go back to the management menu.");
                                    Console.Write("> ");
                                    string name = Console.ReadLine();
                                    if (name.ToUpper() == "B") { Console.Clear(); break; }
                                    string selectedCategory = SelectCategory();
                                    Console.WriteLine("Please enter the new medicine price:");
                                    Console.Write("> ");
                                    decimal newMedicinePrice = decimal.Parse(Console.ReadLine());
                                    bool isValidDate = false;
                                    DateOnly newMedicineExpiryDate2 = DateOnly.MinValue;
                                    while (!isValidDate)
                                    {
                                        Console.WriteLine("Please enter the new medicine expiry date (yyyy-MM-dd):");
                                        Console.Write("> ");
                                        isValidDate = DateOnly.TryParse(Console.ReadLine(), out newMedicineExpiryDate2);
                                        if (!isValidDate)
                                        {
                                            Console.WriteLine("Invalid date format. Please enter the date in yyyy-MM-dd format.");
                                        }
                                    }
                                    Supplier newMedicineSupplier = SelectSupplier();
                                    Console.WriteLine("Please enter the new medicine's Stock threshold:");
                                    Console.Write("> ");
                                    int newMedicineStockThreshold = int.Parse(Console.ReadLine());
                                    Console.WriteLine("Is this medicine a prescription medicine? (y/n)");
                                    string isPrescription = Console.ReadLine();
                                    if (isPrescription.ToLower() == "y") //   ToLower() >>>>> change answer to small
                                    {
                                        PrescriptionMedicine newPrescriptionMedicine = new PrescriptionMedicine(name, selectedCategory, newMedicinePrice, newMedicineExpiryDate2, newMedicineSupplier.GetCompanyName());
                                        medicines.Add(newPrescriptionMedicine);
                                        stockRecords.Add(new StockRecord(newPrescriptionMedicine, 0, newMedicineStockThreshold));
                                    }
                                    else
                                    {
                                        Console.WriteLine("Does this OTC medicine require an age check? (y/n)");
                                        string requiresAgeCheckInput = Console.ReadLine();
                                        bool requiresAgeCheck = requiresAgeCheckInput.ToLower() == "y";
                                        OTCMedicine newOTCMedicine = new OTCMedicine(name, selectedCategory, newMedicinePrice, newMedicineExpiryDate2, newMedicineSupplier.GetCompanyName(), requiresAgeCheck);
                                        medicines.Add(newOTCMedicine);
                                        stockRecords.Add(new StockRecord(newOTCMedicine, 0, newMedicineStockThreshold));
                                    }
                                    Console.WriteLine($"{name} added successfully!");
                                    Console.WriteLine("Press enter to continue...");
                                    Console.ReadLine();
                                    Console.Clear();
                                    break;
                                case "2":
                                    // Logic to update a medicine
                                    Console.Clear();
                                    while (true)
                                    {
                                        Console.WriteLine("Please choose a medicine to update:");
                                        Console.WriteLine("--------------------------");
                                        for (int i = 0; i < medicines.Count; i++)
                                        {
                                            Console.WriteLine($"{i + 1}. {medicines[i].GetName()}");
                                        }
                                        Console.WriteLine($"B. Back to management menu");
                                        Console.Write("> ");
                                        string choice3 = Console.ReadLine();
                                        if (int.TryParse(choice3, out int medicineIndex) && medicineIndex >= 1 && medicineIndex <= medicines.Count)
                                        {
                                            Medicine selectedMedicine = medicines[medicineIndex - 1];
                                            // Logic to update the selected medicine
                                            Console.Clear();
                                            while (true)
                                            {
                                                Console.WriteLine($"Updating {selectedMedicine.GetName()}...");
                                                selectedMedicine.DisplayInfo();
                                                Console.WriteLine("Please choose an attribute to update:");
                                                Console.WriteLine("--------------------------");
                                                Console.WriteLine("1. Name");
                                                Console.WriteLine("2. Category");
                                                Console.WriteLine("3. Price");
                                                Console.WriteLine("4. Expiry Date");
                                                Console.WriteLine("5. Company Name");
                                                Console.WriteLine("6. Minimum Threshold");
                                                Console.WriteLine("B. Back to medicine selection");
                                                Console.Write("> ");
                                                string choice4 = Console.ReadLine();
                                                switch (choice4)
                                                {
                                                    case "1":
                                                        Console.Clear();
                                                        Console.Write("Enter new name: ");
                                                        string newName = Console.ReadLine(); // store answer in newNama
                                                        selectedMedicine.SetName(newName); // updare name of selectedMedicine
                                                        Console.WriteLine("Name updated successfully!");
                                                        Console.WriteLine("Press enter to continue...");
                                                        Console.ReadLine();
                                                        Console.Clear();
                                                        break;
                                                    case "2":
                                                        Console.Clear();
                                                        string selectedCategory2 = SelectCategory();
                                                        selectedMedicine.SetCategory(selectedCategory2);
                                                        Console.WriteLine("Category updated successfully!");
                                                        Console.WriteLine("Press enter to continue...");
                                                        Console.ReadLine();
                                                        Console.Clear();
                                                        break;
                                                    case "3":
                                                        Console.Clear();
                                                        Console.Write("Enter new price: ");
                                                        decimal newPrice = decimal.Parse(Console.ReadLine());
                                                        selectedMedicine.SetPrice(newPrice);
                                                        Console.WriteLine("Price updated successfully!");
                                                        Console.WriteLine("Press enter to continue...");
                                                        Console.ReadLine();
                                                        Console.Clear();
                                                        break;
                                                    case "4":
                                                        Console.Clear();
                                                        bool isValidDate2 = false;
                                                        DateOnly newExpiryDate = DateOnly.MinValue;
                                                        while (!isValidDate2)
                                                        {
                                                            Console.WriteLine("Enter new expiry date (yyyy-MM-dd): ");
                                                            Console.Write("> ");
                                                            isValidDate2 = DateOnly.TryParse(Console.ReadLine(), out newExpiryDate);
                                                            if (!isValidDate2)
                                                            {
                                                                Console.Clear();
                                                                Console.WriteLine("Invalid date format. Please enter the date in yyyy-MM-dd format.");
                                                            }
                                                        }
                                                        selectedMedicine.SetExpiryDate(newExpiryDate);
                                                        Console.WriteLine("Expiry date updated successfully!");
                                                        Console.WriteLine("Press enter to continue...");
                                                        Console.ReadLine();
                                                        Console.Clear();
                                                        break;
                                                    case "5":
                                                        Console.Clear();
                                                        Supplier selectedSupplier3 = SelectSupplier();
                                                        selectedMedicine.Setcompanyname(selectedSupplier3.GetCompanyName());
                                                        Console.Clear();

                                                        break;
                                                    case "6":
                                                        Console.Clear();
                                                        Console.Write("Enter new minimum threshold: ");
                                                        int newMinThreshold = int.Parse(Console.ReadLine());
                                                        StockRecord stockRecord = stockRecords.Find(sr => sr.GetMedicine() == selectedMedicine); // search in StockRecord for stock of selected medicine
                                                        if (stockRecord != null)
                                                        {
                                                            stockRecord.SetMinThreshold(newMinThreshold);
                                                            Console.WriteLine("Minimum threshold updated successfully!");
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine("Error: Stock record not found for the selected medicine.");
                                                        }
                                                        Console.WriteLine("Press enter to continue...");
                                                        Console.ReadLine();
                                                        Console.Clear();
                                                        break;
                                                    default:
                                                        Console.Clear();
                                                        if (choice4.ToUpper() != "B") { Console.WriteLine("Invalid option. Please try again."); } // Back to main menu
                                                        break;
                                                }
                                                if (choice4.ToUpper() == "B") { break; }
                                            }
                                        }
                                        else if (choice3.ToUpper() == "B")
                                        {
                                            Console.Clear();
                                            break; // Back to update menu
                                        }
                                        else
                                        {
                                            Console.Clear();
                                            Console.WriteLine("Invalid option. Please try again.");
                                        }
                                    }
                                    Console.Clear();
                                    break;
                                case "3":
                                    // Logic to remove a medicine
                                    Console.Clear();
                                    while (true)
                                    {
                                        Console.WriteLine("Please choose a medicine to remove:");
                                        Console.WriteLine("--------------------------");
                                        for (int i = 0; i < medicines.Count; i++) Console.WriteLine($"{i + 1}. {medicines[i].GetName()}");
                                        Console.WriteLine($"B. Back to management menu");
                                        Console.Write("> ");
                                        string choice4 = Console.ReadLine();
                                        if (int.TryParse(choice4, out int medicineIndex) && medicineIndex >= 1 && medicineIndex <= medicines.Count)
                                        {
                                            Medicine selectedMedicine = medicines[medicineIndex - 1];
                                            RemoveMedicine(selectedMedicine);
                                            Console.WriteLine($"Medicine {selectedMedicine.GetName()} removed successfully!");
                                            Console.WriteLine("Press enter to continue...");
                                            Console.ReadLine();
                                            Console.Clear();
                                        }
                                        else if (choice4.ToUpper() == "B") break; // Back to management menu
                                        else
                                        {
                                            Console.Clear();
                                            Console.WriteLine("Invalid option. Please try again.");
                                        }
                                    }
                                    Console.Clear();
                                    break;
                                case "4":
                                    // Logic to view suppliers
                                    Console.Clear();
                                    Console.WriteLine("Viewing suppliers...");
                                    for (int i = 0; i < suppliers.Count; i++)
                                    {
                                        var SB = new StringBuilder();
                                        Console.WriteLine(suppliers[i].ToString());
                                        for (int j = 0; j < medicines.Count; j++)
                                        {
                                            if (medicines[j].Getcompanyname() == suppliers[i].GetCompanyName())
                                            {
                                                SB.Append(medicines[j].GetName() + ", ");       // add medicine with its supplier
                                            }
                                        }
                                        Console.WriteLine("Medicines supplied: " + SB.ToString().TrimEnd(',', ' ')); // TrimEnd() >>> remove "," and spaces
                                        Console.WriteLine("==========================================");
                                    }
                                    Console.WriteLine("Press enter to return to main menu");
                                    Console.ReadLine();
                                    Console.Clear();
                                    break;
                                case "5":
                                    // Logic to add/update a supplier
                                    Console.Clear();
                                    while (true)
                                    {
                                        Console.WriteLine("Type B if you wish to go back, press enter if you wish to continue");
                                        string choice3 = Console.ReadLine();
                                        if (choice3.ToUpper() == "B") break;
                                        Supplier selectedsupplier4 = SelectSupplier();
                                        Console.Clear();
                                        while (true)
                                        {
                                            Console.WriteLine($"Updating {selectedsupplier4.GetCompanyName()}...");
                                            Console.WriteLine(selectedsupplier4.ToString());
                                            StringBuilder SB = new StringBuilder();
                                            for (int j = 0; j < medicines.Count; j++)
                                            {
                                                if (medicines[j].Getcompanyname() == selectedsupplier4.GetCompanyName())
                                                {
                                                    SB.Append(medicines[j].GetName() + ", ");       // add medicine with its supplier
                                                }
                                            }
                                            Console.WriteLine("Medicines supplied: " + SB.ToString().TrimEnd(',', ' ')); // TrimEnd() >>> remove "," and spaces
                                            Console.WriteLine("==========================================");
                                            Console.WriteLine("Please choose an attribute to update:");
                                            Console.WriteLine("--------------------------");
                                            Console.WriteLine("1. Company Name");
                                            Console.WriteLine("2. Contact Person");
                                            Console.WriteLine("3. Phone Number");
                                            Console.WriteLine("4. Email");
                                            Console.WriteLine("5. Address");
                                            Console.WriteLine("B. Back to supplier selection");
                                            Console.Write("> ");
                                            string choice4 = Console.ReadLine();
                                            switch (choice4)
                                            {
                                                case "1":
                                                    Console.Clear();
                                                    Console.Write("Enter new company name: ");
                                                    string newCompanyName = Console.ReadLine();
                                                    selectedsupplier4.SetCompanyName(newCompanyName);
                                                    Console.WriteLine("Company name updated successfully!");
                                                    Console.WriteLine("Press enter to continue...");
                                                    Console.ReadLine();
                                                    Console.Clear();
                                                    break;
                                                case "2":
                                                    Console.Clear();
                                                    Console.Write("Enter new contact person: ");
                                                    string newContactPerson = Console.ReadLine();
                                                    selectedsupplier4.SetContactPerson(newContactPerson);
                                                    Console.WriteLine("Contact person updated successfully!");
                                                    Console.WriteLine("Press enter to continue...");
                                                    Console.ReadLine();
                                                    Console.Clear();
                                                    break;
                                                case "3":
                                                    Console.Clear();
                                                    Console.Write("Enter new phone number: ");
                                                    string newPhoneNumber = Console.ReadLine();
                                                    selectedsupplier4.SetPhoneNumber(newPhoneNumber);
                                                    Console.WriteLine("Phone number updated successfully!");
                                                    Console.WriteLine("Press enter to continue...");
                                                    Console.ReadLine();
                                                    Console.Clear();
                                                    break;
                                                case "4":
                                                    Console.Clear();
                                                    Console.Write("Enter new email: ");
                                                    string newEmail = Console.ReadLine();
                                                    selectedsupplier4.SetEmail(newEmail);
                                                    Console.WriteLine("Email updated successfully!");
                                                    Console.WriteLine("Press enter to continue...");
                                                    Console.ReadLine();
                                                    Console.Clear();
                                                    break;
                                                case "5":
                                                    Console.Clear();
                                                    Console.Write("Enter new address: ");
                                                    string newAddress = Console.ReadLine();
                                                    selectedsupplier4.SetAddress(newAddress);
                                                    Console.WriteLine("Address updated successfully!");
                                                    Console.WriteLine("Press enter to continue...");
                                                    Console.ReadLine();
                                                    Console.Clear();
                                                    break;
                                                default:
                                                    Console.Clear();
                                                    if (choice4.ToUpper() != "B") { Console.WriteLine("Invalid option. Please try again."); } // Back to main menu
                                                    break;
                                            }
                                            if (choice4.ToUpper() == "B") { break; } // Exit the inner loop after updating the supplier
                                        }

                                    }
                                    Console.Clear();
                                    break;
                                case "6":
                                    // Logic to remove a supplier
                                    Console.Clear();
                                    while (true)
                                    {
                                        Console.WriteLine("Please choose a supplier to remove:");
                                        Console.WriteLine("--------------------------");
                                        for (int i = 0; i < suppliers.Count; i++)
                                        {
                                            Console.WriteLine($"{i + 1}. {suppliers[i].GetCompanyName()}");
                                        }
                                        Console.WriteLine($"B. Back to management menu");
                                        Console.Write("> ");
                                        string choice3 = Console.ReadLine();
                                        if (int.TryParse(choice3, out int supplierIndex3) && supplierIndex3 >= 1 && supplierIndex3 <= suppliers.Count)
                                        {
                                            Supplier selectedSupplier3 = suppliers[supplierIndex3 - 1];
                                            for (int i = medicines.Count - 1; i >= 0; i--)
                                            {
                                                if (medicines[i].Getcompanyname() == selectedSupplier3.GetCompanyName())
                                                {
                                                    RemoveMedicine(medicines[i]);
                                                }
                                            }
                                            supplierRecords.RemoveAll(sr => sr.GetSupplier() == selectedSupplier3);
                                            suppliers.Remove(selectedSupplier3);
                                            Console.Clear();
                                            Console.WriteLine($"Supplier {selectedSupplier3.GetCompanyName()} removed successfully!");
                                            Console.WriteLine("Press enter to return to management menu");
                                            Console.ReadLine();
                                            Console.Clear();
                                            break; // Exit the inner loop after removing the supplier
                                        }
                                        else if (choice3.ToUpper() == "B")
                                        {
                                            break; // Back to management menu
                                        }
                                        else
                                        {
                                            Console.Clear();
                                            Console.WriteLine("Invalid option. Please try again.");
                                        }
                                    }
                                    Console.Clear();
                                    break;
                                default:
                                    Console.Clear();
                                    if (choice2.ToUpper() != "B") { Console.WriteLine("Invalid option. Please try again."); } // Back to main menu
                                    break;
                            }
                            if (choice2.ToUpper() == "B") { break; } // Exit the inner loop to return to main menu
                        }
                        Console.Clear();
                        break;
                    case "3":
                        // Logic to search for item in storage
                        Console.Clear();
                        Console.WriteLine("Storage search...");
                        while (true)
                        {
                            Console.WriteLine("Please enter the name of the medicine to search for:");
                            Console.WriteLine("Or type 'B' to go back to the main menu.");
                            Console.Write("> ");
                            string searchName = Console.ReadLine();
                            if (searchName.ToUpper() == "B") { Console.Clear(); break; } // bach to main menu
                            Medicine foundMedicine = medicines.Find(m => m.GetName().Equals(searchName, StringComparison.OrdinalIgnoreCase)); //find medicine in medicine list && OrdinalIgnoreCase >>> ignore uppercase lowercase char 
                            if (foundMedicine != null)
                            {
                                Console.Clear();
                                Console.WriteLine($"Medicine found: {foundMedicine.GetName()}");
                                foundMedicine.DisplayInfo(); // if medicine is found >> print all info about it 
                                StockRecord stockRecord = stockRecords.Find(sr => sr.GetMedicine() == foundMedicine);
                                if (stockRecord != null)
                                {
                                    stockRecord.Displayinfo();
                                }
                                else
                                {
                                    Console.WriteLine("Stock record not found for this medicine.");
                                }
                            }
                            else
                            {
                                Console.Clear();
                                Console.WriteLine($"Medicine '{searchName}' not found in storage.");
                            }
                            Console.WriteLine("Press enter to continue...");
                            Console.ReadLine();
                            Console.Clear();
                        }
                        break;
                    case "4":
                        // Logic for all records
                        Console.Clear();
                        while (true)
                        {
                            Console.WriteLine("-Records Management-");
                            Console.WriteLine("Please choose an option:");
                            Console.WriteLine("1. View supplier records");
                            Console.WriteLine("2. View sales records");
                            Console.WriteLine("3. Add a new transaction");
                            Console.WriteLine("B. Back to main menu");
                            Console.Write("> ");
                            string choice3 = Console.ReadLine();
                            switch (choice3)
                            {
                                case "1":
                                    // Logic to view supplier records
                                    Console.Clear();
                                    Console.WriteLine("Viewing supplier records...");
                                    for (int i = 0; i < supplierRecords.Count; i++)
                                    {
                                        supplierRecords[i].DisplayTransactions();
                                        Console.WriteLine("==========================================");
                                    }
                                    Console.WriteLine("Press enter to return to main menu");
                                    Console.ReadLine();
                                    Console.Clear();
                                    break;
                                case "2":
                                    // Logic to view sales records
                                    Console.Clear();
                                    Console.WriteLine("Viewing sales records...");
                                    for (int i = 0; i < sales.Count; i++)
                                    {
                                        sales[i].DisplayRecord();
                                        Console.WriteLine("==========================================");
                                    }
                                    Console.WriteLine("Press enter to return to main menu");
                                    Console.ReadLine();
                                    Console.Clear();
                                    break;
                                case "3":
                                    // Logic to add a new transaction
                                    Console.Clear();
                                    while (true)
                                    {
                                        Console.WriteLine("Adding a new transaction...");
                                        Console.WriteLine("--------------------------------------");
                                        Console.WriteLine("Please choose an option:");
                                        Console.WriteLine("1. Add a transaction for a supplier");
                                        Console.WriteLine("2. Add a sales transaction");
                                        Console.WriteLine("B. Back to supplier records menu");
                                        Console.Write("> ");
                                        string choice4 = Console.ReadLine();
                                        switch (choice4)
                                        {
                                            case "1":
                                                Console.Clear();
                                                while (true)
                                                {
                                                    Console.WriteLine("Adding a transaction for a supplier...");
                                                    Console.WriteLine("Please choose a supplier:");
                                                    for (int i = 0; i < suppliers.Count; i++)
                                                    {
                                                        Console.WriteLine($"{i + 1}. {suppliers[i].GetCompanyName()}");
                                                    }
                                                    Console.WriteLine($"B. Back to supplier records menu");
                                                    Console.Write("> ");
                                                    string choice5 = Console.ReadLine();
                                                    if (int.TryParse(choice5, out int supplierIndex) && supplierIndex >= 1 && supplierIndex <= suppliers.Count)
                                                    {
                                                        Supplier selectedSupplier = suppliers[supplierIndex - 1];
                                                        // Logic to add a transaction for the selected supplier
                                                        Console.Clear();
                                                        while (true)
                                                        {
                                                            Console.WriteLine($"Adding a transaction for {selectedSupplier.GetCompanyName()}...");
                                                            Console.WriteLine(" Please choose a medicine:");
                                                            for (int i = 0; i < medicines.Count; i++)
                                                            {
                                                                if (medicines[i].Getcompanyname() == selectedSupplier.GetCompanyName())
                                                                {
                                                                    Console.WriteLine($"{i + 1}. {medicines[i].GetName()}");
                                                                }
                                                            }
                                                            Console.WriteLine($"B. Back to supplier selection");
                                                            Console.Write("> ");
                                                            string choice6 = Console.ReadLine();
                                                            if (int.TryParse(choice6, out int medicineIndex) && medicineIndex >= 1 && medicineIndex <= medicines.Count)
                                                            {
                                                                Medicine selectedMedicine = medicines[medicineIndex - 1];
                                                                // Logic to add a transaction for the selected medicine
                                                                Console.Clear();
                                                                Console.WriteLine($"Adding a transaction for {selectedMedicine.GetName()}...");
                                                                Console.Write("Enter quantity: ");
                                                                int quantity = int.Parse(Console.ReadLine());
                                                                DateOnly date = DateOnly.FromDateTime(DateTime.Now); // add date of today in date 
                                                                Record newTransaction = new Record(selectedMedicine, quantity, date);
                                                                Supplier_Record supplierRecord = supplierRecords.Find(sr => sr.GetSupplier() == selectedSupplier);
                                                                if (supplierRecord != null)
                                                                {
                                                                    supplierRecord.AddTransaction(newTransaction);
                                                                    Console.WriteLine("Transaction added successfully!");
                                                                    int index = stockRecords.FindIndex(sr => sr.GetMedicine() == selectedMedicine);
                                                                    stockRecords[index].SetQuantity(stockRecords[index].GetQuantity() + quantity); // add new quantity to old one
                                                                    Console.WriteLine($"Updated stock for {selectedMedicine.GetName()}: {stockRecords[index].GetQuantity()}");
                                                                    Console.WriteLine("Press enter to continue...");
                                                                    Console.ReadLine();
                                                                    Console.Clear();
                                                                }
                                                                else // no transaction for supplier
                                                                {
                                                                    Supplier_Record newSupplierRecord = new Supplier_Record(selectedSupplier);
                                                                    supplierRecords.Add(newSupplierRecord);
                                                                    Console.WriteLine("Transaction added successfully!");
                                                                    int index = stockRecords.FindIndex(sr => sr.GetMedicine() == selectedMedicine);
                                                                    stockRecords[index].SetQuantity(stockRecords[index].GetQuantity() + quantity); // add new quantity to old one
                                                                    Console.WriteLine($"Updated stock for {selectedMedicine.GetName()}: {stockRecords[index].GetQuantity()}");
                                                                    Console.WriteLine("Press enter to continue...");
                                                                    Console.ReadLine();
                                                                    Console.Clear();
                                                                }
                                                            }
                                                            else if (choice6.ToUpper() == "B")
                                                            {
                                                                break; // Back to supplier selection
                                                            }
                                                            else
                                                            {
                                                                Console.Clear();
                                                                Console.WriteLine("Invalid option. Please try again.");
                                                            }
                                                        }

                                                        Console.Clear();
                                                        break; // Exit the inner loop after adding the transaction
                                                    }
                                                    else if (choice5.ToUpper() == "B")
                                                    {
                                                        Console.Clear();
                                                        break; // Back to supplier records menu
                                                    }
                                                    else
                                                    {
                                                        Console.Clear();
                                                        Console.WriteLine("Invalid option. Please try again.");
                                                    }
                                                }
                                                Console.Clear();
                                                break;
                                            case "2":
                                                // Logic to add a sales transaction
                                                Console.Clear();
                                                while (true)
                                                {
                                                    Console.WriteLine("Adding a sales transaction...");
                                                    Console.WriteLine("--------------------------------------");
                                                    Console.WriteLine("Please choose a medicine:");
                                                    for (int i = 0; i < medicines.Count; i++)
                                                    {
                                                        Console.WriteLine($"{i + 1}. {medicines[i].GetName()}");
                                                    }
                                                    Console.WriteLine($"B Back to the previous menu");
                                                    Console.Write("> ");
                                                    string choice7 = Console.ReadLine();
                                                    Console.Clear();
                                                    if (int.TryParse(choice7, out int medicineIndex) && medicineIndex >= 1 && medicineIndex <= medicines.Count)
                                                    {
                                                        Medicine selectedMedicine = medicines[medicineIndex - 1];
                                                        // Logic to add a sales transaction for the selected medicine
                                                        Console.Clear();
                                                        Console.WriteLine($"Adding a sales transaction for {selectedMedicine.GetName()}...");
                                                        Console.Write("Enter quantity: ");
                                                        int quantity = int.Parse(Console.ReadLine());
                                                        DateOnly date = DateOnly.FromDateTime(DateTime.Now);
                                                        Record newSalesTransaction = new Record(selectedMedicine, quantity, date); // creatr a new transactio without store it in sales list 
                                                        int index = stockRecords.FindIndex(sr => sr.GetMedicine() == selectedMedicine); //store stock record for medicine in index 
                                                        if ((stockRecords[index].GetQuantity() - quantity) >= 0 && !selectedMedicine.IsExpired()) // medicine in stock
                                                        {
                                                            stockRecords[index].SetQuantity(stockRecords[index].GetQuantity() - quantity);
                                                            sales.Add(newSalesTransaction); // add this transaction to sales list
                                                            Console.WriteLine("Sales transaction added successfully!");
                                                            Console.WriteLine($"Updated stock for {selectedMedicine.GetName()}: {stockRecords[index].GetQuantity()}");
                                                            Console.WriteLine("Press enter to continue...");
                                                            Console.ReadLine();
                                                            Console.Clear();
                                                        }
                                                        else if (selectedMedicine.IsExpired())
                                                        {
                                                            Console.WriteLine("Warning: This medicine is expired. Sales are not possible");
                                                            Console.WriteLine("Press enter to continue...");
                                                            Console.ReadLine();
                                                            Console.Clear();
                                                        }
                                                        else if ((stockRecords[index].GetQuantity() - quantity) < 0)
                                                        {
                                                            Console.WriteLine("Insufficient stock available.");
                                                            Console.WriteLine($"Current stock for {selectedMedicine.GetName()}: {stockRecords[index].GetQuantity()}");
                                                            Console.WriteLine("Press enter to continue...");
                                                            Console.ReadLine();
                                                            Console.Clear();
                                                        }
                                                    }
                                                    else if (choice7.ToUpper() == "B")
                                                    {
                                                        break; // Back to supplier records menu
                                                    }
                                                    else
                                                    {
                                                        Console.Clear();
                                                        Console.WriteLine("Invalid option. Please try again.");
                                                    }
                                                }

                                                break;
                                            default:
                                                Console.Clear();
                                                if (choice4.ToUpper() != "B") { Console.WriteLine("Invalid option. Please try again."); } // Back to main menu
                                                break;
                                        }
                                        if (choice4.ToUpper() == "B") { break; } // Exit the inner loop to return to supplier records menu
                                    }
                                    Console.Clear();
                                    break;
                                default:
                                    Console.Clear();
                                    if (choice3.ToUpper() != "B") { Console.WriteLine("Invalid option. Please try again."); } // Back to main menu
                                    break;
                            }
                            if (choice3.ToUpper() == "B") { break; } // Exit the inner loop to return to main menu
                        }
                        Console.Clear();
                        break;
                    case "5":
                        // Logic to add a new user
                        Console.Clear();
                        Console.WriteLine("Adding a new user...");
                        while (true)
                        {
                            Console.Clear();
                            Console.Write("Enter new username or type 'b' to return: ");
                            string newUsername = Console.ReadLine();
                            if (newUsername.ToUpper() == "B")
                            {
                                break;
                            }
                            if (usernames.Contains(newUsername)) // Contains() >>> check if variable already exists
                            {
                                Console.WriteLine("Username already exists. Please try again.");
                                continue;
                            }
                            Console.Write("Enter new password: ");
                            string newPassword = Console.ReadLine();
                            usernames.Add(newUsername);
                            passwords.Add(newPassword);
                            Console.WriteLine("New user added successfully!");
                            Console.WriteLine("Press enter to continue...");
                            Console.ReadLine();
                            Console.Clear();
                            break; // Exit the loop after adding the user
                        }
                        break;
                    case "6":
                        isAuthenticated = false; // Exit the loop and go to login prompt
                        Console.Clear();
                        Console.WriteLine("Logging out of the application. Goodbye!");
                        goto Askagain;
                    case "7":
                        isAuthenticated = false; // Exit the loop and end the program
                        Console.WriteLine("Exiting the application. Goodbye!");
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }
    }
}