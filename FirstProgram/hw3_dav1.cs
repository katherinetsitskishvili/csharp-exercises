// 1. 1-დან 100-მდე
for (int i = 1; i <= 100; i++)
{
    Console.WriteLine(i);
}

// 2. მხოლოდ ლუწი (1..100)
for (int i = 1; i <= 100; i++)
{
    if (i % 2 == 0)
        Console.WriteLine(i);
}

// 3. მხოლოდ კენტი (1..100)
for (int i = 1; i <= 100; i++)
{
    if (i % 2 != 0)
        Console.WriteLine(i);
}

// 4. 100-დან 1-მდე
for (int i = 100; i >= 1; i--)
{
    Console.WriteLine(i);
}