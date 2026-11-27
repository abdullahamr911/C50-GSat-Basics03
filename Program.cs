using System.Drawing;

namespace C50_GSat_Basics03
{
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


        }
    }
}
