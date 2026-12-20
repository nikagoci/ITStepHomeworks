namespace Homework2 {
    internal class Program {
        static void Main(string[] args) {
            //printNums();
            //numSum();
            //studentList();
            //checkPass();
            //guessNum();
            //calculator();
            //arrayOperations();
            //starTriangle();
            //multiplyTable();
            //studentGradingSystem();
        }


        static void printNums() {
            // print 1-100
            for (int i = 1; i <= 100; i++) {
                Console.WriteLine(i);
                ////}

                Console.WriteLine();

                // print even 1-100
                for (int i = 2; i <= 100; i += 2) {
                    Console.WriteLine(i);
                }

                Console.WriteLine();

                // print odd 1-100
                for (int i = 1; i <= 100; i++) {
                    if (i % 2 != 0) {
                        Console.WriteLine(i);
                    }
                }

                Console.WriteLine();

                // print 100-1
                for (int i = 100; i >= 1; i--) {
                    Console.WriteLine(i);
                }
            }

            static void numSum() {
                Console.Write("Input: ");
                int num = int.Parse(Console.ReadLine());
                int sum = 0;

                for (int i = 1; i <= num; i++) {
                    sum += i;
                }

                Console.WriteLine($"Output: {sum}");

            }

            static void studentList() {
                string[] students = { "Nika", "Giorgi", "Ana", "Mariam", "Luka" };
                int orderNum = 1;

                // print students
                foreach (string student in students) {
                    // print with order
                    Console.WriteLine($"{orderNum}){student}");

                    orderNum++;
                }


                // print quantity
                Console.WriteLine($"Student Quantity: {orderNum - 1}");

                // print students with length>4
                foreach (string student in students) {
                    if (student.Length > 4) {
                        Console.WriteLine(student);
                    }
                }
            }

            static void checkPass() {
                const string correctPassword = "admin123";

                string enteredPassword = "";

                while (enteredPassword != correctPassword) {
                    Console.Write("Enter Password: ");
                    enteredPassword = Console.ReadLine();
                }

                Console.WriteLine("Welcome to the system!");

            }

            static void guessNum() {
                const int secretNum = 25;
                int enteredNum = 0;

                do {
                    Console.Write("Enter number: ");
                    enteredNum = int.Parse(Console.ReadLine());

                    if (enteredNum == secretNum) {
                        Console.WriteLine("Correct!");
                    } else if (enteredNum > secretNum) {
                        Console.WriteLine("Too High!");
                    } else {
                        Console.WriteLine("Too Low!");
                    }
                }
                while (enteredNum != secretNum);
            }

            static void calculator() {

                try {
                    Console.Write("Enter first number: ");
                    int num1 = int.Parse(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    int num2 = int.Parse(Console.ReadLine());

                    Console.Write("Choose Operation(+,-,*,/): ");
                    char operation = char.Parse(Console.ReadLine());

                    int res = 0;

                    switch (operation) {
                        case '+':
                            res = num1 + num2;
                            break;
                        case '-':
                            res = num1 - num2;
                            break;
                        case '*':
                            res = num1 * num2;
                            break;
                        case '/':
                            res = num1 / num2;
                            break;
                        default:
                            Console.WriteLine("Wrong Operation");
                            return;
                    }
                    Console.WriteLine($"The result is: {res}");
                } catch (FormatException) {
                    Console.WriteLine("Invalid input, enter valid numbers and operator");
                } catch (DivideByZeroException) {
                    Console.WriteLine("Cannot divide by zero");
                }
            }

            static void arrayOperations() {
                int[] numbers = { 10, 25, 30, 45, 50, 65, 70 };
                int sum = 0;
                int biggest = numbers[0];
                int smallest = numbers[0];
                int evenQuantity = 0;

                foreach (int number in numbers) {
                    sum += number;

                    if (number > biggest) {
                        biggest = number;
                    }

                    if (number < smallest) {
                        smallest = number;
                    }

                    if (number % 2 == 0) {
                        evenQuantity++;
                    }
                }

                Console.Write($"Sum: {sum}, Biggest: {biggest}, Smallest: {smallest}, Even Quantity: {evenQuantity}");
            }

            static void starTriangle() {
                Console.Write("Enter desired line: ");
                int desiredLine = int.Parse(Console.ReadLine());

                for (int i = 1; i <= desiredLine; i++) {
                    for (int j = 1; j <= i; j++) {
                        Console.Write("*");
                    }
                    Console.WriteLine();
                }
            }

            static void multiplyTable() {
                Console.Write("Enter tables maximal number: ");
                int maximalNumber = int.Parse(Console.ReadLine());

                for (int i = 1; i <= maximalNumber; i++) {
                    for (int j = 1; j <= maximalNumber; j++) {
                        Console.WriteLine($"{i} * {j} = {i * j}");
                    }
                    Console.WriteLine();
                }
            }

            static void studentGradingSystem() {
                List<string> studentNames = [];
                List<int> studentGrades = [];

                bool isExit = false;


                do {
                    Console.WriteLine("1. Student add");
                    Console.WriteLine("2. Student list show");
                    Console.WriteLine("3. Student grades show");
                    Console.WriteLine("4. Average grade calculation");
                    Console.WriteLine("5. Exit");



                    try {
                        int operationNum = int.Parse(Console.ReadLine());

                        Console.WriteLine();

                        switch (operationNum) {
                            case 1:
                                Console.Write("Enter student name: ");
                                string studentName = (Console.ReadLine());
                                Console.Write("Enter student grade: (0-100): ");
                                int studentGrade = int.Parse(Console.ReadLine());
                                if (studentGrade < 0 || studentGrade > 100) {
                                    Console.WriteLine("Wrong grade");
                                    break;
                                }
                                studentNames.Add(studentName);
                                studentGrades.Add(studentGrade);
                                Console.WriteLine("Added successfully");
                                break;
                            case 2:
                                if (studentNames.Count == 0) {
                                    Console.WriteLine("No students currently");
                                } else {
                                    foreach (string student in studentNames) {
                                        Console.WriteLine(student);
                                    }
                                }

                                break;
                            case 3:
                                if (studentNames.Count == 0) Console.WriteLine("No grades currently");
                                for (int i = 0; i < studentGrades.Count; i++) {
                                    Console.WriteLine($"{studentNames[i]} - {studentGrades[i]}");
                                }

                                break;
                            case 4:
                                if (studentGrades.Count == 0) {
                                    Console.WriteLine("No student with grade currently");
                                    break;
                                }
                                double sum = 0;

                                for (int i = 0; i < studentGrades.Count; i++) {
                                    sum += studentGrades[i];
                                }

                                double average = sum / studentGrades.Count;

                                Console.WriteLine(average);
                                break;
                            case 5:
                                isExit = true;
                                break;
                            default:
                                Console.WriteLine("Wrong Operation");
                                break;
                        }
                    } catch (FormatException) {
                        Console.WriteLine("Invalid input, enter valid number");
                    } catch (Exception ex) {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                } while (!isExit);

            }
        }
    }
}