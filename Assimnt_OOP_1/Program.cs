namespace Assimnt_OOP_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 2
            #region  Question 1
            //Console.WriteLine("--- Days of the week ---");
            //Console.WriteLine(WeekDays.Monday);
            //Console.WriteLine(WeekDays.Tuesday);
            //Console.WriteLine(WeekDays.Wednesday);
            //Console.WriteLine(WeekDays.Thursday);
            //Console.WriteLine(WeekDays.Friday);
            //Console.WriteLine(WeekDays.Saturday);
            //Console.WriteLine(WeekDays.Sunday);
            #endregion


            #region Question 2
            //Person[] people = new Person[3];
            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"Enter name for person {i + 1}:");
            //    string? name = Console.ReadLine();
            //    Console.WriteLine($"Enter age for person {i + 1}:");
            //    int age;
            //    while (!int.TryParse(Console.ReadLine(), out age) || age < 0)
            //    {
            //        Console.WriteLine("Invalid input. Please enter a valid non-negative integer for age:");
            //    }
            //    people[i] = new Person { Name = name, Age = age };
            //}

            //Console.WriteLine("\nYou entered:");
            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.WriteLine($"Person {i + 1}: Name = {people[i].Name}, Age = {people[i].Age}");
            //}


            #endregion


            #region Question 3
            //Console.WriteLine("\n--- Season Months Finder ---");


            //Console.WriteLine("Enter a season (Spring, Summer, Autumn, Winter):");
            //if(Enum.TryParse<Season>(Console.ReadLine(), true, out Season season))
            //{
            //    Console.WriteLine($"{season} months are: ");
            //    switch (season)
            //    {
            //        case Season.Spring:
            //            Console.WriteLine("March, April, May");
            //            break;
            //        case Season.Summer:
            //            Console.WriteLine("June, July, August");
            //            break;
            //        case Season.Autumn:
            //            Console.WriteLine("September, October, November");
            //            break;
            //        case Season.Winter:
            //            Console.WriteLine("December, January, February");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid season entered.");
            //}


            #endregion


            #region Question 4

            // Console.WriteLine("\n--- Permissions Control Panel ---");

            //Permissions userPermissions = Permissions.Read | Permissions.Write;
            //Console.WriteLine($"Current Permissions: {userPermissions}");
            //Console.WriteLine("Enter a permission to check (Read, Write, Execute, Delete):");
            //string? input = Console.ReadLine();
            //if (Enum.TryParse<Permissions>(input, true, out Permissions permissionToCheck))
            //{
            //    bool hasPermission = (userPermissions & permissionToCheck) == permissionToCheck;
            //    Console.WriteLine($"User has {permissionToCheck} permission: {hasPermission}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid permission entered.");
            //}
            //Console.WriteLine("Enter a permission to add (Read, Write, Execute, Delete):");
            //input = Console.ReadLine();
            //if (Enum.TryParse<Permissions>(input, true, out Permissions permissionToAdd))
            //{
            //    userPermissions |= permissionToAdd;
            //    Console.WriteLine($"Updated Permissions: {userPermissions}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid permission entered.");
            //}
            //Console.WriteLine("Enter a permission to remove (Read, Write, Execute, Delete):");
            //input = Console.ReadLine();
            //if (Enum.TryParse<Permissions>(input, true, out Permissions permissionToRemove))
            //{
            //    userPermissions &= ~permissionToRemove;
            //    Console.WriteLine($"Updated Permissions: {userPermissions}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid permission entered.");
            //}



            #endregion



            #region Question 5

            //Console.WriteLine("\n--- Distance Calculator ---");
            //Console.WriteLine("Enter the coordinates for the first point:");
            //Console.Write("Enter X1: ");

            //double x1 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y1: ");
            //double y1 = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter the coordinates for the second point:");
            //Console.Write("Enter X2: ");
            //double x2 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y2: ");
            //double y2 = Convert.ToDouble(Console.ReadLine());
            //double distance = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
            //Console.WriteLine($"The distance between the points ({x1}, {y1}) and ({x2}, {y2}) is: {distance}");

            #endregion



            #region Question 6
            //Console.WriteLine("\n--- Distance Calculator ---");
            //Console.WriteLine("Enter the coordinates for the first point:");
            //Console.Write("Enter X1: ");
            //double x1 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y1: ");
            //double y1 = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine("Enter the coordinates for the second point:");
            //Console.Write("Enter X2: ");
            //double x2 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y2: ");
            //double y2 = Convert.ToDouble(Console.ReadLine());
            //double distance = Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
            //Console.WriteLine($"The distance between the points ({x1}, {y1}) and ({x2}, {y2}) is: {distance}");
            //Console.WriteLine("Enter the coordinates for the third point:");
            //Console.Write("Enter X3: ");
            //double x3 = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y3: ");
            //double y3 = Convert.ToDouble(Console.ReadLine());
            //double distance2 = Math.Sqrt(Math.Pow(x3 - x2, 2) + Math.Pow(y3 - y2, 2));
            //Console.WriteLine($"The distance between the points ({x2}, {y2}) and ({x3}, {y3}) is: {distance2}");
            //double totalDistance = distance + distance2;
            //Console.WriteLine($"The total distance between the three points is: {totalDistance}");




            #endregion



            #region Question 7
            //Console.WriteLine("\n--- Find The Oldest Person ---");

            //Person[] people = new Person[3];
            //for (int i = 0; i < 3; i++)
            //{
            //     Console.WriteLine($"Enter name for person {i + 1}:");
            //    string? name = Console.ReadLine();
            //    Console.WriteLine($"Enter age for person {i + 1}:");
            //    int age;
            //    while (!int.TryParse(Console.ReadLine(), out age) || age < 0)
            //    {
            //        Console.WriteLine("Invalid input. Please enter a valid non-negative integer for age:");
            //    }
            //    people[i] = new Person { Name = name, Age = age };
            //}

            //Person oldestPerson = people[0];

            //for (int i = 1; i < people.Length; i++)
            //{
            //    if (people[i].Age > oldestPerson.Age)
            //    {
            //        oldestPerson = people[i];
            //    }
            //}
            //Console.WriteLine($"The oldest person is {oldestPerson.Name} with age {oldestPerson.Age}.");


            #endregion

            #endregion
        }
    }
}
