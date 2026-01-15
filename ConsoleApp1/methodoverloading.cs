using System;

// sample usage

//class Start
//{
//    static int num3 = 300;
//    static void Main()
//    {

//        Overload overload = new Overload();

//        overload.sample();
//        int num1 = 100;
//        int num2 = 200;

//        Console.WriteLine(num3);
//        overload.sample(ref num3);
//        Console.WriteLine(num3);

//        Console.WriteLine(overload.sample(num1, num2));
//    }
//}

class Overload
{

    public static void staticexample()
    {
        System.Console.WriteLine("static called");
    }

    public void sample()
    {
        Console.WriteLine("sample");
    }

    public void sample(ref int x)
    {
        x = 10;
    }

    public int sample(int num1, int num2)
    {
      return num1+num2;
    }
}