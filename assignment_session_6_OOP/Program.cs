using System.Security.Cryptography;

namespace assignment_session_6_OOP
{
    using project03class;
    using System.Net.Http.Headers;

    internal class Program
    {
        public static void sharp() { 
        
        for (int i = 0; i < 50; i++) {
                Console.Write("*");
            }
            Console.WriteLine("");
        }
        static void Main(string[] args)
        {
            #region Project01

            #region Q1,2,3
            //Point_3D point = new Point_3D(10, 10, 10);
            //Console.WriteLine(point); 
            #endregion
            #region Q4,5,6
            //   Console.WriteLine("Enter  X1");
            //   int.TryParse(Console.ReadLine(), out int x1);
            //   Console.WriteLine("Enter  Y1");
            //   int y1;
            //   y1 = int.Parse(Console.ReadLine());
            //   Console.WriteLine("Enter  Z1");
            //   int z1 = Convert.ToInt32(Console.ReadLine());
            //   Point_3D p1 = new Point_3D(x1, y1, z1);

            //   Console.WriteLine("Enter  X2");
            //   int.TryParse(Console.ReadLine(), out int x2);
            //   Console.WriteLine("Enter  Y2");
            //   int y2;
            //   y2 = int.Parse(Console.ReadLine());
            //   Console.WriteLine("Enter  Z2");
            //   int z2 = Convert.ToInt32(Console.ReadLine());
            //   Point_3D p2 = new Point_3D(x2, y2, z2);
            //   if (p2 == p1) { Console.WriteLine("yes work p2==p1"); }
            //   else Console.WriteLine("no work p2==p1");
            //   sharp();
            //   // عمل مصفوفه بالبانات مختلفه
            //   Point_3D[] points =
            //{
            //      new Point_3D(10,20,46),
            //    new Point_3D (30,51,15),
            //    new Point_3D (45,12,12)

            //  };
            //   Console.WriteLine("sort By (X)");
            //   Array.Sort(points);
            //   for (int i = 0; i < points.Length; i++)
            //   {
            //       Console.WriteLine(points[i]);
            //   }
            //   sharp();
            //   Console.WriteLine("sort By (Y)");
            //   Array.Sort(points, new SortBy__Y_());
            //   for (int i = 0; i < points.Length; i++)
            //   {
            //       Console.WriteLine(points[i]);
            //   }
            //   sharp();
            //   p2 = (Point_3D)p1.Clone();
            //   Console.WriteLine("Hash code");
            //   Console.WriteLine(p1);
            //   Console.WriteLine(p1.GetHashCode());
            //   Console.WriteLine(p2);
            //   Console.WriteLine(p2.GetHashCode()); 
            #endregion



            #endregion

            #region Project02
            //Console.WriteLine($"Add ={Maths.Add(5, 6)}");
            //Console.WriteLine($"Subtract ={Maths.Subtract(5, 6)}");
            //Console.WriteLine($"Multipy ={Maths.Multipy(5, 6)}");
            //Console.WriteLine($"Divide ={Maths.Divide(5, 6)}");





            #endregion

            #region Project03

            //Console.WriteLine("Hallo ");
            //Console.WriteLine("Enter Name");
            //string? name = Console.ReadLine();
            //Console.WriteLine("Enter between (Regular, Premium, or Guest)");
            //string? type = Console.ReadLine()?.ToLower();


            //if (type == "regular")
            //{


            //    PercentageDiscount per = new PercentageDiscount();
            //    per.percentage = 5;
            //    Console.WriteLine("Enter Price ");
            //    int.TryParse(Console.ReadLine(), out int value);
            //    Console.WriteLine("Enter Quantity ");
            //    int.TryParse(Console.ReadLine(), out int Q);
            //    decimal g = per.CalculateDiscount(value, Q);
            //    Console.WriteLine($"total price {value}");
            //    Console.WriteLine($"discount 5% ={g}pound");
            //    Console.WriteLine($"Price After Discount={value - g}");

            //}

            //else if (type == "premium")
            //{
            //    FlatDiscount f = new FlatDiscount(100);
            //    Console.WriteLine("Enter Price ");
            //    int.TryParse(Console.ReadLine(), out int value);
            //    Console.WriteLine("Enter Quantity ");
            //    int.TryParse(Console.ReadLine(), out int Q);
            //    decimal h = f.CalculateDiscount(value, Q);
            //    Console.WriteLine($"total price {value}");
            //    Console.WriteLine($"discount 100 Pound ");
            //    Console.WriteLine($"Price After Discount={value - h}");

            //}
            //else if (type == "guest")
            //{
            //    Console.WriteLine("Enter Price ");
            //    int.TryParse(Console.ReadLine(), out int value);
            //    Console.WriteLine("Enter Quantity ");
            //    int.TryParse(Console.ReadLine(), out int Q);
            //    Console.WriteLine("No discount ");
            //    Console.WriteLine($"total price {value}");
            //    Console.WriteLine($"Price After Discount={value}");
            //}

            //else Console.WriteLine("inValid");
            //Console.WriteLine("Thank You \n see you soon");



            #endregion
        }
    }
}
