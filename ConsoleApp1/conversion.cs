
using System;

//sample usage

//class Start
//{
//    static void Main()
//    {
//        Conversion.sample();
//    }
//}

class Conversion
{
    static int x = 100;
    static string y = "100";

    static public void sample()
    {
        Console.WriteLine(int.Parse(y)+200);

        Console.WriteLine(Convert.ToString(x)+200);

        Console.WriteLine(int.TryParse(y, out int result));

        Console.WriteLine(result);

    }
}