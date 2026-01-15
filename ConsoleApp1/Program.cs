using System;
using inh;
class Start
{
    static void Main()
    {
        Start start = new Start();
        MathOperation addTwoNum = new MathOperation(start.add);
        Console.WriteLine( addTwoNum(2, 3));

    }


    public int add(int a, int b)
    {
        return a + b;
    }
}