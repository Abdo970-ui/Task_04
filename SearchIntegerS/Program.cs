namespace SearchTask_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter number of elements");
                int n = Convert.ToInt32(Console.ReadLine());

                List<int> numbers = new List<int>();

                for (int i = 0; i < n; i++)
                {
                    Console.Write($"Enter number {i + 1}: ");
                    numbers.Add(Convert.ToInt32(Console.ReadLine()));
                }

                for (int i = 0; i < numbers.Count; i++)
                {
                    for (int j = i + 1; j < numbers.Count; j++)
                    {
                        if (numbers[i] == numbers[j])
                        {
                            throw new Exception($"Duplicate number found is : {numbers[i]}");
                        }
                    }
                }

                Console.WriteLine("No duplicates found.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
