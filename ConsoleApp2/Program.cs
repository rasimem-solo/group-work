#region Task1
//int[] array = { 156, 223, 31, 4, 90 };
//int sum = 0;
//for (int i = 0; i < array.Length; i++)
//{
//     sum += array[i];
//}
//Console.WriteLine(sum);
#endregion

#region Task2
//int[] array = { 156, 223, 31, 4, 90 };
//int max = array[0];

//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] > max)
//    {
//        max = array[i];
//    }
//}
//Console.WriteLine(max);
#endregion

#region Task3
//int[] array = { 156, 223, 31, 4, 90 };
//Console.WriteLine(array[0] + array[array.Length - 1]);
#endregion

#region Task4
//int n = Convert.ToInt32(Console.ReadLine());

//for (; n % 2 == 0; n = n / 2)
//{
//}

//if (n == 1)
//{
//    Console.WriteLine("Quvvetidir");
//}
//else
//{
//    Console.WriteLine("Quvveti deyil");
//}
#endregion

#region Task5
//Console.WriteLine("Ededi daxil edin: ");
//int n = Convert.ToInt32(Console.ReadLine());

//if (n < 0)
//{
//    n = -n;
//}

//int count = 1;

//for (int i = n; i >= 10; i = i / 10)
//{
//    count++;
//}

//Console.WriteLine(count);
#endregion

#region Task6
//int[] array = { 156, 223, 31, 4, 90, -90, -56, 8, -5 };
//for (int i = 0; i < array.Length; i++)
//{
//    if (array[i] > 0)
//    {
//        array[i] += 2;
//    }
//    Console.WriteLine(array[i]);
//}
#endregion

#region Task7
{
    int[] arr = { 1, 2, 3, 2, 4, 2 };

    Console.Write("Axtarilan eded: ");
    int axtaris = Convert.ToInt32(Console.ReadLine());

    int count = 0;

    for (int i = 0; i < arr.Length; i++)
    {
        if (arr[i] == axtaris)
        {
            count++;
        }
    }
    if (count > 0)
    {
        Console.WriteLine($"Eded {axtaris} arrayda {count} defe ishtirak edir.");
    }
    else
    {
        Console.WriteLine($"Eded {axtaris} arrayda yoxdur.");
    }
}
#endregion