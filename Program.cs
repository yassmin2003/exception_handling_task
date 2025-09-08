
//******************************************* FIRST TASK DUPLICATE NUMBERS********************************************

namespace exception_handling_task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("enter the numbers with space");
                string y = Console.ReadLine();

                string[] num = y.Split(' ');


                for (int i = 0; i < num.Length; i++)
                {
                    int x = Convert.ToInt32(num[i]);
                    for (int j = i + 1; j < num.Length; j++)
                    {
                        int z = Convert.ToInt32(num[j]);

                        if (x == z)
                        {
                            throw new Exception("DUPLICATE!!");
                        }


                    }
                }

            }
            catch (Exception e)
            {
                Console.WriteLine($"{e.Message} :please enter numbers without duplicate ");
            }
        }
    }
}

//==========================================================

// **********************************SEC TASK IF NO VOWELS**************************************


//namespace exception_handling_task
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            try
//            {
//                Console.WriteLine("enter string");
//                string y = Console.ReadLine().ToLower();


//                int vowels = 0;

//                for (int i = 0; i < y.Length; i++)
//                {

//                    if (y[i]== 'a' || y[i] == 'e' || y[i] == 'i' || y[i] == 'o' || y[i] == 'u')
//                        {
//                        vowels++; 
//                        }
//                }
//                if (vowels == 0) 
//                {
//                    throw new Exception("NO VOWELS");
//                }

//            }
//            catch (Exception e)
//            {
//                Console.WriteLine($"{e.Message} :please add vowels in string");
//            }
//        }
//    }
//}
