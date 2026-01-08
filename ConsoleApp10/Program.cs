// class Journal
// {
//
//     private int employeesCount;
//     
//     public int EmployeesCount
//     {
//         get => employeesCount;
//         set
//         {
//             if (value < 0)
//                 throw new ArgumentException("Количество сотрудников не может быть отрицательным");
//             employeesCount = value;
//         }
//     }
//
//     public Journal(int employeesCount)
//     {
//         EmployeesCount = employeesCount;
//     }
//
//     public static Journal operator +(Journal journal, int value)
//     {
//         return new Journal(journal.EmployeesCount + value);
//     }
//
//     public static Journal operator -(Journal journal, int value)
//     {
//         return new Journal(journal.EmployeesCount - value);
//     }
//
//     public static bool operator ==(Journal a, Journal b)
//     {
//         if (ReferenceEquals(a, b))
//             return true;
//         if (a is null || b is null)
//             return false;
//
//         return a.EmployeesCount == b.EmployeesCount;
//     }
//     
//     public static bool operator !=(Journal a, Journal b)
//     {
//         return !(a == b);
//     }
//     public static bool operator <(Journal a, Journal b)
//     {
//         return a.EmployeesCount < b.EmployeesCount;
//     }
//     public static bool operator >(Journal a, Journal b)
//     {
//         return a.EmployeesCount > b.EmployeesCount;
//     }
//     public override bool Equals(object obj)
//     {
//         if (obj is Journal other)
//             return EmployeesCount == other.EmployeesCount;
//         return false;
//     }
//     public override int GetHashCode()
//     {
//         return EmployeesCount.GetHashCode();
//     }
// }
//
//
// class Program
// {
//     static void Main()
//     {
//         Journal j1 = new Journal(10);
//         Journal j2 = new Journal(15);
//
//         j1 = j1 + 5;
//         j2 = j2 - 3;
//
//         Console.WriteLine(j1.EmployeesCount);
//         Console.WriteLine(j2.EmployeesCount);
//
//         Console.WriteLine(j1 == j2);
//         Console.WriteLine(j1 != j2);
//         Console.WriteLine(j1 > j2);
//         Console.WriteLine(j1 < j2);
//         Console.WriteLine(j1.Equals(j2));
//     }
// }

// class Shop
// {
//     private double area;
//     
//     public double Area
//     {
//         get => area;
//         set
//         {
//             if (value < 0)
//                 throw new ArgumentException("Площадь магазина не может быть отрицательной");
//             area = value;
//         }
//     }
//
//     public Shop(double area)
//     {
//         Area = area;
//     }
//
//     public static Shop operator +(Shop shop, double value)
//     {
//         return new Shop(shop.Area + value);
//     }
//
//     public static Shop operator -(Shop shop, double value)
//     {
//         return new Shop(shop.Area - value);
//     }
//
//     public static bool operator ==(Shop a, Shop b)
//     {
//         if (ReferenceEquals(a, b))
//             return true;
//         if (a is null || b is null)
//             return false;
//
//         return a.Area == b.Area;
//     }
//
//     public static bool operator !=(Shop a, Shop b)
//     {
//         return !(a == b);
//     }
//
//     public static bool operator <(Shop a, Shop b)
//     {
//         return a.Area < b.Area;
//     }
//
//     public static bool operator >(Shop a, Shop b)
//     {
//         return a.Area > b.Area;
//     }
//
//     public override bool Equals(object obj)
//     {
//         if (obj is Shop other)
//             return Area == other.Area;
//         return false;
//     }
//
//     public override int GetHashCode()
//     {
//         return Area.GetHashCode();
//     }
// }
//
//
// class Program
// {
//     static void Main()
//     {
//         Shop s1 = new Shop(120.5);
//         Shop s2 = new Shop(150.0);
//         s1 = s1 + 30;
//         s2 = s2 - 20;
//         Console.WriteLine($"Площадь s1: {s1.Area}");
//         Console.WriteLine($"Площадь s2: {s2.Area}");
//         Console.WriteLine(s1 == s2);
//         Console.WriteLine(s1 != s2);
//         Console.WriteLine(s1 > s2);
//         Console.WriteLine(s1 < s2);
//         Console.WriteLine(s1.Equals(s2));
//     }
// }


// class Employee
// {
//     private decimal salary;
//
//     public decimal Salary
//     {
//         get => salary;
//         set
//         {
//             if (value < 0)
//                 throw new ArgumentException("Заработная плата не может быть отрицательной");
//             salary = value;
//         }
//     }
//
//     public Employee(decimal salary)
//     {
//         Salary = salary;
//     }
//
//     public static Employee operator +(Employee employee, decimal value)
//     {
//         return new Employee(employee.Salary + value);
//     }
//
//     public static Employee operator -(Employee employee, decimal value)
//     {
//         return new Employee(employee.Salary - value);
//     }
//
//     public static bool operator ==(Employee a, Employee b)
//     {
//         if (ReferenceEquals(a, b))
//             return true;
//         if (a is null || b is null)
//             return false;
//
//         return a.Salary == b.Salary;
//     }
//
//     public static bool operator !=(Employee a, Employee b)
//     {
//         return !(a == b);
//     }
//
//     public static bool operator <(Employee a, Employee b)
//     {
//         return a.Salary < b.Salary;
//     }
//
//     public static bool operator >(Employee a, Employee b)
//     {
//         return a.Salary > b.Salary;
//     }
//
//     public override bool Equals(object obj)
//     {
//         if (obj is Employee other)
//             return Salary == other.Salary;
//         return false;
//     }
//
//     public override int GetHashCode()
//     {
//         return Salary.GetHashCode();
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         Employee e1 = new Employee(15000m);
//         Employee e2 = new Employee(18000m);
//         e1 = e1 + 3000m;
//         e2 = e2 - 2000m;
//         Console.WriteLine($"Зарплата e1: {e1.Salary}");
//         Console.WriteLine($"Зарплата e2: {e2.Salary}");
//         Console.WriteLine(e1 == e2);
//         Console.WriteLine(e1 != e2);
//         Console.WriteLine(e1 > e2);
//         Console.WriteLine(e1 < e2);
//         Console.WriteLine(e1.Equals(e2));
//     }
// }


// class Matrix
// {
//     private double[,] data;
//
//     public int Rows { get; }
//     public int Columns { get; }
//
//     public double this[int row, int col]
//     {
//         get => data[row, col];
//         set => data[row, col] = value;
//     }
//
//     public Matrix(int rows, int columns)
//     {
//         if (rows <= 0 || columns <= 0)
//             throw new ArgumentException("Размеры матрицы должны быть положительными");
//
//         Rows = rows;
//         Columns = columns;
//         data = new double[rows, columns];
//     }
//
//     public static Matrix operator +(Matrix a, Matrix b)
//     {
//         if (a.Rows != b.Rows || a.Columns != b.Columns)
//             throw new InvalidOperationException("Матрицы должны быть одного размера");
//
//         Matrix result = new Matrix(a.Rows, a.Columns);
//
//         for (int i = 0; i < a.Rows; i++)
//         for (int j = 0; j < a.Columns; j++)
//             result[i, j] = a[i, j] + b[i, j];
//
//         return result;
//     }
//
//     public static Matrix operator -(Matrix a, Matrix b)
//     {
//         if (a.Rows != b.Rows || a.Columns != b.Columns)
//             throw new InvalidOperationException("Матрицы должны быть одного размера");
//
//         Matrix result = new Matrix(a.Rows, a.Columns);
//
//         for (int i = 0; i < a.Rows; i++)
//         for (int j = 0; j < a.Columns; j++)
//             result[i, j] = a[i, j] - b[i, j];
//
//         return result;
//     }
//
//     public static Matrix operator *(Matrix a, Matrix b)
//     {
//         if (a.Columns != b.Rows)
//             throw new InvalidOperationException("Число столбцов первой матрицы должно совпадать с числом строк второй");
//
//         Matrix result = new Matrix(a.Rows, b.Columns);
//
//         for (int i = 0; i < a.Rows; i++)
//         {
//             for (int j = 0; j < b.Columns; j++)
//             {
//                 for (int k = 0; k < a.Columns; k++)
//                 {
//                     result[i, j] += a[i, k] * b[k, j];
//                 }
//             }
//         }
//
//         return result;
//     }
//
//     public static Matrix operator *(Matrix matrix, double number)
//     {
//         Matrix result = new Matrix(matrix.Rows, matrix.Columns);
//
//         for (int i = 0; i < matrix.Rows; i++)
//         for (int j = 0; j < matrix.Columns; j++)
//             result[i, j] = matrix[i, j] * number;
//
//         return result;
//     }
//
//     public static bool operator ==(Matrix a, Matrix b)
//     {
//         if (ReferenceEquals(a, b))
//             return true;
//         if (a is null || b is null)
//             return false;
//         if (a.Rows != b.Rows || a.Columns != b.Columns)
//             return false;
//
//         for (int i = 0; i < a.Rows; i++)
//         for (int j = 0; j < a.Columns; j++)
//             if (a[i, j] != b[i, j])
//                 return false;
//
//         return true;
//     }
//
//     public static bool operator !=(Matrix a, Matrix b)
//     {
//         return !(a == b);
//     }
//
//     public override bool Equals(object obj)
//     {
//         if (obj is Matrix other)
//             return this == other;
//         return false;
//     }
//
//     public override int GetHashCode()
//     {
//         return Rows.GetHashCode() ^ Columns.GetHashCode();
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         Matrix A = new Matrix(2, 2);
//         Matrix B = new Matrix(2, 2);
//
//         A[0, 0] = 1; A[0, 1] = 2;
//         A[1, 0] = 3; A[1, 1] = 4;
//
//         B[0, 0] = 5; B[0, 1] = 6;
//         B[1, 0] = 7; B[1, 1] = 8;
//
//         Matrix C = A + B;
//         Matrix D = A * B;
//         Matrix E = A * 2;
//
//         Console.WriteLine(C[0, 0]);
//         Console.WriteLine(D[0, 0]);
//         Console.WriteLine(E[1, 1]);
//         Console.WriteLine(A == B);
//     }
// }