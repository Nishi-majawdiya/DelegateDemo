//basic method
using System;

//public delegate void MyDelegate(string message);

//class Program
//{
//    public static void ShowMessage(string msg)
//    {
//        Console.WriteLine("Message: " + msg);
//    }

//    static void Main()
//    {
//        MyDelegate del = ShowMessage; // assign
//        del("Hello Delegate");        // call
//    }
//}


//multiple delegate
//public delegate void MyDelegate();

//class Program
//{
//    public static void Method1()
//    {
//        Console.WriteLine("Method 1 called");
//    }

//    public static void Method2()
//    {
//        Console.WriteLine("Method 2 called");
//    }

//    static void Main()
//    {
//        MyDelegate del = Method1;
//        del += Method2;

//        del(); // calls both
//    }
//}

public delegate void MyDelegate(string message);
 class Program
{
    public static void ShowMessage(string msg)
    {
        Console.WriteLine(msg);
    }

    static void Main()
    {
        MyDelegate det = ShowMessage;
        det("Hello from nishi");
    }
}



