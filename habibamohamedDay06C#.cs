using System;

#region Problem 1 - Struct Point
public struct point
{
    public int x;
    public int y;
    public point(int x, int y)
    {
        int x = 0;
        int y = 0;
    }
    public point(int x, int y)
    {
        int x = x;
        int y = y;

    }
    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    /*
     Question: Why can't a struct inherit from another struct or class in C#?

     Answer:
     - Structs are value types.
     - C# does not support multiple inheritance.
     - All structs implicitly inherit from System.ValueType.
     - Allowing struct inheritance would break value-type memory behavior.
     - Therefore, structs cannot inherit from other structs or classes.
    */
}
#endregion

#region problem 2 : class
class TypeA {
    private int F = 10;
    internal int G = 20;
    public int H = 30;

    public void showvalue()
    {
        console.writeline($"inside class : F={F}, G={G} , H={H}")
    }
    /*
 Question: How do access modifiers impact the scope and visibility of a class member?

 Answer:
 - private  → Accessible only inside the same class.
 - internal → Accessible inside the same project/assembly.
 - public   → Accessible from anywhere.
 - protected → Accessible inside derived classes.
 Access modifiers enforce encapsulation and control visibility.
*/

    #endregion
}

#region problem 3: struct employee
public struct employee
{
    private int Empid;
    private string name;
    private double salary;

    public employee(int id , string Name , double Salary)
    {
        Empid = id;
        name = Name;
        salary = Salary;
    }
    public string getname()
    {
        return name;
    }
    public string setname( string name)
    {
        name = name;

    }
    public double SalaryProperty
    {
        get { return Salary; }
        set
        {
            if (value >= 0)
                Salary = value;
        }
    }

    public override string ToString()
    {
        return $"ID: {EmpId}, Name: {Name}, Salary: {Salary}";
    }
}
/*
 Question: Why is encapsulation critical in software design?

 Answer:
 - Protects data from unauthorized access.
 - Prevents invalid object states.
 - Improves maintainability.
 - Makes code more secure and flexible.
 - Hides internal implementation details.
*/

#endregion
}
#region Problem 4 - Constructor Overloading in Struct

public struct PointOverloaded
{
    public int X;
    public int Y;

    // Constructor 1 → X specific, Y = 0
    public PointOverloaded(int x)
    {
        X = x;
        Y = 0;
    }

    // Constructor 2 → X and Y specific
    public PointOverloaded(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"Point Coordinates => X: {X}, Y: {Y}";
    }
}

/*
 Question: What are constructors in structs?

 Answer:
 - Constructors are special methods used to initialize struct fields.
 - Struct constructors must initialize ALL fields.
 - Structs always have an implicit default constructor.
 - They allow constructor overloading like classes.
*/

#endregion
#region Problem 5 - Value Type vs Reference Type

public class EmployeeClass
{
    public string Name;
}

public class TestValueReference
{
    public static void ModifyPoint(Point p)
    {
        p.X = 999;
    }

    public static void ModifyEmployee(EmployeeClass emp)
    {
        emp.Name = "Modified";
    }
}

/*
 Question: How does memory allocation differ for structs and classes in C#?

 Answer:
 - Structs → Value types → Stored in stack (usually).
   Passing creates a copy.
 - Classes → Reference types → Stored in heap.
   Passing copies the reference, not the object.
 - Struct = independent copy.
 - Class = shared reference.
*/

#endregion


#region Problem 6 - Custom ToString Formatting

public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    // Modified ToString with custom formatting
    public override string ToString()
    {
        return $"Point => [ X Coordinate: {X} , Y Coordinate: {Y} ]";
    }

    /*
     Question: How does overriding methods like ToString() improve code readability?

     Answer:
     - Provides meaningful output instead of default type name.
     - Makes debugging easier.
     - Improves logging clarity.
     - Enhances maintainability.
     - Makes objects self-descriptive when printed.
    */
}

#endregion


#region Problem 7 - Value Type vs Reference Type

public class Employee
{
    public string Name;
    public int Age;
}

public class Demo
{
    // Method receiving struct (Value Type)
    public static void ModifyPoint(Point p)
    {
        p.X = 999;   // modifies copy only
        p.Y = 999;
    }

    // Method receiving class (Reference Type)
    public static void ModifyEmployee(Employee e)
    {
        e.Name = "Modified Name";
        e.Age = 99;
    }

    /*
     Question: How does memory allocation differ for structs and classes in C#?

     Answer:
     - Structs are Value Types:
       * Stored in stack (in most cases).
       * Passing to a method creates a copy.
       * Changes inside method do NOT affect original object.

     - Classes are Reference Types:
       * Stored in heap.
       * Variable holds a reference (memory address).
       * Passing to method copies the reference.
       * Changes inside method affect original object.

     - Struct = independent copy.
     - Class = shared reference.
    */
}

#endregion


#region Test Program

class Program
{
    static void Main()
    {
        // -------- Test Custom ToString --------
        Point p1 = new Point(1, 2);
        Point p2 = new Point(5, 10);
        Point p3 = new Point(100, 200);

        Console.WriteLine("Printing Multiple Points:");
        Console.WriteLine(p1);
        Console.WriteLine(p2);
        Console.WriteLine(p3);

        Console.WriteLine("----------------------------------");

        // -------- Test Value Type Behavior --------
        Point originalPoint = new Point(10, 20);
        Console.WriteLine("Before ModifyPoint: " + originalPoint);

        Demo.ModifyPoint(originalPoint);
        Console.WriteLine("After ModifyPoint: " + originalPoint);
        // No change because struct is passed by value

        Console.WriteLine("----------------------------------");

        // -------- Test Reference Type Behavior --------
        Employee emp = new Employee { Name = "Ali", Age = 30 };

        Console.WriteLine("Before ModifyEmployee: " + emp.Name + ", " + emp.Age);

        Demo.ModifyEmployee(emp);
        Console.WriteLine("After ModifyEmployee: " + emp.Name + ", " + emp.Age);
        // Changed because class is reference type
    }
}

#endregion


}