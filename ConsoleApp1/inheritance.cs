using System;

//sample usage

//class Start
//{
//    static void Main()
//    {
//        Developer dev = new Developer("vamshi")
//        {
//            Designation = "full stack developer",
//            EmployeeId = 6822,
//            EmployeeName = "vamshi"
//        }; -- object initializer example


// other way is dev.Designation = "full stack developer"



//        Console.WriteLine("developer name is " + dev.EmployeeName);
//        Console.WriteLine("developer id is " + dev.EmployeeId);
//        Console.WriteLine("developer designation is " + dev.Designation);


//    }
//}
namespace inh
{
    public delegate int MathOperation(int a, int b);


    class Employee
    {
        private string _empName;
        private int _empId;

        public Employee(string sampleValue)
        {
            Console.WriteLine("parent constructor" + sampleValue);
        }

        public string EmployeeName
        {
            get { return _empName; }
            set
            {
                if (value.Length > 3)
                {
                    _empName = value;
                }
            }
        }

        public int EmployeeId
        {
            get { return _empId; }
            set
            {
                if (value > 100)
                {
                    _empId = value;
                }
            }
        }
    }



    class Developer : Employee
    {
        public string Designation { get; set; }
        public Developer(string sampleValue) : base(sampleValue)
        {
            Console.WriteLine("child constructor" + sampleValue);
        }


    }

}