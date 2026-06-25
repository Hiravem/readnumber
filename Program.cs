   static string ReadUnit(int n)
    {
        switch (n)
        {
            case 1: return "one";
            case 2: return "two";
            case 3: return "three";
            case 4: return "four";
            case 5: return "five";
            case 6: return "six";
            case 7: return "seven";
            case 8: return "eight";
            case 9: return "nine";
            default: return "";
        }
    }

    static string ReadTeen(int n)
    {
        switch (n)
        {
            case 0: return "ten";
            case 1: return "eleven";
            case 2: return "twelve";
            case 3: return "thirteen";
            case 4: return "fourteen";
            case 5: return "fifteen";
            case 6: return "sixteen";
            case 7: return "seventeen";
            case 8: return "eighteen";
            case 9: return "nineteen";
            default: return "";
        }
    }

    static string ReadTens(int n)
    {
        switch (n)
        {
            case 2: return "twenty";
            case 3: return "thirty";
            case 4: return "forty";
            case 5: return "fifty";
            case 6: return "sixty";
            case 7: return "seventy";
            case 8: return "eighty";
            case 9: return "ninety";
            default: return "";
        }
    }static void ReadNumber(int n)
    {
        if (n == 0)
        {
            Console.WriteLine("zero");
            return;
        }

        int hundreds = n / 100;
        int tens = (n % 100) / 10;
        int units = n % 10;

        if (hundreds > 0)
        {
            Console.Write(ReadUnit(hundreds) + " hundred");

            if (tens != 0 || units != 0)
                Console.Write(" and ");
        }

        if (tens == 1)
        {
            Console.WriteLine(ReadTeen(units));
            return;
        }

        if (tens > 1)
        {
            Console.Write(ReadTens(tens));

            if (units > 0)
                Console.Write("-");
        }

        if (units > 0)
        {
            Console.Write(ReadUnit(units));
        }

        Console.WriteLine();
    }
     Console.Write("Enter a number (0-999): ");
        int n = int.Parse(Console.ReadLine());

        if (n < 0 || n > 999)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        ReadNumber(n);