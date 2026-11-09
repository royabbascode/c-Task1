#region task1

//İki ədəd daxil edin. Onların cəmini hesablayıb ekranda göstərin.

//Console.Write("Enter the first number: ");
//int a = int.Parse(Console.ReadLine());

//Console.Write("Enter the second number: ");
//int b = int.Parse(Console.ReadLine());

//int sum = a + b;
//Console.WriteLine("Result: " + sum);

#endregion



#region task2

//Düzbucaqlının uzunluğunu və enini daxil edin. Sahəsini və perimetrini hesablayıb ekranda
//göstərin.

//Console.Write("Enter the length: ");
//double length = double.Parse(Console.ReadLine());

//Console.Write("Enter the width: ");
//double width = double.Parse(Console.ReadLine());

//if(length > 0 &&  width > 0)
//{
//    double area = length * width;
//    double perimetr = 2 * (length + width);

//    Console.WriteLine("Area: " + area);
//    Console.WriteLine("Perimetr: " + perimetr);
//}
//else
//{
//    Console.WriteLine("Length and Width must be > 0");
//}

#endregion



#region task3

//Müsbət üçrəqəmli ədəd daxil edin. Tam bölmə və qalıqdan istifadə edərək rəqəmlərinin cəmini
//hesablayıb ekranda göstərin.
//Nümunə: 345 → 3 + 4 + 5 = 12.

//Console.Write("Enter the positive number: ");
//int n = int.Parse(Console.ReadLine());

//if (n >= 100 && n <= 999)
//{
//    int a = n / 100;
//    int b = (n / 10) % 10;
//    int c = n % 10;

//    int sum = a + b + c;

//    Console.WriteLine(a + " + " + b + " + " + c + " = " + sum);
//}
//else
//{
//    Console.WriteLine("Please enter a positive three-digit number!");
//}

#endregion



#region task4

//Verilmiş n tam ədədinin həm 3-ə, həm də 7-yə qalıqsız bölünüb-bölünmədiyini müəyyən edib
//nəticəni ekranda göstərin.

//Console.Write("Enter the number: ");
//int n = int.Parse(Console.ReadLine());

//if (n % 3 == 0 && n % 7 == 0)
//{
//    Console.WriteLine(n + " / 3 = " + n / 3);
//    Console.WriteLine(n + " / 7 = " + n / 7);
//    Console.WriteLine("Bolunur");
//}
//else
//    Console.WriteLine("Bolunmur");

#endregion



#region task5

//n və m tam ədədləri verilir. Hər iki ədəd cütdürsə, onların cəmini hesablayıb ekranda göstərin.
//Əks halda, “Hər iki ədəd cüt deyil” yazısını göstərin.

//Console.Write("n daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//Console.Write("m daxil edin: ");
//int m = int.Parse(Console.ReadLine());

//if(n % 2 == 0 &&  m % 2 == 0)
//{
//    int sum = n + m;
//    Console.WriteLine("n + m = " + sum);
//}
//else
//    Console.WriteLine("Her iki eded cut deyil!");

#endregion



#region task6

//Verilmiş n və m tam ədədləri (n < m) arasındakı tək ədədlərin sayını tapıb ekranda göstərin. n
//və m sərhədlərini hesaba daxil etməyin.

//Console.Write("n daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//Console.Write("m daxil edin: ");
//int m = int.Parse(Console.ReadLine());

//int count = 0;

//if (n < m && n >= 0 && m > 0)
//{
//    for (int i = n + 1; i < m; i++)
//    {
//        if (i % 2 != 0)
//        {
//            count++;
//            Console.Write(i + ", ");
//        }
//    }

//    Console.WriteLine("Tek ededlerin sayi: " + count);
//}
//else
//{
//    Console.WriteLine("n < m olmalidir ve m = 0 olmamalidir!");
//}

#endregion



#region task7

//Verilmiş n tam ədədinin həm 2-yə, həm də 5-ə qalıqsız bölünüb-bölünmədiyini müəyyən edib
//nəticəni ekranda göstərin.

//Console.Write("Enter the number: ");
//int n = int.Parse(Console.ReadLine());

//if (n % 2 == 0 && n % 5 == 0)
//{
//    Console.WriteLine(n + " / 2 = " + n / 2);
//    Console.WriteLine(n + " / 5 = " + n / 5);
//    Console.WriteLine("Bolunur");
//}
//else
//    Console.WriteLine("Bolunmur");

#endregion



#region task8

//n və m tam ədədləri verilir. Hər iki ədəd təkdirsə, onların hasilini hesablayıb ekranda göstərin.
//Əks halda, “Hər iki ədəd tək deyil” yazısını göstərin.

//Console.Write("n daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//Console.Write("m daxil edin: ");
//int m = int.Parse(Console.ReadLine());

//if (n % 2 != 0 && m % 2 != 0)
//{
//    int sum = n * m;
//    Console.WriteLine("n * m = " + sum);
//}
//else
//    Console.WriteLine("Her iki eded tek deyil!");

#endregion



#region task9

//Verilmiş n və m tam ədədləri (n < m) arasındakı cüt ədədlərin cəmini hesablayıb ekranda
//göstərin. n və m sərhədlərini hesaba daxil etməyin.

//Console.Write("n daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//Console.Write("m daxil edin: ");
//int m = int.Parse(Console.ReadLine());

//int sum = 0;

//if (n < m && n >= 0 && m > 0)
//{
//    for (int i = n + 1; i < m; i++)
//    {
//        if (i % 2 == 0)
//        {
//            sum += i;
//        }
//    }

//    Console.WriteLine("Cut ededlerin cemi: " + sum);
//}
//else
//{
//    Console.WriteLine("n < m olmalidir ve m = 0 olmamalidir!");
//}

#endregion



#region task10

//Məhsulun qiymətini və alıcının verdiyi pulu daxil edin. 
//Pul kifayətdirsə, qaytarılacaq məbləği, əks halda çatışmayan məbləği ekranda göstərin.

//Console.Write("Mehsulun qiymetini daxil edin: ");
//double price = double.Parse(Console.ReadLine());

//Console.Write("Alicinin verdiyi pul: ");
//double money = double.Parse(Console.ReadLine());

//if (price > 0 && money >= 0)
//{
//    if (money >= price)
//    {
//        double amount = money - price;
//        Console.WriteLine("Qaytarilacaq mebleg: " + amount);
//    }
//    else
//    {
//        double missing = price - money;
//        Console.WriteLine("Catismayan mebleg: " + missing);
//    }
//}
//else
//{
//    Console.WriteLine("Duzgun mebleg daxil edin!");
//}

#endregion



#region task11

//Yaşı daxil edin.Yaş 12-dən azdırsa, bilet 5 manat, əks halda 8 manatdır. Biletin qiymətini ekranda göstərin.

//Console.Write("Yasi daxil edin: ");
//int age = int.Parse(Console.ReadLine());
//int price;

//if(age <= 0)
//    Console.WriteLine("age > 0 olmalidir");
//else
//{
//    if (age < 12)
//        price = 5;
//    else
//        price = 8;

//    Console.WriteLine($"Price: {price} azn");
//}

#endregion



#region task12

//0 - 100 aralığında bal daxil edin. Bal 51 və ya daha çoxdursa, "Keçdi", əks halda "Kəsildi" yazısını göstərin.

//Console.Write("Bali daxil edin: ");
//double score = double.Parse(Console.ReadLine());

//if (score >= 0 && score <= 100)
//{
//    if (score >= 51)
//        Console.WriteLine("Kecdi");
//    else
//        Console.WriteLine("Kesildi");
//}
//else
//    Console.WriteLine("Bal 0-100 araliginda olmalidir!");

#endregion



#region task13

//Sifarişin məbləğini daxil edin. Məbləğ 50 manat və ya daha çoxdursa, çatdırılma pulsuzdur. 
//Əks halda 5 manat əlavə edin. Yekun məbləği göstərin.

//Console.Write("Mebleg daxil edin: ");
//double money = double.Parse(Console.ReadLine());

//if (money > 0)
//{
//    if (money >= 50)
//        Console.WriteLine("Catdirilma pulsuzdur!");
//    else
//        Console.WriteLine($"Yekun mebleg: {money + 5}");
//}
//else
//    Console.WriteLine("Sifaris meblegi > 0 olmalidir!");

#endregion



#region task14

//Tam ədəd daxil edin. Ədədin müsbət, mənfi və ya sıfır olduğunu müəyyən edib ekranda göstərin.

//Console.Write("Tam eded daxil edin: ");
//int num = int.Parse(Console.ReadLine());

//if (num == 0)
//    Console.WriteLine(num + " sifirdir");
//else if (num < 0)
//    Console.WriteLine(num + " menfi ededdir");
//else
//    Console.WriteLine(num + " musbet ededdir");

#endregion



#region task15

//Müsbət n tam ədədini daxil edin. Dövrdən istifadə edərək 1-dən n-ə qədər 
//bütün tam ədədləri ekranda göstərin. Hər iki sərhəd daxildir.

//Console.Write("Musbet n tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//if(n > 0)
//{
//    for(int i = 1; i <= n; i++)
//        Console.WriteLine(i);
//}
//else
//    Console.WriteLine("n musbet eded olmalidir!");

#endregion



#region task16

//Müsbət n tam ədədini daxil edin. Dövrdən istifadə edərək 1-dən n-ə qədər bütün 
//tam ədədlərin cəmini hesablayıb göstərin. Hər iki sərhəd daxildir.

//Console.Write("Musbet n tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());
//int sum = 0;

//if (n > 0)
//{
//    for (int i = 1; i <= n; i++)
//    {
//        sum += i;
//    }
//    Console.WriteLine(sum);
//}
//else
//    Console.WriteLine("n musbet eded olmalidir!");

#endregion



#region task17

//Bir tam ədəd daxil edin. Onun 1-dən 10-a qədər ədədlərə vurulmasının nəticələrini ekranda göstərin.

//Console.Write("n tam eded daxil edin: ");
//int num = int.Parse(Console.ReadLine());
//int sum = 1;

//for (int i = 1; i <= 10; i++)
//{
//    sum = num * i;
//    Console.WriteLine(sum);
//}

#endregion



#region task18

//7 günün hər biri üçün oxunan səhifə sayını növbə ilə daxil edin. 
//Həftə ərzində oxunan səhifələrin ümumi sayını hesablayıb göstərin.

//int sum = 0;

//for (int i = 1; i <= 7; i++)
//{
//    Console.Write($"{i}-ci gun ucun sehife daxil edin: ");
//    int pages = int.Parse(Console.ReadLine());
//    sum += pages;
//};
//Console.WriteLine($"Heftelik sehife sayi: {sum}");

#endregion



#region task19

//Müsbət n tam ədədini daxil edin. n-dən başlayaraq 1-ə qədər ədədləri azalan sıra ilə ekranda göstərin

//Console.Write("Musbet n tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());
//int sum = 0;

//if (n > 0)
//{
//    for (int i = n; i >= 1; i--)
//        Console.WriteLine(i);
//}
//else
//    Console.WriteLine("n musbet eded olmalidir!");

#endregion



#region task20

//Tələbə sayını, sonra hər tələbənin 0-100 aralığında balını daxil edin. 
//51 və daha çox bal alanlar imtahandan keçir. Keçən və kəsilən tələbələrin sayını göstərin.

//Console.Write("Telebe sayini daxil edin: ");
//int count = int.Parse(Console.ReadLine());
//int fail = 0;
//int pass = 0;

//for (int i = 1; i <= count; i++)
//{
//    Console.Write($"{i}-ci telebenin balini daxil edin: ");
//    int score = int.Parse(Console.ReadLine());

//    if(score >= 0 &&  score <= 100)
//    {
//        if (score >= 51)
//            pass++;
//        else
//            fail++;
//    }
//    else
//        Console.WriteLine("Bal 0-100 araliginda olmalidir!");
//}

//Console.WriteLine($"Kecenlerin sayi: {pass}");
//Console.WriteLine($"Kesilenlerin sayi: {fail}");

#endregion



#region task21

//Neçə ədəd daxil ediləcəyini bildirmək üçün müsbət n tam ədədini daxil edin. 
//Sonra n tam ədədi növbə ilə daxil edin. Yalnız müsbət ədədlərin cəmini hesablayıb göstərin.

//Console.Write("Musbet n tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());
//int sum = 0;

//if(n > 0)
//{
//    for (int i = 1; i <= n; i++)
//    {
//        Console.Write($"{i}-ci ededi daxil edin: ");
//        int num = int.Parse(Console.ReadLine());

//        if(num > 0)
//            sum += num;
//    }

//    Console.WriteLine(sum);
//}
//else
//    Console.WriteLine("n musbet eded olmalidir!");

#endregion



#region task22

//Müsbət tam ədəd daxil edin. Tam bölmə və qalıqdan istifadə edərək rəqəmlərini tərsinə düzün və
//nəticəni göstərin.
//Nümunə: 472 → 274; 1200 - 21.

//Console.Write("Musbet n tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//if (n > 0)
//{
//    int reverse = 0;

//    while (n > 0)
//    {
//        int digit = n % 10;
//        reverse = reverse * 10 + digit;
//        n = n / 10;
//    }

//    Console.WriteLine("Tersine cevrilmis: " + reverse);
//}
//else
//{
//    Console.WriteLine("n musbet olmalidir!");
//}

#endregion



#region task23

//Müsbət n tam ədədini daxil edin. Fibonacci ardıcıllığının ilk n ədədini göstərin. Ardıcıllıq 0 və 1 ilə
//başlayır, hər sonrakı ədəd əvvəlki iki ədədin cəmidir.
//Nümunə: n = 7 → 0. 1. 1. 2. 3. 5. 8.

//Console.Write("Musbet n tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//if (n > 0)
//{
//    int a = 0;
//    int b = 1;

//    for (int i = 0; i < n; i++)
//    {
//        Console.Write(a + ", ");
//        int c = a + b;
//        a = b;
//        b = c;
//    }
//}
//else
//{
//    Console.WriteLine("n musbet olmalidir!");
//}

#endregion



#region task24

//Əvvəlcə neçə ədəd daxil ediləcəyini bildirən müsbət n tam ədədini, sonra həmin n tam ədədi daxil edin. 
//Ən böyük qiyməti tapın. Alqoritm bütün ədədlər mənfi olduqda da düzgün işləməlidir

//Console.Write("Musbet n tam eded daxil edin: ");
//int n = int.Parse(Console.ReadLine());

//if (n > 0)
//{
//    int[] numbers = new int[n];

//    for (int i = 0; i < n; i++)
//    {
//        Console.Write($"{i + 1}-ci ededi daxil edin: ");
//        numbers[i] = int.Parse(Console.ReadLine());
//    }

//    int max = numbers[0];

//    for (int i = 1; i < n; i++)
//    {
//        if (numbers[i] > max)
//        {
//            max = numbers[i];
//        }
//    }

//    Console.WriteLine("Maximum number: " + max);
//}
//else
//{
//    Console.WriteLine("n musbet olmalidir!");
//}

#endregion



#region task25

//Müsbət tam ədədləri bir-bir daxil edin. Cǝm 100-ə çatdıqda və ya 100-ü keçdikdə girişi dayandırın. 
//Yekun cəmi və qəbul edilən ədədlərin sayını göstərin. Sıfır və mənfi ədədləri qəbul etməyin.

//int sum = 0;
//int count = 0;

//while (sum < 100)
//{
//    Console.Write("Musbet eded daxil edin: ");
//    int number = int.Parse(Console.ReadLine());

//    if (number > 0)
//    {
//        sum += number;
//        count++;
//    }
//    else
//    {
//        Console.WriteLine("Musbet daxil edilmelidir!");
//    }
//}

//Console.WriteLine("Cem: " + sum);
//Console.WriteLine("Eded sayi: " + count);

#endregion



#region task26

//Düzgün şifrəni Code123 qəbul edin. İstifadəçiyə ən çox 3 cəhd verin. Şifrə düzgün daxil edilərsə, 
//"Giriş uğurludur" göstərib alqoritmi dayandırın. Üç uğursuz cəhddən sonra "Giriş bloklandı" göstərin.

//string password = "Code123";
//int count = 0;

//while (count < 3)
//{
//    Console.Write("Password daxil et: ");
//    string input = Console.ReadLine();

//    count++;

//    if (input == password)
//    {
//        Console.WriteLine("Giris ugurludur");
//        break;
//    }
//    else
//    {
//        Console.WriteLine("Sehv password!");
//    }
//}

//if (count == 3)
//{
//    Console.WriteLine("Giris bloklandi");
//}

#endregion