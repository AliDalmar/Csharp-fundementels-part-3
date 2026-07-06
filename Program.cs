namespace Task 1
{
   
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("first number");
           double 1 = double.Prase(Console.ReadLine());
            Console.WriteLine("second number");
            double 2 = double.Prase(Console.ReadLine());
            
        }
    }
}

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number: ");
            double number = double.Parse(Console.ReadLine());

            double square = Math(number, 2);
            double root = Math(number);

            
            Console.WriteLine("Square Root: ");
        }
    }
}
namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter your full name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Uppercase: " + name.ToUpper());
            Console.WriteLine("Lowercase: " + name.ToLower());
            
        }
    }
}

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter free days: ");
            int days = int.Parse(Console.ReadLine());

            DateTime endDate = DateTime.Today.AddDays(days);

            Console.WriteLine(" Ends On: " + endDate.ToString("yyyy-MM-dd"));
        }
    }
}

namespace Task5
{
     
    
        static void Main(string[] args)
        {
            Console.Write("Enter exam result : ");
            double result  = double.Parse(Console.ReadLine());

            double equals = Math.Round(result);

            Console.WriteLine("Rounded Score: " + equals);

            if (equals >= 60)
            {
                Console.WriteLine("Result: Pass");
            }
            else
            {
                Console.WriteLine("Result: Fail");
            }
        }
    }
}

namespace Task6
{
    
    {
        static void Main(string[] args)
        {
            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            if (password.Length >= 8 && !password.ToLower().Contains("password"))
            {
                Console.WriteLine("Strong Password");
            }
            else
            {
                Console.WriteLine("Weak Password");

                if (password.Length < 8)
                {
                    Console.WriteLine(" Less than 8 characters.");
                }

                if (password.ToLower().Contains("password"))
                {
                    Console.WriteLine(" Contains  'password'.");
                }
            }

            namespace Task7
    {
        
        
            static void Main(string[] args)
            {
                Console.Write("Enter first name: ");
                string name1 = Console.ReadLine();

                Console.Write("Enter second name: ");
                string name2 = Console.ReadLine();

                name1 = name1.Trim().ToUpper();
                name2 = name2.Trim().ToUpper();

                if (name1 == name2)
                {
                    Console.WriteLine("Does Match");
                }
                else
                {
                    Console.WriteLine(" Does not Match");
                }
            }
        }
    }
}
    }
}

namespace Task8
{
    
    
        static void Main(string[] args)
        {
            Console.Write("Enter start date (yyyy-MM-dd): ");
            DateTime startDate = DateTime.Parse(Console.ReadLine());

            Console.Write("Enter days: ");
            int days = int.Parse(Console.ReadLine());

            DateTime expiryDate = startDate.AddDays(days);

            Console.WriteLine("end Date: " + expiryDate.ToString("yyyy-MM-dd"));

            if (expiryDate >= DateTime.Today)
            {
                Console.WriteLine("Status: started");
            }
            else
            {
                Console.WriteLine("Status: ended");
            }
        }
    }
}

namespace Task9
{
    
    
        static void Main(string[] args)
        {
            Console.Write("Enter a decimal number: ");
            double number = double.Parse(Console.ReadLine());

            Console.WriteLine("Nearest Whole Number: " + Math.Round(number));
            Console.WriteLine("Rounded Up: " + Math.Ceiling(number));
            Console.WriteLine("Rounded Down: " + Math.Floor(number));
        }
    }
}

namespace Task10
{
    
    
        static void Main(string[] args)
        {
            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            Console.Write("Enter a word to search: ");
            string word = Console.ReadLine();

            int firstIndex = sentence.IndexOf(word);
            int lastIndex = sentence.LastIndexOf(word);

            if (firstIndex == -1)
            {
                Console.WriteLine("Word not found.");
            }
            else
            {
                Console.WriteLine("First Position: " + firstIndex);
                Console.WriteLine("Last Position: " + lastIndex);
            }
        }
    }
}