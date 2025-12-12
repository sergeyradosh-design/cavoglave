// See https://aka.ms/new-console-template for more information

//1)

//using System;
//interface ICalc
//{
//    int Less(int valueToCompare);
//    int Greater(int valueToCompare);
//}
//class Array : ICalc
//{
//    private int[] data;

//    public Array(int[] arr)
//    {
//        data = arr;
//    }
//    public int Less(int valueToCompare)
//    {
//        int count = 0;
//        foreach (int x in data)
//            if (x < valueToCompare)
//                count++;
//        return count;
//    }
//    public int Greater(int valueToCompare)
//    {
//        int count = 0;
//        foreach (int x in data)
//            if (x > valueToCompare)
//                count++;
//        return count;
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        int[] numbers = { 1, 5, 8, 3, 10, 2 };
//        Array arr = new Array(numbers);

//        Console.WriteLine(arr.Less(5));
//        Console.WriteLine(arr.Greater(5));
//    }
//}


//2)

//using System;
//interface IOutput2
//{
//    void ShowEven();
//    void ShowOdd();
//}
//class Array : IOutput2
//{
//    private int[] data;

//    public Array(int[] arr)
//    {
//        data = arr;
//    }
//    public void ShowEven()
//    {
//        foreach (int x in data)
//            if (x % 2 == 0)
//                Console.Write(x + " ");
//        Console.WriteLine();
//    }
//    public void ShowOdd()
//    {
//        foreach (int x in data)
//            if (x % 2 != 0)
//                Console.Write(x + " ");
//        Console.WriteLine();
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        int[] numbers = { 1, 2, 3, 4, 5, 6 };
//        Array arr = new Array(numbers);

//        arr.ShowEven();
//        arr.ShowOdd();
//    }
//}


//5)

using System;
class Course
{
    public string Name { get; set; }
    public int Duration { get; set; }

    public Course(string name, int duration)
    {
        Name = name;
        Duration = duration;
    }

    public override string ToString()
    {
        return $"Course: {Name}, Duration: {Duration} hours";
    }
}
class OnlineCourse : Course
{
    public string Platform { get; set; }

    public OnlineCourse(string name, int duration, string platform)
        : base(name, duration)
    {
        Platform = platform;
    }

    public override string ToString()
    {
        return $"Online course: {Name}, Duration: {Duration} hours, Platform: {Platform}";
    }
}
class Program
{
    static void Main()
    {
        Course c1 = new Course("C#", 40);
        OnlineCourse c2 = new OnlineCourse("C# Advanced", 60, "ITStep LMS");

        Console.WriteLine(c1);
        Console.WriteLine(c2);
    }
}


