// See https://aka.ms/new-console-template for more information

Random randomGenerator = new Random();
int number;

do
{
    number = randomGenerator.Next();
} while (number % 3 != 0 && number % 5 != 0);

Console.WriteLine($"{FizzBuzz(number)}");

string FizzBuzz(int number)
{
    if (number % 3 == 0)
    {
        if (number % 5 == 0)
        {
            string fizzbuzz = "fizzbuzz";
            return fizzbuzz;
        }
        else
        {
            string fizz = "fizz";
            return fizz;
        }
    }
    else
    {
        if (number % 5 == 0)
        {
            string buzz = "buzz";
            return buzz;
        }
    }

    // the compiler cannot understand my do-while loop is why the below line is not necessary;
    return number.ToString();
}