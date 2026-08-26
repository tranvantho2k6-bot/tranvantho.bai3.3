using System;

Console.WriteLine(" KIEM TRA SO NGUYEN TO, SO HOAN HAO VA FIBONACCI ");

// Nhap N
Console.Write("Nhap so nguyen duong N: ");
int n = int.Parse(Console.ReadLine());

// Kiem tra so nguyen to
if (IsPrime(n))
{
    Console.WriteLine($"{n} la So nguyen to!");
}
else
{
    Console.WriteLine($"{n} KHONG la So nguyen to.");
}

// Kiem tra so hoan hao
if (IsPerfectNumber(n))
{
    Console.WriteLine($"{n} la So hoan hao!");
}
else
{
    Console.WriteLine($"{n} KHONG la So hoan hao.");
}

// In N so Fibonacci
Console.Write($"Day Fibonacci {n} so: ");

int a = 0;
int b = 1;

for (int i = 0; i < n; i++)
{
    Console.Write(a);

    if (i < n - 1)
    {
        Console.Write(", ");
    }

    int next = a + b;
    a = b;
    b = next;
}

// Ham kiem tra so nguyen to
static bool IsPrime(int n)
{
    if (n < 2)
    {
        return false;
    }

    for (int i = 2; i <= Math.Sqrt(n); i++)
    {
        if (n % i == 0)
        {
            return false;
        }
    }

    return true;
}

// Ham kiem tra so hoan hao
static bool IsPerfectNumber(int n)
{
    if (n <= 1)
    {
        return false;
    }

    int sum = 0;

    for (int i = 1; i <= n / 2; i++)
    {
        if (n % i == 0)
        {
            sum += i;
        }
    }

    return sum == n;
}