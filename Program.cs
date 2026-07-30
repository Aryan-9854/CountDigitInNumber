class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a number to count the digit");
        int number = Convert.ToInt32(Console.ReadLine());

        int count = CountDigits(number);

        Console.WriteLine("The number of digits in {0} is: {1}", number, count);
    }

    private static int CountDigits(int number)
    {
       int count = 0;
       int temp = Math.Abs(number); // Handle negative numbers

        while (temp > 0) { 
            count++; // Add the last digit to count
            temp /= 10;
        }
        return count;
    }
}