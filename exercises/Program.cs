// See https://aka.ms/new-console-template for more information

static void TwoSum()
{
    List<int> list1 = new List<int>();

    System.Console.WriteLine("Type a target : ");
    int target = Convert.ToInt32(Console.ReadLine());

    for (int i = 0; i < 10; i++)
    {
        System.Console.WriteLine("Type a number : ");
        int number = Convert.ToInt32(Console.ReadLine());
        list1.Add(number);
    }

    // Find two numbers that add up to the target
    for (int i = 0; i < list1.Count; i++)
    {
        for (int j = list1.Count - 1; j > i; j--)
        {
            if (list1[i] + list1[j] == target && i != j)
            {
                System.Console.WriteLine($"Numbers found at index {i} and {j} : {list1[i]} + {list1[j]} = {target}");
                break;
            }
        }
    }
}

static void intToRoman()
{
    System.Console.WriteLine("Type a number integer between 1 and 3999 :");
    int num = Convert.ToInt32(Console.ReadLine());

    var romansNumbers = new (int value, string symbol)[]
    {
        (1000, "M"),
        (900, "CM"),
        (500, "D"),
        (400, "CD"),
        (100, "C"),
        (90, "XC"),
        (50, "L"),
        (40, "XL"),
        (10, "X"),
        (9, "IX"),
        (5, "V"),
        (4, "IV"),
        (1, "I")
    };

    string result = "";

    foreach (var item in romansNumbers)
    {
        while (num >= item.value)
        {
            num -= item.value;
            result += item.symbol;

        }
    }
    
    System.Console.WriteLine($"Number provided {num}, number in Roman {result}");
}

int str1 = 1;

while (str1 != 0)
{
    Console.WriteLine("Welcome, type a numer : ");
    Console.WriteLine("0 - Exit");
    Console.WriteLine("1 - Two sum");
    Console.WriteLine("2 - Integer to Roman");
    str1 = Convert.ToInt32(Console.ReadLine());

    System.Console.WriteLine(str1);

    switch (str1)
    {
        case 0:
            System.Console.WriteLine("Exiting...");
            break;
        case 1:
            TwoSum();
            break;
        case 2:
            intToRoman();
            break;
    }
}

