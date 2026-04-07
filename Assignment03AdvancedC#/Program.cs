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

            #region Exercise 3: Phone Book

            //// Create a Collection  with 4 contacts
            //Dictionary<string, string> PhoneBook = new Dictionary<string, string>() 
            //{
            //{"Ahmed", "123-456-7890"},
            //{"Sara", "987-654-3210"},
            //{"Ali", "555-555-5555"},
            //{"Mona", "111-222-3333"},
            //// {"Yasmine", "1234-2232-4567" }
            //};

            //// Add a new contact using [] syntax
            //PhoneBook["Mohamed"] = "999-888-7777";

            //// Try adding a duplicate using .Add() — catch the exception and print the error
            //try
            //{
            //PhoneBook.Add("Ahmed", "000-000-0000");
            //}
            //catch (ArgumentException ex)
            //{
            //Console.WriteLine($"\nError Adding Duplicate Contact: {ex.Message}");
            //}

            //// Try adding a duplicate using .TryAdd() — print whether it succeeded
            //var added = PhoneBook.TryAdd("Ali", "01200001111");
            //Console.WriteLine($"\nTrying to add duplicate 'Ali' using TryAdd: Success? {added}");

            //// Search for a contact that doesn’t exist
            //Console.WriteLine(PhoneBook.ContainsKey("Yasmine") 
            //? $"\nYasmine's number: {PhoneBook["Yasmine"]}"
            //: "\nYasmine not found in phone book.");

            //// Get a contact with a fallback of "Not Found"
            //PhoneBook.TryGetValue("Yasmine", out string Number);
            //Console.WriteLine($"Yasmine's number (with fallback): {Number ?? "Not Found"}");

            //// Print all Keys on one line, then all Values on another line
            //Console.WriteLine("\nPhone Book Names: ");
            //Console.WriteLine(string.Join(", ", PhoneBook.Keys));

            //Console.WriteLine("\nAll Phone Numbers: ");
            //Console.WriteLine(string.Join(", ", PhoneBook.Values));
            #endregion

            #region Exercise 4: Unique Email Validator

            //// Create a HashSet<string> with a case-insensitive comparer: new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            //HashSet<string> Emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            //// Add these emails: "ahmed@test.com", "AHMED@test.com", "sara@test.com", "Sara@Test.Com"
            //Emails.Add("ahmed@test.com");
            //Emails.Add("AHMED@test.com");
            //Emails.Add("sara@test.com");
            //Emails.Add("Sara@Test.Com");

            //// Print Count — how many are actually stored? Explain why.
            //Console.WriteLine($"Stored emails Count: {Emails.Count}");
            //Console.WriteLine("\nStored Emails: ");
            //foreach (var email in Emails)
            //{
            //Console.WriteLine(email);
            //}
            //// Explanation: The HashSet is created with a case-insensitive comparer.


            //// Create two sets: Set A = {1,2,3,4,5} and Set B = {4,5,6,7,8}
            //HashSet<int> SetA = new HashSet<int>() { 1, 2, 3, 4, 5 };
            //HashSet<int> SetB = new HashSet<int>() { 4, 5, 6, 7, 8 };

            //// Print the result of: UnionWith, IntersectWith, ExceptWith
            //// Union
            //HashSet<int> UnionSet = new HashSet<int>(SetA);
            //UnionSet.UnionWith(SetB);
            //Console.WriteLine("\nUnion of Set A and Set B: ");
            //PrintSet(UnionSet);

            //// Intersection
            //HashSet<int> IntersectSet = new HashSet<int>(SetA);
            //IntersectSet.IntersectWith(SetB);
            //Console.WriteLine("\nIntersection of Set A and Set B: ");
            //PrintSet(IntersectSet);

            //// Except
            //HashSet<int> ExceptSet = new HashSet<int>(SetA);
            //ExceptSet.ExceptWith(SetB);
            //Console.WriteLine("\nExcept of Set A and Set B (A - B): ");
            //PrintSet(ExceptSet);

            //// Use IsSubsetOf to check if {1,2} is a subset of Set A
            //HashSet<int> Subset = new HashSet<int>() { 1, 2 };
            //bool isSubset = Subset.IsSubsetOf(SetA);
            //Console.WriteLine($"\nIs {{1,2}} a subset of Set A? {isSubset}");
            #endregion

            #region Exercise 5: Print Queue Simulator
            //// Create a Queue<string> and enqueue 5 documents: "Report.pdf", "Invoice.pdf", "Letter.docx", "Resume.pdf", "Photo.jpg"
            //Queue<string> PrintQueue = new Queue<string>();
            //PrintQueue.Enqueue("Report.pdf");
            //PrintQueue.Enqueue("Invoice.pdf");
            //PrintQueue.Enqueue("Letter.docx");
            //PrintQueue.Enqueue("Resume.pdf");
            //PrintQueue.Enqueue("Photo.jpg");

            //// Print the queue contents and Count
            //Console.WriteLine("Print Queue: ");
            //foreach (var doc in PrintQueue)
            //{
            //Console.WriteLine(doc);
            //}
            //Console.WriteLine($"\nQueue Count: {PrintQueue.Count}");

            //// Use Peek to see which document will print next (without removing)
            //Console.WriteLine($"\nNext Document to Print (Peek): {PrintQueue.Peek()}");

            //// Process the queue: Dequeue each document and print "Printing: [name]"
            //Console.WriteLine("\nProcessing Queue: ");
            //while (PrintQueue.Count > 0)
            //{
            //string docToPrint = PrintQueue.Dequeue();
            //Console.WriteLine($"Printing: {docToPrint}");
            //}

            //// Try TryDequeue on the now-empty queue — what happens?
            //bool success = PrintQueue.TryDequeue(out string result);

            //Console.WriteLine("\nTrying TryDequeue on empty queue:");
            //Console.WriteLine($"Success? {success}");
            //Console.WriteLine($"Returned Value: {result ?? "null"}");
            #endregion

            #region Exercise 6: Browser History (Undo)
            //// Create a Stack<string> for browser history
            //Stack<string> BrowserHistory = new Stack<string>();

            //// Push 5 URLs: "google.com", "github.com", "stackoverflow.com", "youtube.com", "claude.ai"
            //BrowserHistory.Push("google.com");
            //BrowserHistory.Push("github.com");
            //BrowserHistory.Push("stackoverflow.com");
            //BrowserHistory.Push("youtube.com");
            //BrowserHistory.Push("claude.ai");

            //// Use Peek to see the current page (top of stack)
            //Console.WriteLine($"Current Page (Peek): {BrowserHistory.Peek()}");

            //// Press "back" 3 times using Pop — print each page you leave
            //Console.WriteLine("\nPressing Back: ");
            //for (int i = 0; i < 3; i++)
            //{
                //string leftPage = BrowserHistory.Pop();
                //Console.WriteLine($"Left Page: {leftPage}");
            //}

            //// Print the current page after going back.
            //Console.WriteLine($"\nCurrent Page after going back: {BrowserHistory.Peek()}");


            //// Try TryPop on an empty stack — what happens?
            //Console.WriteLine("\nEmptying Stack...");
            //while (BrowserHistory.Count > 0)
            //{
                //BrowserHistory.Pop();
            //}

            //bool success = BrowserHistory.TryPop(out string result);

            //Console.WriteLine("\nTrying TryPop on empty stack:");
            //Console.WriteLine($"Success? {success}");
            //Console.WriteLine($"Returned Value: {result ?? "null"}");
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
        static void PrintSet(HashSet<int> set)
        {
            foreach (var item in set)
                Console.Write(item + " ");
            Console.WriteLine();
        }
    }
}

