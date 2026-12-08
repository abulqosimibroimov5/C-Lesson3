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
  // Task 3

    static int MinDigit(int n)
    {
        int a = 9;

        while (n > 0)
        {
            int b = n % 10;

            if (b < a)
                a = b;

            n = n / 10;
        }

        return a;
    }

    static int MaxDigit(int n)
    {
        int a = 0;

        while (n > 0)
        {
            int b = n % 10;

            if (b > a)
                a = b;

            n = n / 10;
        }

        return a;
    }


    // Task 4

    static int Pow(int x, int y)
    {
        int a = 1;

        for (int b = 1; b <= y; b++)
        {
            a = a * x;
        }

        return a;
    }


    // Task 5

    static void Swap(ref int a, ref int b)
    {
        int c = a;
        a = b;
        b = c;
    }


    // Task 6

    static int Divisors(int x)
    {
        for (int a = 1; a <= x; a++)
        {
            if (x % a == 0)
            {
                Console.Write(a + " ");
            }
        }

        return 0;
    }


    // Task 7

    static void IncrementArrayElements(int[] arr, ref int a)
    {
        for (int b = 0; b < arr.Length; b++)
        {
            arr[b] = arr[b] + a;
        }
    }


    // Task 8

    static int MinNumber(int a, int b, int c, int d)
    {
        int x = a;

        if (b < x)
            x = b;

        if (c < x)
            x = c;

        if (d < x)
            x = d;

        return x;
    }


    // Task 9

    static int Min(int a, int b)
    {
        if (a < b)
            return a;
        else
            return b;
    }


    // Task 10

    static int Max(int a, int b)
    {
        if (a > b)
            return a;
        else
            return b;
    }


