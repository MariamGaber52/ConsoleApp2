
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

            Book book = new Book();
            book.Title = "C#";
            book.Pages = 300;

            object obj = book;
            Console.WriteLine(obj);

            #endregion


        }
    }
}
