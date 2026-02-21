namespace Assignment_04
{
    internal class Program
    {
        #region enumDayOfWeek
        //enum DayOfWeek
        //{
        //    Saturday ,
        //    Sunday,
        //    Monday,
        //    Tuesday,
        //    Wednesday,
        //    Thursday,
        //    Friday
        //}
        #endregion

        #region Part 3: Q1 static methods
        static double Add(double a, double b)
        {
            return a + b;
        }
        static double Subtract(double a, double b)
        {
            return a - b;
        }
        static double Multiply(double a, double b)
        {
            return a * b;
        }
        static double Divide(double a, double b)
        {
            return a / b;
        }
        #endregion

        #region Part 3: Q2 calculateCircle Method
        //static void CalculateCircle(double radius, out double area, out double circumference)
        //{
        //    area = Math.PI * radius * radius;
        //    circumference = 2 * Math.PI * radius;
        //}
        #endregion
        static void Main(string[] args)
            {
            #region Part 1: Q1

            //Console.WriteLine("Enter a day number (0-6): ");
            //int dayNumber = int.Parse(Console.ReadLine()!);

            //DayOfWeek day = (DayOfWeek)dayNumber;
            //Console.WriteLine("Day: " + day);

            //switch (day)
            //{
            //    case DayOfWeek.Friday:
            //    case DayOfWeek.Saturday:
            //        Console.WriteLine("It's the weekend ");
            //        break;
            //    default:
            //        Console.WriteLine("It's a Workday");
            //        break;
            //}
            #endregion

            #region Part 2:Q1
            //Console.Write("Enter array size: ");
            //int size = int.Parse(Console.ReadLine()!);
            //int[] arr = new int[size];

            //for(int i = 0; i < size; i++)
            //{
            //    Console.Write("Enter element [" + i + "] : ");
            //    arr[i] = int.Parse(Console.ReadLine()!);
            //}
            //int sum = 0;
            //int max = arr[0];
            //int min = arr[0];

            //for (int i = 0 ; i < size ; i++)
            //{
            //    sum += arr[i];

            //    if (arr[i] > max)
            //    {
            //        max = arr[i];
            //    }
            //    if (arr[i] < min)
            //    {
            //        min = arr[i];
            //    }
            //}
            //double average = (double)sum / size;
            //Console.WriteLine("sum = " + sum);
            //Console.WriteLine("Average = " + average);
            //Console.WriteLine("Max = " + max);
            //Console.WriteLine("Min = " + min);

            //Console.Write("Reverse = ");
            //for(int i = size -1; i>=0; i--)
            //{
            //    Console.Write(arr[i]);
            //    if (i > 0) Console.Write(", ");
            //}

            #endregion

            #region Part 2: Q2
            //int[,] grades = new int[3, 4];
            //double TotalSum = 0;
            //for (int i = 0; i < 3; i++)
            //{
            //    double studentSum = 0;
            //    Console.WriteLine("Enter grades for student " + (i + 1) + ":");

            //    for (int j = 0; j < 4; j++)
            //    {
            //       grades[i, j] = int.Parse(Console.ReadLine()!);
            //       studentSum += grades[i, j];
            //       TotalSum += grades[i, j];
            //    }
            //    Console.WriteLine("Student " + (i + 1) + " Average = " + (studentSum / 4));
            //}
            //Console.WriteLine("Class Average = " + (TotalSum / 12));
            #endregion

            #region Part 3: Q1
            //Console.Write("Enter first number: ");
            //double num1 = double.Parse(Console.ReadLine()!);

            //Console.Write("Enter second number: ");
            //double num2 = double.Parse(Console.ReadLine()!);

            //Console.Write("Enter operation (+, -, *, /): ");
            //char op = Console.ReadLine()![0];

            //double result = 0;
            //switch (op)
            //{
            //    case '+':
            //        result = Add(num1, num2);
            //        break;
            //    case '-':
            //        result = Subtract(num1, num2);
            //        break;
            //    case '*':
            //        result = Multiply(num1, num2);
            //        break;
            //    case '/':
            //        result = Divide(num1, num2);
            //        break;
            //    default:
            //        Console.WriteLine("Invalid operator!");
            //        break;
            //}
            //Console.WriteLine("Result = " + result);
            #endregion

            #region Part 3: Q2

            //Console.Write("Enter circle radius: ");
            //double r = double.Parse(Console.ReadLine()!);

            //double area, circumference;
            //CalculateCircle(r, out area, out circumference);

            //Console.WriteLine("Area = " + area);
            //Console.WriteLine("Circumference = " + circumference);
            #endregion
        }
    }
}
