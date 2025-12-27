using System.Text.RegularExpressions;

namespace Contact
{
    public class Program
    {
        public static bool checkNumber(string number)
        {
            if (!Regex.IsMatch(number, @"^\+994\d{9,}$"))
            {
                Console.WriteLine($"The {number} is not valid!");
                return false;
            }    
          return true;
        }
        public static void ShowContacts(params string[][] contacts)
        {
            string contactOutput = "";
            string result = "";
            for (int j = 0; j < contacts[0].Length; j++)
            {
                result = "";

                for (int i = 0; i < contacts.Length; i++)
                {
                    switch (i)
                    {
                        case 0:
                            contactOutput += $"Number: \t{contacts[i][j]}\n";
                            break;
                        case 1:
                            contactOutput += $"Name: \t\t{contacts[i][j]}\n";
                            break;
                        case 2:
                            contactOutput += $"ID: \t\t{contacts[i][j]}\n\n";
                            break;
                    }

                    
                }

                result += $"~~~~~~~~~~~\n{contactOutput}~~~~~~~~~\n";
            }
            Console.WriteLine(result);

        }



        public static void AddContact(string[][] main)
        {
            bool rightNumber = false;
            
            while (!rightNumber)
            {
                Console.WriteLine("Enter number:");
                string number = Console.ReadLine();

                if (checkNumber(number))
                {
                    Array.Resize(ref main[0], main[0].Length + 1);
                    main[0][main[0].Length - 1] = number;

                    Console.WriteLine("Enter name:");
                    string name = Console.ReadLine();
                    Array.Resize(ref main[1], main[1].Length + 1);
                    main[1][main[1].Length - 1] = name;

                    Random random = new Random();
                    Array.Resize(ref main[2], main[2].Length + 1);
                    main[2][main[2].Length - 1] = random.Next().ToString();

                    rightNumber = true;
                }
            }
        }

        public static void Main(string[] args)
        {
            Random random = new Random();
            string id1 = random.Next().ToString();
            string id2 = random.Next().ToString();
            string id3 = random.Next().ToString();
            string id4 = random.Next().ToString();

            string[][] contacts = new string[3][];

            contacts[0] = new string[] { "+994504801601", "+994503745612", "+994513942485" };
            contacts[1] = new string[] { "Nicat", "Vusal", "Seyyad" };
            contacts[2] = new string[] { id1, id2, id3};

            bool rightChoice = false;

            while (!rightChoice)
            {
            a:
                Console.WriteLine("~~Contacts~~\n\n1. Show all contacts.\n2. Add contacts.");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        rightChoice = true;
                        ShowContacts(contacts);
                        goto a;
                    case "2":
                        rightChoice = true;
                        AddContact(contacts);
                        goto a;
                    //break;
                    default:
                        Console.WriteLine("Choose right option:");
                        break;
                }
            }
        }
    }
}
