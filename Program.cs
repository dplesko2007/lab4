//void Print(string message)
//{
//    Console.WriteLine(message);
//}
//Print("Hello");
//void Sum(int x, int y)
//{
//    int result = x + y;
//    Console.WriteLine(result);
//}
//Sum(12, 12);
//int x = int.Parse(Console.ReadLine());
//int y = int.Parse(Console.ReadLine());
//Sum(x, y);
//void PrintPerson()
//{
//    Console.WriteLine("ur name?");
//    string name = Console.ReadLine();
//    Console.WriteLine("ur age?");
//    int age = int.Parse(Console.ReadLine());
//    Console.WriteLine($"name: {name}, age: {age}");
//}
//PrintPerson();

//string GetMessage()
//{
//    return "Hello";
//}
//int GetNumber() => 10;
//var result = GetMessage();
//Console.WriteLine(result);
//Console.WriteLine(GetMessage());
//int Sum(int a, int b) => a + b;
//var sum = Sum(10, 20);
//Console.WriteLine(sum);

//Console.WriteLine("ur age");
//int number = Convert.ToInt32(Console.ReadLine());
//void CheckValue(int number)
//{
//    if (number < 0)
//    {

//        Console.WriteLine("number is negative bye");
//        return;
//    }
//    else
//    {
//        Console.WriteLine("the number is positive");
//    }
//}
//CheckValue(number);

//Random random = new Random();
//int number = random.Next(1,100);
//Console.WriteLine(number);

//void ShowWelcomeMessage() =>
//    Console.WriteLine("Hello");
//void ShowGoodbyeMessage() =>
//    Console.WriteLine("bb");
// string Getwthr ()
//{
//    string[] wthrs = { "Sunny", "Rainy", "Cloudy", "Hurricane" };
//    Random random = new[];
//    int index = random.Next(wthrs.Length);
//    return wthrs[index];
//}
//ShowWelcomeMessage();
//Console.WriteLine($"The weather today is {Getwthr()}");
//ShowGoodbyeMessage();

int Factorial(int n)
{
    if (n == 1)
    {
        return 1;
    }
    return n * Factorial(n - 1);
}
Console.WriteLine(Factorial(5));
