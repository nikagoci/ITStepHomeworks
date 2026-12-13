using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Homework1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Calculator();
            //checkOddOrEven();
            //checkAge(); 
            //largestOfThree();
            //studentGrade();
            //checkSale();
            //checkAuth();
            //checkWeekDay();
            //bankAccount();
            //cinemaTickets();
        }

        static void Calculator() {
            Console.WriteLine("Enter First Number:");
            int firstNum = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Second Number:");
            int secondNum = Convert.ToInt32(Console.ReadLine());

            int addtion = firstNum + secondNum;



            Console.WriteLine("Addition: " + addtion);
            Console.WriteLine("Subtraction: " + (firstNum - secondNum));
            Console.WriteLine($"Multiplication: {firstNum * secondNum}");
            Console.WriteLine($"Division: {firstNum / secondNum}");
        }

        static void checkOddOrEven() {
            Console.WriteLine("Enter Number: ");
            int num = Convert.ToInt32(Console.ReadLine());

            if(num % 2 == 0) {
                Console.WriteLine("Even");
            } else {
                Console.WriteLine("Odd");
            }

        }

        static void checkAge() {
            Console.WriteLine("Enter Your age:");
            int age = Convert.ToInt32(Console.ReadLine());

            if(age >=18 ) {
                Console.WriteLine("You are an adult");
            } else {
                Console.WriteLine("You are a minor");
            }
        }

        static void largestOfThree() {
            Console.WriteLine("Enter First Number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Second Number");
            int num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Third Number");
            int num3 = Convert.ToInt32(Console.ReadLine());

            if(num1 >= num2 && num1 >= num3) { 
                Console.WriteLine($"Largest Number: {num1}");
            } else if(num2 >= num1 && num2 >= num3) {
                Console.WriteLine($"Largest Number: {num2}");
            } else{
                Console.WriteLine($"Largest Number: {num3}");
            }
        }

        static void studentGrade() {
            Console.WriteLine("Enter Score: ");
            int score = Convert.ToInt32(Console.ReadLine());

            if (score < 0 || score > 100) Console.WriteLine("Invalid score");
            if (score >= 0 && score <= 49) Console.WriteLine("F");
            if (score >= 50 && score <= 69) Console.WriteLine("D");
            if (score >= 70 && score <= 79) Console.WriteLine("C");
            if (score >= 80 && score <= 89) Console.WriteLine("B");
            if (score >= 90 && score <= 100) Console.WriteLine("A");
        }

        static void checkSale() {
            Console.WriteLine("Enter Product Price: ");
            int productPrice = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Are you VIP? (true/false): ");
            bool isVIP = Convert.ToBoolean(Console.ReadLine());

            int discount = 0;
            float finalPrice = 0;


            if(isVIP) {
                discount = 20;
            } else if(!isVIP && productPrice > 100) {
                discount = 10;
            }

            float discountPercentage = (float)discount / 100;

            finalPrice = productPrice - (productPrice * discountPercentage);

            Console.WriteLine($"Discount: {discount}%, Final Price: {finalPrice}");
        }

        static void checkAuth() {
            const string username = "admin12345";
            const string password = "12345";

            Console.WriteLine("Enter Username: ");
            string enteredUsername = Console.ReadLine();

            Console.WriteLine("Enter Password: ");
            string enteredPassword = Console.ReadLine();

            if(username == enteredUsername && password == enteredPassword) {
                Console.WriteLine("Login successful");
            } else {
                Console.WriteLine("Invalid username or password");
            }
        }

        static void checkWeekDay() {
            Console.WriteLine("Enter number");
            int weekNum = Convert.ToInt32(Console.ReadLine());

            switch (weekNum) {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;
                case 7:
                    Console.WriteLine("Sunday");
                    break;
                default:
                    Console.WriteLine("Invalid day");
                    break;
            }
        }

        static void bankAccount() {
            int balance = 1000;

            Console.WriteLine("1. Check balance");
            Console.WriteLine("2. Deposit ");
            Console.WriteLine("3. Withdraw");

            Console.WriteLine("Choose Operation: ");
            int chooseOperation = Convert.ToInt32(Console.ReadLine());
            
            switch(chooseOperation) {
                case 1:
                    Console.WriteLine(balance);
                    break;
                case 2:
                    Console.WriteLine("Enter Amount To Deposit: ");
                    int depositAmount = Convert.ToInt32(Console.ReadLine());
                    balance += depositAmount;
                    Console.WriteLine("New Balance: " + balance);
                    break;
                case 3:
                    Console.WriteLine("Enter Amount To Withdraw: ");
                    int withdrawAmount = Convert.ToInt32(Console.ReadLine());

                    if (withdrawAmount <= balance) {
                        Console.WriteLine("Successfully Withdrawn");
                        balance -= withdrawAmount;
                        Console.WriteLine("New Balance: " + balance);
                    } else {
                        Console.WriteLine("Insufficient Balance");
                    }
                    break;
                default:
                    break;
            }
        }

        static void cinemaTickets() {

            int ticketPrice = 20;
            float discount = 0;

            Console.WriteLine("Enter Age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Are you student? (true/false)");
            Boolean isStudent = Convert.ToBoolean(Console.ReadLine());

            if (age < 0 || age > 110) Console.WriteLine("Invalid Age");

            if(age >= 0 && age <=6) { discount = 100; };
            if(age >=7 && age <=17) { discount = 50; };
            if(age >= 18 && isStudent) { discount = 20; };

            float finalPrice = ticketPrice - (ticketPrice * (discount / 100));

            Console.WriteLine($"Ticket Price: {ticketPrice} GEL");
            Console.WriteLine($"Discount {discount} %");
            Console.WriteLine($"Final Price: {finalPrice}");
        }
    }
}
