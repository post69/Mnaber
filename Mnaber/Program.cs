namespace Mnaber
{
    public static class StringExtensions
    {
        public static bool IsPalindrome(this string str)
        {
            var cleaned = new string(str.ToLower().Where(char.IsLetterOrDigit).ToArray());
            return cleaned.SequenceEqual(cleaned.Reverse());
        }

        public static string Encrypt(this string str, int key)
        {
            return new string(str.Select(c => (char)((c + key - 32) % 95 + 32)).ToArray());
        }
    }

    public static class ArrayExtensions
    {
        public static Dictionary<T, int> CountDuplicates<T>(this T[] array) where T : IEquatable<T>
        {
            return array.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string testString = "Привіт";
            Console.WriteLine($"Is '{testString}' a palindrome? {testString.IsPalindrome()}");
            string encrypted = testString.Encrypt(3);
            Console.WriteLine($"Encrypted '{testString}' with key 3: {encrypted}");
            int[] array = { 1, 2, 2, 3, 3, 3, 4 };
            var duplicates = array.CountDuplicates();
            Console.WriteLine("Duplicates in array:");
            foreach (var pair in duplicates)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
        }
    }
}