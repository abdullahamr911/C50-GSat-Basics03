using System.Drawing;

namespace C50_GSat_Basics03
{
    using System.Reflection.Metadata;
    using System.Text;
    using System.Timers;
    using static System.Runtime.InteropServices.JavaScript.JSType;

    internal class Program
    {
        static void Main(string[] args)
        {


            #region question 1
            //Declare string title = "clean code";. Call title.ToUpper() and store it in a new variable upperTitle.Print
            //both title and upperTitle to show that title did not change.
            string title = "clean code";
            string upperTittle = title.ToUpper();
            Console.WriteLine(title);
            Console.WriteLine(upperTittle);
            #endregion

            #region question 2
            //Declare two separate string variables, both set to the literal "Clean Code".Use ReferenceEquals()
            //to check if they point to the same object in memory.
            string st1 = "Clean code";
            string st2 = "Clean code";
            Console.WriteLine(ReferenceEquals(st1, st2));
            #endregion

            #region question 3
            //Create a StringBuilder, Append() the text "Book List", then Append() " - Updated" onto the same
            //object.Print the final result
            StringBuilder sb = new StringBuilder();
            sb.Append("book list ");
            sb.Append("Updated");
            Console.WriteLine(sb.ToString());
            #endregion

            #region question 4
            //Using the StringBuilder from the question above, use Replace() to change "Book List" into "Library".
            //Print the result.
            sb.Replace("book list", "library");
            Console.WriteLine(sb);
            #endregion

            #region question 5
            //Given string title = "Clean Code"; and int pages = 464;, build the sentence "Book: Clean Code,
            //Pages: 464" using the + operator.
            string title1 = "Clean Code";
            int pages = 464;
            Console.WriteLine("book: " + title1 + " pages: " + pages);
            #endregion

            #region question 6
            //Build the same sentence as above, but using string interpolation ($"...")
            Console.WriteLine($"book: {title1} pages: {pages}");
            #endregion

            #region question 7
            //Build the same sentence again, but using string.Format().
            Console.WriteLine(string.Format("book: {0} pages: {1}", title1, pages));
            #endregion

            #region question 8
            //Given int pages = 464;, write an if / else statement that prints "Long Book" if pages is greater than
            //300, otherwise prints "Short Book".
            if (pages >= 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }
            #endregion

            #region       question 9
            //Given int pages = 464; and bool isAvailable = true;, print "You can borrow this book" only if pages is
            //greater than 300 and isAvailable is true.Use the && operator.
            bool isAvailable = true;
            if (pages >= 300 && isAvailable == true)
            {
                Console.WriteLine("You can borrow this book");
            }

            #endregion

            #region question 10
            //Given string title = "Refactoring";, write a switch statement that prints "Great choice!" if the title is
            //"Clean Code", "Nice pick!" if it's "Refactoring", and "Never heard of it" for anything else.                  
            string title2 = "Refactoring";
            switch (title2)
            {
                case "clean code":
                    Console.WriteLine("Great choice!");
                    break;
                case "refactoring":
                    Console.WriteLine("nice pick!");
                    break;
                default:
                    Console.WriteLine("never heard of it");
                    break;

            }
            {

            }
            #endregion

            #region question 11
            //Given int pages = 464;, use the ternary operator to store "Long Book" or "Short Book" into a
            //variable sizeLabel(same rule as question 8: long if pages > 300).
            string sizeLabel = pages >= 300 ? "Long Book" : "Short Book";

            #endregion

            #region question 12
            //Given string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };, use a for loop
            //to print each book with its position number, like 1. Clean Code
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }



            #endregion

            #region question 13
            //Using the same books array, use a while loop to print every book title.
            string[] books1 = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            int j = 0;
            while (j < books1.Length)
            {

                Console.WriteLine(books1[j]);
                j++;
            }
            #endregion

            #region question 14
            //Write a do -while loop that prints "Checking book..." exactly 3 times
            int k = 0;
            do
            {
                Console.WriteLine("checking books");
                k++;
            }
            while (k < 3);
            #endregion

            #region question 15
            //Using the same books array, use a foreach loop to print every book title.
            string[] books3 = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            foreach (string book3 in books3)

            {
                Console.WriteLine(book3);
            }
            #endregion

            #region question 16
            //Using the same books array, loop through it and print each title, but stop completely(break) once
            //you reach "Refactoring".
            string[] books4 = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            for (int i = 0; i < books4.Length; i++)
            {
                if (books4[i] == "Refactoring")
                {
                    break;
                }
                Console.WriteLine(books4[i]);
            }
            #endregion

            #region question 17
            //Using the same books array, print every title except "The Pragmatic Programmer"(skip it with
            //continue, don't stop the loop)
            string[] books5 = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            for (int i = 0; i < books5.Length; i++)
            {

                if (books5[i] == "The Pragmatic Programmer")
                {
                    continue;
                }
                Console.WriteLine(books5[i]);
            }

            #endregion

            #region  question 18
            //Write a method PrintFirstBook() that prints the first book in the books array.If the array is empty,
            //use return to exit the method early instead of printing anything.

            // i can't solve this
            {
            #endregion



            }
        }
    }
}