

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

