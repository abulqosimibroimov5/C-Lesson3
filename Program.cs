//Zadacha1
Console.Write("Enter number: ");
int n = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Even: " + EvenCount(n));
Console.WriteLine("Odd: " + OddCount(n));
Console.WriteLine("Digit: " + DigitCount(n));
Console.WriteLine("Sum: " + SumDigit(n));

static int EvenCount(int n)
{
int count = 0;
while (n > 0)
{
if ((n % 10) % 2 == 0)
count++;

    n /= 10;
}
return count;}

static int OddCount(int n)
{
int count = 0;
while (n > 0)
{
if ((n % 10) % 2 != 0)
count++;

    n /= 10;
}
return count;}

static int DigitCount(int n)
{
int count = 0;
while (n > 0)
{
count++;
n /= 10;
}
return count;
}

static int SumDigit(int n)
{
int sum = 0;
while (n > 0)
{
sum += n % 10;
n /= 10;
}
return sum;
}
//Zadacha2

static int Add(int a, int b)
{
    return a + b;
}

int a = 10;
int b = 5;

Console.WriteLine(Add(a, b));
