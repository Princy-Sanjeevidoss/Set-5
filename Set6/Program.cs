using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Set6
{ 
    class Program
    {
        static void Main(string[] args)
        {

            //set6qn1();
            //set6qn2();
            //set6qn3();
            //set6qn4();
            //set6qn5();
            //set6qn6();
            //set6qn7();
            //set6qn8();
            //set6qn9();
            //set6qn10();
            //set6qn11();
            //set6qn12();
            //set6qn13();
            //set6qn14();
            //set6qn15();
            //set6qn16();
            //set6qn17();
            //set6qn18();
            //set6qn19();
            //set6qn20();
            //set6qn21();
            //set6qn22();
            //set6qn23();
            //set6qn24();
            //set6qn25();
            //set6qn26();
            //set6qn27();
            //set6qn28();
            //set6qn29();
            //set6qn30();
            //set6qn31();
            //set6qn32();
           //set6qn292();
        }


        public static void set6qn1()
        {
            int N = getintinput("Enter the Size");
            int K = getintinput("Enter the Number");
            kelement(N, K);

        }

        public static void set6qn2()
        {
            int N = getintinput("Enter the size");
            nelements(N);
        }


        public static void set6qn3()
        {
            int N = getintinput("Enter the size of the array");
            int i = getintinput("Enter the lower limit");
            int j = getintinput("Enter the upper limit");
            int[] A = new int[N];

            Random rand = new Random();

            for (int k = 0; k < A.Length; k++)
            {

                int m = rand.Next(i, j);
                A[k] = m;
                Console.WriteLine(A[k]);
            }
        }


        public static void set6qn4()
        {

            int X = getintinput("Enter the lower limit for size");
            int Y = getintinput("Enter the upper limit for size");
            int i = getintinput("Enter the lower limit for num");
            int j = getintinput("Enter the upper limit for num");
            Random rand = new Random();
            int N = rand.Next(X, Y);
            int[] A = new int[N];
            for (int n = 0; n < A.Length; n++)
            {
                int m = rand.Next(i, j);
                A[n] = m;
                Console.WriteLine(A[n]);
            }
            
        }

        public static void set6qn5()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
            for (int i = 0; i < A.Length; i++)
            {
                Console.WriteLine(A[i]);
            }

        }

        public static void set6qn6()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
            for (int i = A.Length - 1; i >= 0; i--)
            {
                Console.WriteLine(A[i]);
            }
        }

        public static void set6qn7()
        {
            Console.WriteLine("Even Index");
            evenindex();
            Console.WriteLine("Odd Index");
            oddindex();
        }

        public static void set6qn8()
        {
            int k = getintinput("Enter the index");
            printuntilk(k);
        }

        public static void set6qn9()
        {
            int k = getintinput("Enter the index");
            printfromk(k);
        }

        public static void set6qn10()
        {
            int k = getintinput("Enter the index");
            alternate(k);
        }
        public static void set6qn11()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
            for (int i = 0; i < A.Length; i++)
            {

                if (i == A.Length - 1)
                {
                    Console.WriteLine(i + ":" + A[i]);
                }
                else
                {
                    Console.Write(i + ":" + A[i] + ",");
                }
            }

        }


        public static void set6qn12()
        {
            int[] A = new int[] { 2, 3, 4, 5, 6, 7, 8, 9 };
            Krow(A);


        }

        public static void set6qn13()
        {
            int[] A = new int[] { 3, 4, 2, 5, 1, 6, 7 };
            int n = A[0];
            for (int i = 0; i < A.Length; i++)
            {
                A[i] = n - A[i];
                Console.WriteLine(A[i]);
            }

        }

        public static void set6qn14()
        {
            sum();
        }
        public static void set6qn15()
        {
            evensum();
            oddsum();

        }
        public static void set6qn16()
        {
            int[] A=new int[]{1,2,3,4,5,6,7,8,9,10};
            int even =evencount(A);
            Console.WriteLine(even);
            int odd =oddcount(A);
            Console.WriteLine(odd);
        }

        public static void set6qn17()
        {
             int[] A = new int[] { 3, 4, 2, 5, 1, 6, 7 };
            int res=totalsum( A);
            int result = average(res, A.Length);
            Console.WriteLine(result);
        }

        public static void set6qn18()
        {
            nonzero();
        }

        public static void set6qn19()
        {
            int[] A = new int[] { 1, -3, -4, 6, -8, 5, -7, 3, 6, 5, -9 };
            int poscount = 0;
            int negcount = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] > 0)
                {
                    poscount++;
                }
                else if (A[i] < 0)
                {
                    negcount++;
                }
            }
            if (poscount == negcount)
            {
                Console.WriteLine("Equal");
            }
            else
            {
                Console.WriteLine("Not Equal");
            }
        }

        public static void set6qn20()
        {

            int[] A = new int[] { 1, 3, 0, 6, 8, 5, 0, 3, 6, 5, 0 };
            int count = 0;
            int sum = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] != 0)
                {
                    sum = sum + A[i];
                    count++;
                }
            }
            Console.WriteLine("The Average of non Zero elements is " + sum / count);

        }

        public static void set6qn21()
        {
            int[] A = new int[] { 1, 3, 6, 8, 5, 3, 6, 5 };
            int mean=average(sum(A),A.Length);
            for (int i = 0; i < A.Length; i++)
            {
                A[i] = A[i] - mean;
            }
            for (int i = 0; i < A.Length; i++)
            {
                Console.WriteLine(A[i]);
            }
           
        }

        public static void set6qn22()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 6, 7, 8 };
            int count = evencount(A);
            Console.WriteLine("EVEN COUNT");
            Console.WriteLine(count);

            int ocount = oddcount(A);
            Console.WriteLine("ODD COUNT");
            Console.WriteLine( ocount );
        }

        public static void set6qn23()
        {
            int[] A = new int[] { 2, 4, 16, 25, 36, 1, 3, 5 };
            int count = pscount(A);
            Console.WriteLine(count);
        }
        public static void set6qn24()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 11 };
            int count = primecount(A);
            Console.WriteLine(count);
        }
        public static void set6qn25()
        {

            int[] A = new int[] { 3, 4, 5, 1, 2, 3 };
            int[] res = input(A);
            for (int i = 0; i < res.Length; i++)
            {
                Console.WriteLine(res[i]);
            }
        }

        public static void set6qn26()
        {
            int[] A = new int[] { 2, 3, 4, 5, 6, 7, 8, 9, 2, 4 };
            int[] even = evenarr(A);
            Console.WriteLine("Even");
            for (int i = 0; i < even.Length; i++)
            {
                Console.WriteLine(even[i]);
            }

            int[] odd = oddarr(A);
            Console.WriteLine("Odd");
            for (int i = 0; i < odd.Length; i++)
            {
                Console.WriteLine(odd[i]);
            }
        }

        public static void set6qn27()
        {
            int[] A = new int[] { 12, 16, 25, 100, 4, 3, 36 };
            int[] ps = psarray(A);
            for (int i = 0; i < ps.Length; i++)
            {
                Console.WriteLine(ps[i]);
            }
        }

        public static void set6qn28()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 11, 13, 14, 15 };

            int[] prime = primearr(A);

            for (int i = 0; i < prime.Length; i++)
            {
                Console.WriteLine(prime[i]);
            }
             
        }

        

        public static void set6qn29()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 6,7,8,9,10,11,12 };
            qn29(A);

        }

        public static void set6qn292()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12 };
            qn292(A);

        }

        public static void set6qn30()
        {
           

            int[] A = new int[] { 2, 3, 4, 5, 6, 7, 8 };
            bool[] res = evenboolarr(A);
            for (int i = 0; i < res.Length; i++)
            {
                Console.WriteLine(res[i]);
            }
        }

        public static void set6qn31()
        {
            
            bool[] B = primeboolarr();
            for (int i = 0; i < B.Length; i++)
            {
                Console.WriteLine(B[i]);
            }
        }

        public static void set6qn32()
        {
           
            bool[] result = psboolarr();
            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine(result[i]);
            }

        }

        public static int sum(int[] A)
        {
            int sum = 0;
            for (int i = 0; i < A.Length; i++)
            {
                sum = sum + A[i];
            }
            return sum;
        }


        public static void nonzero()
        {
            int[] A = new int[] { 1, 3, 0, 6, 8, 5, 0, 3, 6, 5, 0 };
            int count = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] != 0)
                {
                    count++;
                }
            }
            Console.WriteLine("Non Zero Number count is " + count);
        }


        public static int totalsum(int[] A)
        {
          
            int sum = 0;
            for (int i = 0; i < A.Length; i++)
            {
                sum = sum + A[i];
            }
            return sum;

        }

        public static int average(int a,int b)
        {
            int i = a / b;
            return i;
        }

        public static void Krow(int[] A)
        {
            int K = getintinput("Enter K");
            for (int i = 0; i < A.Length; i += K)
            {
                for (int j = i; j < i + K && j < A.Length; j++)
                {
                    Console.Write(A[j] + " ");
                }
                Console.WriteLine();
            }
        }


        public static void qn29(int[] A)
        {
            
            int K = getintinput("Enter K");
            for (int i = 0; i < A.Length; i += K)
            {
                int sum = 0;
                for (int j = i; j < i + K && j < A.Length; j++)
                {
                    Console.Write(A[j] + " ");
                    sum = sum + A[j];
                }
                Console.WriteLine();
                Console.WriteLine(sum);
            }
        }


        public static void qn292(int[] A)
        {
           
           
            int K = getintinput("Enter K");
            int n = A.Length /K;
            for (int i = 0; i < A.Length; i += n)
            {
                int sum = 0;
                for (int j = i; j < i + n && j < A.Length; j++)
                {
                    Console.Write(A[j] + " ");
                    sum = sum + A[j];
                }
                Console.WriteLine();
                Console.WriteLine(sum);
            }
        }
      
        public static bool[] primeboolarr()
        {
            bool[] B = new bool[100];
            for (int i = 0; i < 100; i++)
            {
                int n = i;
                bool isprime = true;
              
                for (int j = 2; j < n; j++)
                {
                    if (n % j == 0)
                    {
                        isprime= false;
                    }
                }
                if (isprime)
                {
                    B[i] = true;
                }
            }
            return B;
                  
        }

        
        public static bool[] psboolarr()
        {
            bool[] B = new bool[100];
            for (int i = 0; i < 100; i++)
            {
               
                int n = i;
                for (int j = 0; j < n; j++)
                {
                    if (j * j == n)
                    {
                        B[i] = true;
                    }
                }
                        

               
            }
            return B;
        }

               
        public static bool[] evenboolarr(int[] A)
        {
            bool[] B = new bool[A.Length];
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 == 0)
                {
                    B[i] = true;
                }
            }
            return B;

        }



        public static int primecount(int[] A)
        {
           
            int primecount = 0;
            for (int i = 0; i < A.Length; i++)
            {
                int n = A[i];
                if (n <= 1)
                    continue;
                bool isprime = true;
                for (int j = 2; j < n; j++)
                {
                    if (n % j == 0)
                    {
                        isprime = false;
                    }
                }
                if (isprime)
                    primecount++;
            }
            return primecount;
        }


        public static int[] primearr(int[] A)
        {
           
            int count = primecount(A);
            int[] B = new int[count];
            int index = 0;
            for (int i = 0; i < A.Length; i++)
            {
                int n = A[i];
                if (n <= 1)
                    continue;
                bool isprime = true;
                for (int j = 2; j < n; j++)
                {
                    if (n % j == 0)
                    {
                        isprime = false;
                    }
                   
                }
                if (isprime)
                {
                    B[index] = n;
                    index++;
                }
            }
            return B;

        }



        public static int[] input(int[] A)
        {
            int[] B = new int[A.Length];
            for (int i = 0; i < A.Length; i++)
            {
                B[i]= A[i];
                
            }
            return B;
        }


        public static int evencount(int[] A)
        {
            int evencount = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 == 0)
                {
                    evencount++;
                }
            }
            return evencount;
        }


        public static int[] evenarr(int[]A)
        {
            int index=0;
            int count = evencount(A);
            int[] B=new int[count];
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 == 0)
                {
                    B[index] = A[i];
                    index++;
                }
            }
            return B;
        }



        public static int oddcount(int[] A)
        {
            int oddcount = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 != 0)
                {
                    oddcount++;
                }
            }
            return oddcount;
        }


        public static int[] oddarr(int[] A)
        {
            int index = 0;
            int count = oddcount(A);
            int[] B = new int[count];
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] % 2 != 0)
                {
                    B[index] = A[i];
                    index++;
                }
            }
            return B;
        }


        public static int pscount(int[] A)
        {
            int pscount=0;
            for (int i = 0; i < A.Length; i++)
            {
                int num = A[i];
                for (int j = 0; j < num; j++)
                {
                    if (j * j == num)
                    {
                        pscount++;
                    }
                }
            }
            return pscount;
        }

        public static int[] psarray(int[] A)
        {
            int count = pscount(A);
            int index = 0;
            int[] B = new int[count];
            for (int i = 0; i < A.Length; i++)
            {
                int num = A[i];
                for (int j = 0; j < num; j++)
                {
                    if (j * j == num)
                    {
                        B[index] = num;
                        index++;
                    }
                }

            }
            return B;
        }

      

        public static void evensum()
        {
            int[] A = new int[] { 3, 4, 2, 5, 1, 6, 7 };
            int evensum = 0;

            for (int i = 0; i < A.Length; i++)
            {
                if (i % 2 == 0)
                {
                    evensum = evensum + A[i];
                }

              
            }
            Console.WriteLine("evensum " + evensum);


        }


        public static void oddsum()
        {
            int[] A = new int[] { 3, 4, 2, 5, 1, 6, 7 };
            int oddsum = 0;

            for (int i = 0; i < A.Length; i++)
            {
                if (i % 2 != 0)
                {
                    oddsum = oddsum + A[i];
                }

                
            }
            Console.WriteLine("oddsum " + oddsum);

             
        }
        public static void sum()
        {

            int[] A = new int[] { 3, 4, 2, 5, 1, 6, 7 };
            int sum = 0;
            for (int i = 0; i < A.Length; i++)
            {
                sum = sum + A[i];
            }
            Console.WriteLine(sum);
        }

        public static void alternate(int K)
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
            for (int i = K; i < A.Length; i+=2)
            {

                Console.WriteLine(A[i]);

            }

        }
        
        public static void evenindex()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
            for (int i = 0; i < A.Length; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(A[i]);
                }
            }

        }

        public static void oddindex()
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
            for (int i = 0; i < A.Length; i++)
            {
                if (i % 2 != 0)
                {
                    Console.WriteLine(A[i]);
                }
            }

        }
        public static void printfromk(int K)
        {
          
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
            for (int i = K; i < A.Length; i++)
            {

                if (i >= K)
                {
                    Console.WriteLine(A[i]);
                }
            }
        }

        public static void printuntilk(int K)
        {
            int[] A = new int[] { 1, 2, 3, 4, 5, 7, 8, 9 };
          
            for (int i = 0; i < A.Length; i++)
            {
                Console.WriteLine(A[i]);
                if (i >= K)
                {
                    break;
                }
            }
        }

        public static void kelement(int N, int K)
        {

            int[] A = new int[N];
            for (int i = 0; i < A.Length; i++)
            {
                A[i] = K;
                Console.WriteLine(A[i]);
            }

        }

        public static void nelements(int N)
        {
            int[] A = new int[N];
            for (int i = 0; i < N; i++)
            {
                int a = getintinput("Enter the value");
                A[i] = a;
            }
            for (int i = 0; i < N; i++)
            {
                Console.WriteLine(A[i]);
            }

        }




        public static int getintinput(string message)
        {
            Console.WriteLine(message);
            return int.Parse(Console.ReadLine());
        }


      
    }
}
