using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    internal class Program
    {
        static void Task1()
        {
            Console.Write("enter a number:");
            int num = int.Parse(Console.ReadLine());

            if (num > 0)
            {
                if (num % 2 == 0)
                    Console.WriteLine("number is positive and even:");
                else
                    Console.WriteLine("number is positive and odd:");
            }
            else if (num < 0)
            {
                Console.WriteLine("number is negative:");
            }
            else
            {
                Console.WriteLine("number is zero");
            }
        }

        static void Task2()
        {
            {

                Console.Write("Enter electricity usage (kWh): ");
                double usage = double.Parse(Console.ReadLine());

                Console.Write("Enter customer type (Business/Private): ");
                string customerType = Console.ReadLine();

                double pricePerKwh;

                if (usage <= 300)
                    pricePerKwh = 0.5;
                else if (usage <= 600)
                    pricePerKwh = 0.7;
                else
                    pricePerKwh = 1.0;

                double total = usage * pricePerKwh;

                if (customerType == "business")
                    total -= total * 0.15;
                else
                    total -= total * 0.5;

                Console.WriteLine("Total payment:" + total);

            }
        }

        static void Task3()
        {
            Console.Write("Enter type of ride (Urban/Intercity): ");
            string rideType = Console.ReadLine();

            Console.Write("Enter passenger type (Student/Senior/Regular): ");
            string passengerType = Console.ReadLine();

            double basePrice;

            if (rideType == "urban")
                basePrice = 6;
            else
                basePrice = 12;

            if (passengerType == "student")
                basePrice -= basePrice * 0.2;
            else if (passengerType == "senior")
                basePrice -= basePrice * 0.3;

            Console.WriteLine("Final ticket price:" + basePrice);
        }

        static void Task4()
        {
            double basicPrice;

            Console.WriteLine("Enter your age");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine("what is your status (Student/VIP/IDF");
            string status = Console.ReadLine();


            if (age <= 18)
            {
                basicPrice = 120;

                if (status == "student")
                    basicPrice -= basicPrice * 0.2;
            }

            else if (age >= 19 && age <= 60)
            {
                basicPrice = 180;
                if (status == "VIP")
                    basicPrice -= basicPrice * 0.3;
            }

            else
            {
                basicPrice = 150;

                if (status == "IDF")
                    basicPrice -= basicPrice * 0.15;
            }

            Console.WriteLine("your total is:" + basicPrice);
            
        }

        static void Task5()
        {
            double price;

            Console.Write("what's your room type (Normal/Suite): ");
            string roomType = Console.ReadLine();

            Console.Write("when are you planning to order (Weekend/Midweek): ");
            string orderType = Console.ReadLine();

            Console.Write("Do you have a membership? (yes/no): ");
            string member = Console.ReadLine();

            if (roomType == "Normal")
                price = 400;
            else
                price = 700;
     
            if (orderType == "Weekend")
                price += price * 0.10;

            if (member == "yes")
                price -= price * 0.15;

            Console.WriteLine("your total is: " + price);
        }

        static void Task6()
        {
            double price;

            Console.Write("Enter age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Day of visit (Shabbat/Other): ");
            string day = Console.ReadLine();

            Console.Write("Are you a member? (yes/no): ");
            string isMember = Console.ReadLine();

            Console.Write("Are you VIP? (yes/no): ");
            string isVIP = Console.ReadLine();


            if (age <= 12)
            {
                price = 50;

                if (day == "Shabbat")
                    price += 10;      
            }
         
            else if (age >= 13 && age <= 17)
            {
                price = 70;

                if (isMember == "yes")
                    price -= price * 0.20;  
            }

            else
            {
                price = 100;

                if (isVIP == "yes")
                    price += price * 0.30;
            }

            Console.WriteLine("Your total is: " + price);
        }

        static void Task7()
        {
            Console.Write("Enter driver's age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Is the car a sport car? (true/false): ");
            bool isSport = bool.Parse(Console.ReadLine());

            Console.Write("Was there an accident in the last year? (true/false): ");
            bool accidentLastYear = bool.Parse(Console.ReadLine());

            double basePrice = 0;
            double finalPrice = 0;

            
            if (age >= 24)
            {
                basePrice = 600;
                finalPrice = basePrice;

                if (isSport)
                    finalPrice += basePrice * 0.25;   
            }
            else if (age >= 25 && age <= 50)
            {
                basePrice = 450;
                finalPrice = basePrice;

                if (accidentLastYear)
                    finalPrice += basePrice * 0.20;   
            }
            else 
            {
                basePrice = 400;
                finalPrice = basePrice;

                if (!isSport)
                    finalPrice -= basePrice * 0.10;   
            }

            Console.WriteLine("Insurance price:" + finalPrice);
        }

        static void Task8()
        {
            Console.Write("Enter a number:");
            int num = int.Parse(Console.ReadLine());

            if (num % 2 == 0) 
            {
                if (num % 4 == 0)
                    Console.WriteLine("the number is even and it can be divided by 4");
                else
                    Console.WriteLine("number is even but cannot be divided by 4");
            }
            else
            {
                Console.WriteLine("the number is odd");
            }
        }
        static void Task9()
        {
            Console.Write("Enter username:");
            string user = Console.ReadLine();

            if (user == "admin")
            {
                Console.Write("Enter password:");
                string pass = Console.ReadLine();

                if (pass == "1234")
                    Console.WriteLine("access approved");
                else
                    Console.WriteLine("incorrect password");
            }
            else
            {
                Console.WriteLine("username doesn't exist");
            }
        }
        static void Task10()
        {
            Console.Write("enter a temperature ");
            double temp = double.Parse(Console.ReadLine());

            if (temp > 100)
                Console.WriteLine("steam");
            else if (temp > 0)
                Console.WriteLine("liquid");
            else
                Console.WriteLine("frozen");
        }
        static void Task11()
        {
            Console.Write("Enter a character: ");
            char charInput = char.Parse(Console.ReadLine());

            string vowelsLower = "aeiou";
            string vowelsUpper = "AEIOU";

            if (vowelsLower.Contains(charInput))
            {
                Console.WriteLine("Lowercase vowel");
            }
            else if (vowelsUpper.Contains(charInput))
            {
                Console.WriteLine("Uppercase vowel");
            }
            else
            {
                Console.WriteLine("Regular letter");
            }

        }

        static void Task12()
        {
            Console.Write("Enter the hour (0-23): ");
            int hour = int.Parse(Console.ReadLine());

            if (hour < 12)
            {
                if (hour < 6)
                    Console.WriteLine("Night");
                else
                    Console.WriteLine("Morning");
            }
            else
            {
                if (hour < 18)
                    Console.WriteLine("Afternoon");
                else
                    Console.WriteLine("Evening");
            }

        }
        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();
            Task6();
            Task7();
            Task8();
            Task9();
            Task10();
            Task11();
            Task12();
        }
        
    }
}
