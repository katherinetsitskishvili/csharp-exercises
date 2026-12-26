using System;
using System.Collections.Generic;

// ==========================================
// სავარჯიშო 1: for ციკლი (1..100, ლუწი, კენტი, 100..1)
// ==========================================
Console.WriteLine("--- HW3 #1 ---");
for (int i = 1; i <= 100; i++)
    Console.Write($"{i} ");
Console.WriteLine();

// ნაბიჯით 2 ვიღებთ მხოლოდ ლუწებს ზედმეტი if-ის გარეშე
for (int i = 2; i <= 100; i += 2)
    Console.Write($"{i} ");
Console.WriteLine();

for (int i = 1; i <= 100; i++)
{
    if (i % 2 != 0)
        Console.Write($"{i} ");
}
Console.WriteLine();

for (int i = 100; i >= 1; i--)
    Console.Write($"{i} ");
Console.WriteLine("\n");

// ==========================================
// სავარჯიშო 2: 1-დან N-მდე ჯამი
// ==========================================
Console.WriteLine("--- HW3 #2 ---");
Console.Write("შეიყვანე N: ");
if (int.TryParse(Console.ReadLine(), out int n) && n >= 1)
{
    int sum = 0; // 0-დან ვიწყებთ, რომ ძველი მნიშვნელობა არ შეერიოს
    for (int i = 1; i <= n; i++)
        sum += i;
    Console.WriteLine($"ჯამი 1..{n} = {sum}");
}
else
{
    Console.WriteLine("არასწორი რიცხვი.");
}
Console.WriteLine();

// ==========================================
// სავარჯიშო 3: string[] + foreach
// ==========================================
Console.WriteLine("--- HW3 #3 ---");
string[] students = { "Nika", "Ana", "Luka", "Mariam", "Gio" };
Console.WriteLine($"სტუდენტების რაოდენობა: {students.Length}");

int index = 1;
foreach (string student in students)
{
    Console.WriteLine($"{index}. {student}");
    if (student.Length > 4)
        Console.WriteLine($"   -> სახელი 4 სიმბოლოზე გრძელია: {student}");
    index++;
}
Console.WriteLine();

// ==========================================
// სავარჯიშო 4: while პაროლის შემოწმება
// ==========================================
Console.WriteLine("--- HW3 #4 ---");
string password = "";
// while ჯერ ამოწმებს პირობას და მერე შედის ბლოკში
while (password != "admin123")
{
    Console.Write("შეიყვანე პაროლი: ");
    password = Console.ReadLine() ?? ""; // ?? იცავს null-ისგან
}
Console.WriteLine("წვდომა დაშვებულია!\n");

// ==========================================
// სავარჯიშო 5: do-while გამოცნობის თამაში
// ==========================================
Console.WriteLine("--- HW3 #5 ---");
int secret = 25;
int guess;
// do-while მინიმუმ ერთხელ მაინც გაეშვება
do
{
    Console.Write("გამოიცანი რიცხვი (1-50): ");
    string guessInput = Console.ReadLine() ?? "";
    if (!int.TryParse(guessInput, out guess))
    {
        Console.WriteLine("შეიყვანე რიცხვი.");
        continue;
    }

    if (guess < secret)
        Console.WriteLine("მეტია");
    else if (guess > secret)
        Console.WriteLine("ნაკლებია");
} while (guess != secret);
Console.WriteLine("გილოცავ, გამოიცანი!\n");

// ==========================================
// სავარჯიშო 6: კალკულატორი + try-catch
// ==========================================
Console.WriteLine("--- HW3 #6 ---");
try
{
    Console.Write("პირველი რიცხვი: ");
    int a = int.Parse(Console.ReadLine() ?? "");

    Console.Write("მეორე რიცხვი: ");
    int b = int.Parse(Console.ReadLine() ?? "");

    Console.Write("ოპერაცია (+, -, *, /): ");
    string op = Console.ReadLine() ?? "";

    switch (op)
    {
        case "+":
            Console.WriteLine($"შედეგი: {a + b}");
            break; // break აჩერებს fall-through-ს შემდეგ case-ში
        case "-":
            Console.WriteLine($"შედეგი: {a - b}");
            break;
        case "*":
            Console.WriteLine($"შედეგი: {a * b}");
            break;
        case "/":
            Console.WriteLine($"შედეგი: {a / b}");
            break;
        default:
            Console.WriteLine("უცნობი ოპერაცია.");
            break;
    }
}
catch (FormatException)
{
    Console.WriteLine("შეცდომა: შეიყვანე მხოლოდ მთელი რიცხვები.");
}
catch (DivideByZeroException)
{
    Console.WriteLine("შეცდომა: ნულზე გაყოფა შეუძლებელია.");
}
Console.WriteLine();

// ==========================================
// სავარჯიშო 7: int[] + foreach (ჯამი, max, min, ლუწები)
// ==========================================
Console.WriteLine("--- HW3 #7 ---");
int[] numbers = { 12, 5, 28, 7, 4, 19, 30, 1 };
int arrSum = 0;
int max = numbers[0];
int min = numbers[0];
int evenCount = 0;

foreach (int num in numbers)
{
    arrSum += num;
    if (num > max) max = num;
    if (num < min) min = num;
    if (num % 2 == 0) evenCount++;
}
Console.WriteLine($"ჯამი: {arrSum}, Max: {max}, Min: {min}, ლუწები: {evenCount}\n");

// ==========================================
// სავარჯიშო 8: Nested loops — ვარსკვლავების სამკუთხედი
// ==========================================
Console.WriteLine("--- HW3 #8 ---");
int rows = 5;
for (int r = 1; r <= rows; r++) // გარე ციკლი = სტრიქონები
{
    for (int c = 1; c <= r; c++) // შიდა ციკლი = ვარსკვლავები სტრიქონში
        Console.Write("*");
    Console.WriteLine();
}
Console.WriteLine();

// ==========================================
// სავარჯიშო 9: Nested loops — გამრავლების ტაბულა (1..10)
// ==========================================
Console.WriteLine("--- HW3 #9 ---");
for (int r = 1; r <= 10; r++)
{
    for (int c = 1; c <= 10; c++)
        Console.Write($"{r * c,4}");
    Console.WriteLine();
}
Console.WriteLine();

// ==========================================
// სავარჯიშო 10: მენიუ (do-while) + List<T> + ვალიდაცია
// ==========================================
Console.WriteLine("--- HW3 #10 ---");
List<string> names = new List<string>();
List<int> scores = new List<int>();
int choice;

do
{
    Console.WriteLine("1. სტუდენტის დამატება");
    Console.WriteLine("2. სიის ნახვა");
    Console.WriteLine("3. საშუალო ქულა");
    Console.WriteLine("0. გასვლა");
    Console.Write("არჩევანი: ");

    if (!int.TryParse(Console.ReadLine(), out choice))
    {
        choice = -1;
        Console.WriteLine("შეიყვანე მენიუს ნომერი.");
        continue;
    }

    switch (choice)
    {
        case 1:
            Console.Write("სახელი: ");
            string name = (Console.ReadLine() ?? "").Trim();

            Console.Write("ქულა (0-100): ");
            if (string.IsNullOrWhiteSpace(name) || !int.TryParse(Console.ReadLine(), out int score) || score < 0 || score > 100)
            {
                Console.WriteLine("არასწორი მონაცემები (სახელი არ უნდა იყოს ცარიელი, ქულა 0..100).");
                break;
            }

            names.Add(name);
            scores.Add(score);
            Console.WriteLine("დაემატა.");
            break;

        case 2:
            if (names.Count == 0)
            {
                Console.WriteLine("სია ცარიელია.");
                break;
            }
            for (int i = 0; i < names.Count; i++)
                Console.WriteLine($"{i + 1}. {names[i]} - {scores[i]}");
            break;

        case 3:
            if (scores.Count == 0)
            {
                Console.WriteLine("ქულები ჯერ არ არის დამატებული.");
                break;
            }
            int total = 0;
            foreach (int s in scores) total += s;
            Console.WriteLine($"საშუალო ქულა: {(double)total / scores.Count:F2}");
            break;

        case 0:
            Console.WriteLine("ნახვამდის!");
            break;

        default:
            Console.WriteLine("არასწორი არჩევანი.");
            break;
    }
} while (choice != 0);