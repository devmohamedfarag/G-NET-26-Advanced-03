using static System.Formats.Asn1.AsnWriter;

namespace Assignment03AdvancedC_
{
    class Program
    {
        static void Main()
        {
            #region Exercise 1: Student Grade Manager
            //// Create a Collection of Student Grades
            //List<int> Grades = new List<int>() { 85, 92, 78, 95, 88, 70, 100, 65 };

            //// Print the collection
            //Console.WriteLine("Student Grades: ");
            //PrintList(Grades);

            //// Count, first and last grade
            //Console.WriteLine($"\nCount: {Grades.Count}");
            //Console.WriteLine($"\nFirst Grade: {Grades.First()}");
            //Console.WriteLine($"\nLast Grade: {Grades.Last()}");

            //// Sort the grades ascending
            //Grades.Sort();
            //Console.WriteLine("\nSorted Grades (Ascending): ");
            //PrintList(Grades);

            //// Get the first grade above 90
            //int firstAbove90 = Grades.FirstOrDefault(g => g > 90);
            //Console.WriteLine($"\nFirst Grade Above 90: {firstAbove90}");

            //// Get all grades below 75(failing grades)
            //var failingGrades = Grades.Where(g => g < 75).ToList();
            //Console.WriteLine("\nFailing Grades (Below 75): ");
            //PrintList(failingGrades);

            //// Remove all failing grades (below 75)
            //Grades.RemoveAll(g => g < 75);
            //Console.WriteLine("\nGrades After Removing Failing Grades: ");
            //PrintList(Grades);

            //// Check if any grade equals 100
            //var equals100 = Grades.Any(g => g == 100);
            //Console.WriteLine($"\nAny Grade Equals 100: {equals100}");

            //// Create a List<string> where each grade becomes "Grade: X"
            //var gradeStrings = Grades.Select(g => $"Grade: {g}").ToList();
            //Console.WriteLine("\nGrade Strings: ");
            //foreach (var gradeStr in gradeStrings)
            //{
            //Console.WriteLine(gradeStr);
            //}
            #endregion

            #region Exercise 2: Leaderboard
            //// Create a Dictionary for a Leaderboard
            //SortedDictionary<int, string> LeaderBoard = new SortedDictionary<int, string>();

            //// Add Entries to the Leaderboard
            //LeaderBoard.Add(500, "Ahmed");
            //LeaderBoard.Add(200, "Sara");
            //LeaderBoard.Add(800, "Ali");
            //LeaderBoard.Add(350, "Mona");
           //// LeaderBoard.Add(999, "Mohamed");


            //// Print the Leaderboard
            //Console.WriteLine("Leaderboard: ");
            //foreach (var item in LeaderBoard)
            //{
                //Console.WriteLine($"Score: {item.Key}, Player: {item.Value}");
            //}

            //// Access the first key and first value 
            //Console.WriteLine($"\nFirst Score: {LeaderBoard.Keys.First()}, First Player: {LeaderBoard.Values.First()}");

            //// Check if score 500 exists
            //var score500Exists = LeaderBoard.ContainsKey(500);
            //Console.WriteLine($"\nScore 500 Exists: {score500Exists}");

            //// Safely get the player with score 999
            //LeaderBoard.TryGetValue(999, out string player);
            //Console.WriteLine($"\nPlayer with Score 999: {player?? "Not Found"}");

            //// Remove the player with score 200 and print the updated list
            //LeaderBoard.Remove(200);
            //Console.WriteLine("\nUpdated Leaderboard after Removing Score 200: ");
            //foreach (var item in LeaderBoard)
            //{
                //Console.WriteLine($"Score: {item.Key}, Player: {item.Value}");
            //}
            #endregion
        }

        public static void PrintList(List<int> list)
        {
            foreach (var grade in list)
            {
                Console.Write(grade + " ");
            }
            Console.WriteLine();
        }
    }
}

