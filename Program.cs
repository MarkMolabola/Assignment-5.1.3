namespace Assignment_5._1._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 3 };
            Console.WriteLine("Input: " + string.Join(", ", nums));
            Console.WriteLine("Result: " + isDistinct(nums));
        }
        static bool isDistinct(int[] nums)
        {
            HashSet<int> distinctElements = new HashSet<int>();
            foreach (int num in nums)
            {
                if (!distinctElements.Add(num))
                {   
                    return false;
                }
            }
            return true;
        }
    }
}
