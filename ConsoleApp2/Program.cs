
using System.Drawing;
using System.Runtime.Intrinsics.X86;

namespace FirstApplication
{
    internal class Program
    {
        class Book
        {
            public string Title;
            public int Pages;
        }

        static void Main(string[] args)
        {
            #region Question 1

            // 1-  Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in variable of type object.Print it

            // Book book = new Book();
            // book.Title = "C#";
            // book.Pages = 300;

            // object obj = book;
            //Console.WriteLine(obj);

            #endregion

            #region Question 2 
            // 2 - Q02.  Using the Book class above, print the result of calling ToString(), Equals() (compare book with  itself), GetHashCode(), and GetType() on book
            //Console.WriteLine(book.ToString());
            //Console.WriteLine(book.Equals(book));
            //Console.WriteLine(book.GetHashCode());
            //Console.WriteLine(book.GetType());

            #endregion

            #region Question 3 
            // 3- Look at the line below. Is it a compile-time error, a runtime error, or a logical error? Fix it.int pages = "464";
            // int pages = 464;
            #endregion

            #region Question 4  
            //  Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot divide by zero", and then prints "Done" in a finally block.
            //try
            //{
            //    int result = 10 / 0;
            //}
            //catch (DivideByZeroException)
            //{
            //    Console.WriteLine("Cannot divide by zero");
            //}
            //finally
            //{
            //    Console.WriteLine("Done");
            //}
            #endregion

            #region Question 5
            //  5-Declare an int pages = 300; then store it in a double variable without using a cast
            //int pages = 300;
            //double number = pages;
            #endregion

            #region Question 6
            //Declare a double price = 49.99; then convert it into an int using a cast.
            //double price = 49.99;
            //int newPrice = (int)price;

            //Console.WriteLine(newPrice);
            #endregion

            #region Question 7
            //.  Given string pagesText = "464";, convert it into an int using the Convert class
            //string pagesText = "464";
            //int pages = Convert.ToInt32(pagesText);
            #endregion

            #region Question 8 
            // Given string yearText = "2023";, convert it using int.Parse(). Then given string badText = "abc";, use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.
            //string yearText = "2023";
            //int year = int.Parse(yearText);

            //string badText = "abc";
            //int number;

            //if (int.TryParse(badText, out number))
            //{
            //    Console.WriteLine(number);
            //}
            //else
            //{
            //    Console.WriteLine("Invalid number");
            //}
            #endregion

            #region Question 9
            // Given int pages = 464;, convert it into a string using ToString() and print its type using GetType() to prove it's now a string
            //int pages = 464;
            //string text = pages.ToString();

            //Console.WriteLine(text);
            //Console.WriteLine(text.GetType());
            #endregion


            #region Question 10
            //Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int  variable, and print both.
            int copies = 100;

            object obj = copies;

            int newCopies = (int)obj;

            Console.WriteLine(obj);
            Console.WriteLine(newCopies);
            #endregion


        }
    }
}
