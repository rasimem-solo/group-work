#region Task1
//int sum = 0;
//for (int i = 2; i <= 100; i+=2)
//{
//    sum += i;
//}
//Console.WriteLine(sum);
#endregion

#region Task2
//Console.Write("Enter a number: ");
//int n = Convert.ToInt32(Console.ReadLine());

//if (n <= 1)
//{
//    Console.WriteLine("Ne sade, ne murekkeb");
//}
//else if (n == 2 || n == 3 || n == 5 || n == 7)
//{
//    Console.WriteLine("Sadedir");
//}
//else if (n % 2 == 0 || n % 3 == 0 || n % 5 == 0 || n % 7 == 0)
//{
//    Console.WriteLine("Murekkebdir");
//}
//else
//{
//    Console.WriteLine("Sadedir");
//}
#endregion

#region Task3
//Console.WriteLine("Enter your number: ");
//int n = Convert.ToInt32(Console.ReadLine());

//if (n < 0)
//{
//    n = -n;
//}

//int d = 1;
//for (int t = n; t >= 10; t = t / 10)
//{
//    d = d * 10;
//}

//for (int i = d; i > 0; i = i / 10)
//{
//    Console.WriteLine(n / i % 10 + " ");
//}
#endregion

#region Task4
//Console.WriteLine("Enter your number: ");
//int n = Convert.ToInt32(Console.ReadLine());

//if (n <= 0)
//{
//    Console.WriteLine("Quvveti deyil");
//}
//else
//{
//    for (int i = 0; n % 2 == 0; i++)
//    {
//        n = n / 2;
//    }

//    if (n == 1)
//    {
//        Console.WriteLine("Quvvetidir");
//    }
//    else
//    {
//        Console.WriteLine("Quvveti deyil");
//    }
//}
#endregion

#region Task5
//Console.WriteLine("Enter your number: "); 
//int M = Convert.ToInt32(Console.ReadLine());
//int number = 0;

//for (int i = 1; i <= M; i++)
//{
//    if (i % 3 == 0)
//    {
//        number += 1;
//    }
//}
//Console.WriteLine(number);
#endregion

#region Task6
//Console.WriteLine("Enter your number: ");
//int n = Convert.ToInt32(Console.ReadLine());

//if (n == 0)
//{
//    Console.WriteLine("Sifira bolmek olmaz");
//}
//if (n < 0)
//{
//    n = -n;
//}
//for (int i = 1; i <= n; i++)
//{
//    if (n % i == 0)
//    {
//        Console.WriteLine(i);
//    }
//}
#endregion

#region Task7
//Console.WriteLine("Enter x's value: ");
//int x = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter y's value: ");
//int y = Convert.ToInt32(Console.ReadLine());

//int z = 0;

//z = x - 1;

//if (z % y == 0)
//{
//    Console.WriteLine(z);
//}
//else
//{
//    Console.WriteLine("-1");
//}
#endregion

#region Task8
//Console.WriteLine("Enter your number: ");
//int n = Convert.ToInt32(Console.ReadLine());
//int x = 0;
//int y = 0;
//int z = 0;

//x = n / 100;
//y = n / 10 % 10;
//z = n % 10;
//Console.WriteLine("The multiplication: " + (x * y * z));
#endregion

#region Task9
//Console.WriteLine("Enter your first product's price: ");
//int product1 = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter your second product's price: ");
//int product2 = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter your third product's price: ");
//int product3 = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("The total value is: " + (product1 + product2));
#endregion

#region Task10
//Console.WriteLine("Enter x's value: ");
//int x = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter y's value: ");
//int y = Convert.ToInt32(Console.ReadLine());

//Console.WriteLine("Enter z's value: ");
//int z = Convert.ToInt32(Console.ReadLine());

//int max = x;

//if (y < max)
//{
//    max = y;
//}

//if (z < max)
//{
//    max = z;
//}

//Console.WriteLine("The smallest number is: " + max);
#endregion

#region Task1
//int[] arr = { 5, 4, 6 };

//for (int i = 0; i < arr.Length; i++)
//{
//  int f = 1;
//  for (int j = 2; j <= arr[i]; j++)
//{
//      f *= j;
//}
//arr[i] = f;
//}
//for (int i = 0; i < arr.Length; i++)
//{
//    Console.WriteLine(arr[i] + " ");
//}
#endregion

#region Task2
int[] arr = { 8, 9, 56, 4, 785, 45 };
int max = arr[0];
for (int i = 1; i < arr.Length; i++)
{
    if (arr[i] > max)
    {
        max = arr[i];
    }
}
Console.WriteLine("Max element: " + max);
#endregion

#region Task3

#endregion