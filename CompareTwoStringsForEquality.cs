namespace TwoStringsEquality
{
    internal class CompareTwoStringsForEquality
    {
        //7.Create a method that compares two strings for equality, ignoring case sensitivity.
        //Example:
        //string a = "Test";
        //string b = "test";
        //Compare using Equals with case-insensitive option

        static void Main(string[] args)
        {
            Console.WriteLine("Enter two strings: ");
            EqualStrings();
        }
        static void EqualStrings()
        {
            string string1 = Console.ReadLine();
            string string2 = Console.ReadLine();

            Console.WriteLine(string1.Equals(string2, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
