namespace Using_LINQ_with_List_objects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list = new List<int>(); // Create a list of integers
            Random random = new Random(); // Create a Random object to generate random numbers
            for (int i = 0; i < 50; i++) // Populate the list with 50 random integers between 0 and 99
            {
                // Add a random integer to the list
                list.Add(random.Next(0,100));
            }
            Console.WriteLine("Original list: " + string.Join(", ", list)); // Display the original list
            List<int> evenNumbers = list.Where(n => n % 2 == 0).ToList(); // Filter even numbers using LINQ
            Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers)); // Display even numbers
            evenNumbers = evenNumbers.OrderBy(n => n).ToList(); // Sort even numbers in ascending order
            Console.WriteLine("Sorted even numbers: " + string.Join(", ", evenNumbers)); // Display sorted even numbers
            // Group even numbers by their remainder when divided by 4 and sort groups by key
            var groups = evenNumbers.GroupBy(n => n % 4).OrderBy(g => g.Key); 
            foreach (var group in groups) // Display each group
            {
                // Display the group key and its numbers
                Console.WriteLine($"Numbers where n % 4 == {group.Key}: " + string.Join(", ", group));
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
