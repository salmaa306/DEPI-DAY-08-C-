#region p1
//using System;

//public interface IVehicle
//{
//    void StartEngine();
//    void StopEngine();
//}

//public class Car : IVehicle
//{
//    public void StartEngine()
//    {
//        Console.WriteLine("Car engine started.");
//    }

//    public void StopEngine()
//    {
//        Console.WriteLine("Car engine stopped.");
//    }
//}

//public class Bike : IVehicle
//{
//    public void StartEngine()
//    {
//        Console.WriteLine("Bike engine started.");
//    }

//    public void StopEngine()
//    {
//        Console.WriteLine("Bike engine stopped.");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        IVehicle car = new Car();
//        IVehicle bike = new Bike();

//        car.StartEngine();
//        car.StopEngine();

//        bike.StartEngine();
//        bike.StopEngine();
//    }
//}
#endregion
#region p2 Abstract Class
//using System;

//public abstract class Shape
//{
//    public abstract double GetArea();

//    public void Display()
//    {
//        Console.WriteLine("Displaying shape area");
//    }
//}

//public class Rectangle : Shape
//{
//    public double Width { get; set; }
//    public double Height { get; set; }

//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }

//    public override double GetArea()
//    {
//        return Width * Height;
//    }
//}

//public class Circle : Shape
//{
//    public double Radius { get; set; }

//    public Circle(double radius)
//    {
//        Radius = radius;
//    }

//    public override double GetArea()
//    {
//        return Math.PI * Radius * Radius;
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Shape rect = new Rectangle(5, 4);
//        Shape circle = new Circle(3);

//        rect.Display();
//        Console.WriteLine(rect.GetArea());

//        circle.Display();
//        Console.WriteLine(circle.GetArea());
//    }
//}

#endregion
#region p2 Interface Approach
//using System;

//public interface IShape
//{
//    double GetArea();
//}

//public class Rectangle : IShape
//{
//    public double Width { get; set; }
//    public double Height { get; set; }

//    public Rectangle(double width, double height)
//    {
//        Width = width;
//        Height = height;
//    }

//    public double GetArea()
//    {
//        return Width * Height;
//    }
//}

//public class Circle : IShape
//{
//    public double Radius { get; set; }

//    public Circle(double radius)
//    {
//        Radius = radius;
//    }

//    public double GetArea()
//    {
//        return Math.PI * Radius * Radius;
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        IShape rect = new Rectangle(5, 4);
//        IShape circle = new Circle(3);

//        Console.WriteLine(rect.GetArea());
//        Console.WriteLine(circle.GetArea());
//    }
//}

#endregion
#region p3
//using System;

//public class Product : IComparable<Product>
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public double Price { get; set; }

//    public Product(int id, string name, double price)
//    {
//        Id = id;
//        Name = name;
//        Price = price;
//    }

//    public int CompareTo(Product other)
//    {
//        return this.Price.CompareTo(other.Price);
//    }

//    public override string ToString()
//    {
//        return $"{Id} - {Name} - {Price}";
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Product[] products =
//        {
//            new Product(1, "Laptop", 25000),
//            new Product(2, "Phone", 15000),
//            new Product(3, "Tablet", 18000)
//        };

//        Array.Sort(products);

//        foreach (Product product in products)
//        {
//            Console.WriteLine(product);
//        }
//    }
//}

#endregion
#region p4
//using System;

//public class Student
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public double Grade { get; set; }

//    // Constructor
//    public Student(int id, string name, double grade)
//    {
//        Id = id;
//        Name = name;
//        Grade = grade;
//    }

//    // Copy constructor (deep copy)
//    public Student(Student other)
//    {
//        Id = other.Id;
//        Name = string.Copy(other.Name); // deep copy of string
//        Grade = other.Grade;
//    }

//    public override string ToString()
//    {
//        return $"Id: {Id}, Name: {Name}, Grade: {Grade}";
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Original student
//        Student s1 = new Student(1, "Alice", 90);
//        Console.WriteLine("Original student: " + s1);

//        // Shallow copy (just reference copy)
//        Student shallowCopy = s1;
//        shallowCopy.Name = "Bob"; // changing the copy affects original
//        Console.WriteLine("\nAfter changing shallow copy:");
//        Console.WriteLine("Original: " + s1);
//        Console.WriteLine("Shallow copy: " + shallowCopy);

//        // Deep copy using copy constructor
//        Student deepCopy = new Student(s1);
//        deepCopy.Name = "Charlie"; // changing deep copy does NOT affect original
//        Console.WriteLine("\nAfter changing deep copy:");
//        Console.WriteLine("Original: " + s1);
//        Console.WriteLine("Deep copy: " + deepCopy);
//    }
//}

#endregion
#region p5
//using System;

//// Interface
//public interface IWalkable
//{
//    void Walk();
//}

//// Robot class implementing IWalkable explicitly
//public class Robot : IWalkable
//{
//    // Robot's own Walk method
//    public void Walk()
//    {
//        Console.WriteLine("Robot is moving on wheels.");
//    }

//    // Explicit interface implementation
//    void IWalkable.Walk()
//    {
//        Console.WriteLine("Robot is walking as a human does.");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        Robot r = new Robot();

//        // Calls Robot's own Walk method
//        r.Walk();

//        // Calls IWalkable's Walk method
//        IWalkable walkableRobot = r;
//        walkableRobot.Walk();
//    }
//}

#endregion
#region p6
//using System;

//public struct Account
//{
//    // Private fields
//    private int accountId;
//    private string accountHolder;
//    private double balance;

//    // Public properties
//    public int AccountId
//    {
//        get { return accountId; }
//        set { accountId = value; }
//    }

//    public string AccountHolder
//    {
//        get { return accountHolder; }
//        set { accountHolder = value; }
//    }

//    public double Balance
//    {
//        get { return balance; }
//        set
//        {
//            if (value >= 0) // simple validation
//                balance = value;
//            else
//                Console.WriteLine("Balance cannot be negative!");
//        }
//    }

//    // Constructor
//    public Account(int id, string holder, double initialBalance)
//    {
//        accountId = id;
//        accountHolder = holder;
//        balance = 0; // must initialize here
//        Balance = initialBalance; // use property to apply validation
//    }

//    // Method to display account info
//    public void Display()
//    {
//        Console.WriteLine($"AccountId: {AccountId}, Holder: {AccountHolder}, Balance: {Balance}");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Create account
//        Account acc = new Account(101, "Alice", 5000);
//        acc.Display();

//        // Update balance using property
//        acc.Balance += 1500;
//        acc.Display();

//        // Try invalid balance
//        acc.Balance = -200; // validation stops it
//        acc.Display();
//    }
//}

#endregion
#region p7
//using System;

//// Interface with default implementation (C# 8.0+)
//public interface ILogger
//{
//    void Log()
//    {
//        Console.WriteLine("Default logging from ILogger.");
//    }
//}

//// Class overriding the default interface method
//public class ConsoleLogger : ILogger
//{
//    public void Log()
//    {
//        Console.WriteLine("Logging to console from ConsoleLogger.");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Using default implementation
//        ILogger defaultLogger = new ILoggerImplementation();
//        defaultLogger.Log();

//        // Using overridden implementation
//        ILogger consoleLogger = new ConsoleLogger();
//        consoleLogger.Log();
//    }
//}

//// Helper class to demonstrate default interface method
//public class ILoggerImplementation : ILogger
//{
//    // No override, uses interface default
//}

#endregion
#region p8
//using System;

//public class Book
//{
//    public string Title { get; set; }
//    public string Author { get; set; }

//    // Default constructor
//    public Book()
//    {
//        Title = "Unknown Title";
//        Author = "Unknown Author";
//    }

//    // Constructor with only Title
//    public Book(string title)
//    {
//        Title = title;
//        Author = "Unknown Author";
//    }

//    // Constructor with Title and Author
//    public Book(string title, string author)
//    {
//        Title = title;
//        Author = author;
//    }

//    public void Display()
//    {
//        Console.WriteLine($"Title: {Title}, Author: {Author}");
//    }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        // Using default constructor
//        Book book1 = new Book();
//        book1.Display();

//        // Using constructor with Title only
//        Book book2 = new Book("1984");
//        book2.Display();

//        // Using constructor with Title and Author
//        Book book3 = new Book("The Alchemist", "Paulo Coelho");
//        book3.Display();
//    }
//}

#endregion
#region p9  Shape Series 
//using System;
//using System.Collections.Generic;

//// =================== Part 1: Shape Series ===================
//public interface IShapeSeries
//{
//    int CurrentShapeArea { get; set; }
//    void GetNextArea();
//    void ResetSeries();
//}

//public class SquareSeries : IShapeSeries
//{
//    private int currentSide = 1;
//    public int CurrentShapeArea { get; set; }

//    public void GetNextArea()
//    {
//        CurrentShapeArea = currentSide * currentSide;
//        currentSide++;
//    }

//    public void ResetSeries()
//    {
//        currentSide = 1;
//        CurrentShapeArea = 0;
//    }
//}

//public class CircleSeries : IShapeSeries
//{
//    private int currentRadius = 1;
//    public int CurrentShapeArea { get; set; }

//    public void GetNextArea()
//    {
//        CurrentShapeArea = (int)(Math.PI * currentRadius * currentRadius);
//        currentRadius++;
//    }

//    public void ResetSeries()
//    {
//        currentRadius = 1;
//        CurrentShapeArea = 0;
//    }
//}

//// Method to print first 10 areas
//public static void PrintTenShapes(IShapeSeries series)
//{
//    series.ResetSeries();
//    for (int i = 0; i < 10; i++)
//    {
//        series.GetNextArea();
//        Console.WriteLine(series.CurrentShapeArea);
//    }
//}

//// =================== Part 2: Shape Sorting ===================
//public class Shape : IComparable<Shape>
//{
//    public string Name { get; set; }
//    public double Area { get; set; }

//    public int CompareTo(Shape other)
//    {
//        return Area.CompareTo(other.Area);
//    }

//    public override string ToString()
//    {
//        return $"{Name}: {Area}";
//    }
//}

//// =================== Part 3: GeometricShape Hierarchy ===================
//public abstract class GeometricShape
//{
//    public double Dimension1 { get; set; }
//    public double Dimension2 { get; set; }

//    public abstract double CalculateArea();
//    public abstract double Perimeter { get; }
//}

//public class Triangle : GeometricShape
//{
//    public override double CalculateArea()
//    {
//        return 0.5 * Dimension1 * Dimension2;
//    }

//    public override double Perimeter
//    {
//        get
//        {
//            // Approximate as right triangle for simplicity
//            return Dimension1 + Dimension2 + Math.Sqrt(Dimension1 * Dimension1 + Dimension2 * Dimension2);
//        }
//    }
//}

//public class Rectangle : GeometricShape
//{
//    public override double CalculateArea()
//    {
//        return Dimension1 * Dimension2;
//    }

//    public override double Perimeter => 2 * (Dimension1 + Dimension2);
//}

//// =================== Part 4: Custom SelectionSort ===================
//public static class Sorting
//{
//    public static void SelectionSort(int[] numbers)
//    {
//        int n = numbers.Length;
//        for (int i = 0; i < n - 1; i++)
//        {
//            int minIndex = i;
//            for (int j = i + 1; j < n; j++)
//            {
//                if (numbers[j] < numbers[minIndex])
//                    minIndex = j;
//            }
//            // swap
//            int temp = numbers[i];
//            numbers[i] = numbers[minIndex];
//            numbers[minIndex] = temp;
//        }
//    }
//}

//// =================== Part 5: Factory Pattern ===================
//public class ShapeFactory
//{
//    public static GeometricShape CreateShape(string shapeType, double dim1, double dim2)
//    {
//        switch (shapeType.ToLower())
//        {
//            case "triangle":
//                return new Triangle { Dimension1 = dim1, Dimension2 = dim2 };
//            case "rectangle":
//                return new Rectangle { Dimension1 = dim1, Dimension2 = dim2 };
//            default:
//                throw new ArgumentException("Unknown shape type");
//        }
//    }
//}

//// =================== Main Program ===================
//class Program
//{
//    static void Main(string[] args)
//    {
//        // --- Part 1: Shape Series ---
//        Console.WriteLine("Square Series:");
//        PrintTenShapes(new SquareSeries());

//        Console.WriteLine("\nCircle Series:");
//        PrintTenShapes(new CircleSeries());

//        // --- Part 2: Shape Sorting ---
//        List<Shape> shapes = new List<Shape>
//        {
//            new Shape { Name = "Square", Area = 16 },
//            new Shape { Name = "Circle", Area = 28.27 },
//            new Shape { Name = "Rectangle", Area = 20 }
//        };

//        shapes.Sort();
//        Console.WriteLine("\nShapes sorted by area:");
//        foreach (var s in shapes)
//            Console.WriteLine(s);

//        // --- Part 3: GeometricShape Hierarchy ---
//        GeometricShape tri = new Triangle { Dimension1 = 3, Dimension2 = 4 };
//        GeometricShape rect = new Rectangle { Dimension1 = 5, Dimension2 = 6 };

//        Console.WriteLine("\nGeometric Shapes:");
//        Console.WriteLine($"Triangle Area: {tri.CalculateArea()}, Perimeter: {tri.Perimeter}");
//        Console.WriteLine($"Rectangle Area: {rect.CalculateArea()}, Perimeter: {rect.Perimeter}");

//        // --- Part 4: Custom SelectionSort ---
//        int[] areas = { 16, 28, 20, 9, 36 };
//        Sorting.SelectionSort(areas);
//        Console.WriteLine("\nSorted areas using SelectionSort:");
//        foreach (int area in areas)
//            Console.WriteLine(area);

//        // --- Part 5: Factory Pattern ---
//        GeometricShape f1 = ShapeFactory.CreateShape("triangle", 5, 2);
//        GeometricShape f2 = ShapeFactory.CreateShape("rectangle", 4, 7);

//        Console.WriteLine("\nShapes created using Factory:");
//        Console.WriteLine($"Triangle: Area={f1.CalculateArea()}, Perimeter={f1.Perimeter}");
//        Console.WriteLine($"Rectangle: Area={f2.CalculateArea()}, Perimeter={f2.Perimeter}");
//    }
//}

#endregion