using System;

namespace SearchTask_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Enter a string : ");
                string input = Console.ReadLine();

                CheckVowel(input);

                Console.WriteLine("The string contains at least one vowel.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        static void CheckVowel(string keyword)
        {
            char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'A', 'E', 'I', 'O', 'U' };
            bool isVowel = false;

            for (int i = 0; i < keyword.Length; i++)
            {
                for (int j = 0; j < vowels.Length; j++)
                {
                    if (keyword[i] == vowels[j])
                    {
                        isVowel = true;
                        break;
                    }
                }
                if (isVowel)
                    break;
            }

            if (!isVowel)
            {
                throw new Exception("The string does not contain any vowels!");
            }
        }
    }
}
