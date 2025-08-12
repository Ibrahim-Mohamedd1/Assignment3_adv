namespace Assignment3
{
    internal class Program
    {
        #region Revers_Using_Stack
        //public static void Revers_Using_Stack(Queue<int> nums)
        //{
        //    Stack<int> stack = new Stack<int>();


        //    while (nums.Count > 0) 
        //    stack.Push(nums.Dequeue());

        //    while (stack.Count > 0)
        //    nums.Enqueue(stack.Pop());
        //} 
        #endregion
        static void Main(string[] args)
        {
            #region Problem 1
            //Queue<int> nums = new Queue<int>();

            //nums.Enqueue(1);
            //nums.Enqueue(2);
            //nums.Enqueue(3);
            //nums.Enqueue(4);

            //Revers_Using_Stack(nums);

            //foreach(int i in nums)
            //    Console.WriteLine(i); 
            #endregion
            #region Problem 2
            Stack<char> stack = new Stack<char>();

            Console.Write("Enter A Bracket order  = ");
            string st = Console.ReadLine();

            


            for (int i = 0; i < st.Length; i++)
            {
                if (st[i] == '[' || st[i] == '(' || st[i] == '{')
                {
                    stack.Push(st[i]);
                }

                else if (st[i] == ']' || st[i] == ')' || st[i] == '}')
                {
                    if (stack.Count == 0)
                        Console.WriteLine("Stack is empty {Not Balanced}");


                    char charr = stack.Pop();

                    if (charr == '[' && charr != ']' ||
                        charr == '(' && charr != ')' ||
                        charr == '{' && charr != '}')
                    {
                        Console.WriteLine("Not Balanced");
                        return;
                    }
                }

                else
                {
                    Console.WriteLine("You must Input a brackets");
                    return;
                }
            }
            if (stack.Count == 0)
                Console.WriteLine("Balanced");
            else
                Console.WriteLine("Not Balanced");
            #endregion

        }
    }
}
