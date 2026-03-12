// //1
// int Even(int f)
// {
//     int cnt = 0;
//     if (f == 0) return 1;
//     while (f > 0)
//     {
//         int Digit = f % 10 - 1;
//         if (Digit % 2 == 0) cnt++;
//         f /= 10;
//     }
//     return cnt;
// }
// int Odd(int f)
// {
//     int cnt = 0;
//     if (f == 0) return 0;
//     while (f > 0)
//     {
//         int Digit = f % 10;
//         if (Digit % 2 == 1) cnt++;
//         f /= 10;
//     }
//     return cnt;
// }

// int Zeros(int f)
// {
//     int cnt = 0;
//     if (f == 0) return 1;
//     while (f > 0)
//     {

//         if (f % 10 == 0) cnt++;
//         f /= 10;
//     }
//     return cnt;
// }

// int Digits(int f)
// {
//     if (f == 0) return 1;

//     int cnt = 0;
//     while (f > 0)
//     {
//         cnt++;
//         f /= 10;
//     }
//     return cnt;
// }

// int Min(int f)
// {
//     int min = 9;
//     if (f == 0) return 0;
//     while (f > 0)
//     {
//         int Digit = f % 10;
//         if (Digit < min) min = Digit;
//         f /= 10;
//     }
//     return min;
// }
// int Max(int f)
// {
//     int max = 0;
//     if (f == 0) return 0;
//     while (f > 0)
//     {
//         int Digit = f % 10;
//         if (Digit > max) max = Digit;
//         f /= 10;
//     }
//     return max;
// }
// int Sum(int f)
// {
//     int sum = 0;
//     while (f > 0)
//     {
//         sum += f % 10;
//         f /= 10;
//     }
//     return sum;
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"Even : {Even(a)}");
// Console.WriteLine($"Odd : {Odd(a)}");
// Console.WriteLine($"Zeros : {Zeros(a)}");
// Console.WriteLine($"Digits : {Digits(a)}");
// Console.WriteLine($"Min : {Min(a)}");
// Console.WriteLine($"Max : {Max(a)}");
// Console.WriteLine($"Sum of Digits:  {Sum(a)}");


// //2
//  char CheckGrade(int num)
// {
//     if(num>=90 && num < 100)
//     {
//         return 'A';
//     }
//     else if(num>=80 && num <=89)
//     {
//         return 'B';
//     }
//     else if(num>=70 && num <= 79)
//     {
//         return 'C';
//     }
//     else if(num>=60 && num <= 69)
//     {
//         return 'D';
//     }
//     else
//     {
//         return 'F';
//     }
// }
// int num = Convert.ToInt32(System.Console.ReadLine());
// Console.WriteLine(CheckGrade(num));


//3


// //4
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// for(int i = 0; i < a; i++)
// {
//     arr[i]= Convert.ToInt32(Console.ReadLine());
// }
// for(int i = 0; i < a; i++)
// {
//    if(i % 2 == 0)
//     {
//         Console.Write(arr[i] + " ");
//     }
// }


// //5
// int Nums(int[] arr)
// {
//     int cnt = 0;
//     for(int i = 1; i < arr.Length; i++)
//     {
//         if(arr[i] > arr[i-1]) cnt++;
//     }
//     return cnt;
// }
// int[] arr = new int[5] {1, 2, 3, 4, 5};
// System.Console.WriteLine(Nums(arr));


// //6
// void Nums(int[] arr)
// {
//     int cnt = 0;
//     for(int  i = 0; i < arr.Length; i++)
//     {
//         cnt = 0;
//         for(int l = 0; l < arr.Length; l++)
//         {
//             if(arr[i] == arr[l]) cnt++;
//         }
//         if(cnt >= 2) Console.Write(arr[i] + " ");
//     }
// }
// int[] arr = new int[6] {3, 42, 2, 3, 48, 3};
// Nums(arr);


// //7
// Console.Write("From = ");
// int From = Convert.ToInt32(Console.ReadLine());
// Console.Write("To = ");
// int To = Convert.ToInt32(Console.ReadLine());
// for (int i = From; i <= To; i++)
// {
//     Console.WriteLine(" ");
//     for (int j = 1; j <= 10; j++)
//     {
//         Console.WriteLine($"{i} * {j} = {i * j}");
//     }
// }


// //8;
// int Sum(int a, int b)
// {
//     return a + b;
// }
// int Subtract(int a, int b)
// {
//     return a - b;
// }
// int Multiplication(int a, int b)
// {
//     return a * b;
// }
// int Division(int a, int b)
// {
//     return a / b;
// }
// Console.Write("The first number is: ");
// int a = Convert.ToInt32(Console.ReadLine());
// Console.Write("The operation is: ");
// char c = Convert.ToChar(Console.ReadLine());
// Console.Write("The second number is: ");
// int b = Convert.ToInt32(Console.ReadLine());
// switch (c)
// {
//     case '+':
//     Console.WriteLine($"{a} + {b} = "+Jam(a,b));
//         break;
//     case '-':
//     Console.WriteLine($"{a} - {b} = "+Tarh(a,b));
//         break;
//     case '*':
//     Console.WriteLine($"{a} * {b} = "+Zarb(a,b));
//         break;
//     case '/':
//     Console.WriteLine($"{a} / {b} = "+Taqsim(a,b));
//         break;
//     default: 
//     Console.WriteLine("error operation");
//         break;
// }


// //9;
// double Pow(double f, int h)
// {
//     if(h == 0) return 1;
//     if(h < 0) return 1.0 / Pow(f,-h);
//     return f * Pow(f,h-1);
// }
// Console.Write("Input the base value : ");
// double f = Convert.ToDouble(Console.ReadLine());
// Console.Write("Input the exponent : ");
// int h = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"The value of {f} to the power of {h} is : "+ Pow(f,h));


// //10;
// int Fibonacci(int f)
// {
//     if(f == 0) return 0;
//     if(f == 1) return 1;
//     return Fibonacci(f-1) + Fibonacci(f-2);
// }
// int a = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"Input number of terms for the Fibonacci series : {a}");
// Console.Write($"The Fibonacci series of {a} terms is : ");
// for(int i = 0;i < a; i++)
// {
//     Console.Write(Fibonacci(i)+ " ");
// }
