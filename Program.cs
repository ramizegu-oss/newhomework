//1) Verilmiş n -ədədinin 3-ə və 7-ə bölünüb-bölünməməsini tapın.

//string input = Console.ReadLine();
//int inputint = int.Parse(input);

//string Halfer(int input)
//{
//    if(input%3==0 && input%7== 0)
//    {
//        string res = "True";
//        return res;
//    }
//    else
//    {
//        string res = "false";
//        return res;
//    }
//}

//Console.WriteLine(Halfer(inputint));


//-------------------------------------------------------------------------------



//2) n və m ədədləri verilir. Əgər n və m ədədləri hər ikisi cütdürsə n və m ədədlərinin cəmini hesablayın.


//Console.WriteLine("Write number 1:");
//string inputn = Console.ReadLine();

//Console.WriteLine("Write number 2:");
//string inputm = Console.ReadLine();

//int n = int.Parse(inputn);
//int m = int.Parse(inputm);


//string Compaire(int n, int m) {

//    if (n%2==0 && m%2==0)
//    {
//        int sum = n+m;
//        string transform = sum.ToString();
//        return transform;

//    }
//    else
//    {
//        string res = "false";
//        return res;
//    }

//}

//Console.WriteLine(Compaire(n, m)); 



//-------------------------------------------------------------------------------------



//3) Verilmis n ve m (n<m) ededleri arasindaki tek ededlerin sayini tapin.

//Console.WriteLine("Enter num 1:");
//string inputn = Console.ReadLine();
//Console.WriteLine("Enter num 2:");
//string inputm = Console.ReadLine();

//int n = int.Parse(inputn);
//int m = int.Parse(inputm);

//int Counter(int n,int m)
//{
//    int count = 0;
//    while (n <= m)
//    {
//        if (n % 2 == 1)
//        {
//            count++;
//            n++;
//        }
//        else
//        {
//            n++;
//        }
//    }
//    return count;
//}

//Console.WriteLine(Counter(n, m)); 


//------------------------------------------------------------------------------


//4) Verilmis n ve m (n<m) ededleri arasindaki tek ededlerin cemini tapin.

//Console.WriteLine("Enter num 1:");
//string inputn = Console.ReadLine();
//Console.WriteLine("Enter num 2:");
//string inputm = Console.ReadLine();

//int n = int.Parse(inputn);
//int m = int.Parse(inputm);

//int Counter(int n, int m)
//{
//    int sum = 0;
//    while (n <= m)
//    {
//        if (n % 2 == 1)
//        {
//            sum += n;
//            n++;
//        }
//        else
//        {
//            n++;
//        }
//    }
//    return sum;
//}

//Console.WriteLine(Counter(n, m));


//--------------------------------------------------------------------

//5)Verilmish arrayin icindeki tek ededlerin cemini tapin.

//int[] arr = [1,2,5,6,7,9,8,6,3,88];
//int sum = 0;

//foreach (var item in arr)
//{
//    if (item % 2 == 1)
//    {
//        sum += item;
//    }
//}
//Console.WriteLine(sum);

//------------------------------------------------------

//6)Verilmish arrayin icindeki cut ededlerin sayini tapin.


//int[] arr = [1, 2, 5, 6, 7, 9, 8, 6, 3, 88];
//int count = 0;

//foreach (var item in arr)
//{
//    if (item % 2 == 0)
//    {
//        count++;
//    }
//}
//Console.WriteLine(count);

//------------------------------------------------------------------------------


//7) Verilmis n tam ededinin sade ve ya murekkeb oldugunu tapin.

//Console.WriteLine("enter number:");
//string numn = Console.ReadLine();

//int n = int.Parse(numn);
//int startnum = 2;
//string status = "sade";

//while (startnum<n)
//{
//    if (n % startnum == 0)
//    {
//        status = "murekkeb";
//    }
//    startnum++;
//}

//Console.WriteLine(status);


//----------------------------------------------------------------------


//8)Verilmish arrayin-in elementlerinin icinden 1-20 arasinda olanlarinin hasilini tapmaq.
//Mes ([1,3,55,6,33], cavab : 18).

//int[] arr = [1, 2, 5, 4, 88, 77, 44, 21, 20, 19];
//int hasil = 1;

//foreach (var item in arr)
//{
//    if (item>1 && item<=20)
//    {
//        hasil *= item;
//    }
//}
//Console.WriteLine($"hasili:{hasil}");



//-----------------------------------------------------------------------


//9)Verilmish arrayin elementlerininden cut olanlarinin ceminin kvadratini tapmaq.

//int[] arr = [1, 2, 5, 4, 88, 77, 44, 21, 20, 19];
//int sum = 0;
//foreach (var item in arr)
//{
//    if (item % 2 == 0)
//    {
//        sum += item;
//    }
//    else
//    {
//        continue;
//    }
//}
//Console.WriteLine(sum*sum);


