namespace C__Basics_01
{
    internal class Book
    {
        public string Title;
        public int Pages;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01. Create a Book class with a Title (string) and Pages (int).
            //      Create a Book object and store it in a variable of type object. Print it.
            object obj = new Book();
            Console.WriteLine(obj);

            // Q02. Using the Book class above, print the result of calling ToString(),
            //      Equals() (compare book with itself), GetHashCode(), and GetType() on book.
            Book book = new Book();
            book.Title = "C# Programming";
            book.Pages = 464;
            Console.WriteLine(book.ToString());
            Console.WriteLine(book.Equals(book));
            Console.WriteLine(book.GetHashCode());
            Console.WriteLine(book.GetType());

            // Q03. Look at the line below. Is it a compile-time error, a runtime error,
            //      or a logical error? Fix it.
            //      int pages = "464";
            // Compile-time error
            int pages = 464;
            Console.WriteLine(pages);

            // Q04. Write code that divides 10 by 0 inside a try block, catches the exception,
            //      prints "Cannot divide by zero", and then prints "Done" in a finally block.
            int zero = 0;
            try
            {
                int result = 10 / zero;
                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            }

            // Q05. Declare an int pages = 300; then store it in a double variable without using a cast.
            int pagesCount = 300;
            double pagesDouble = pagesCount;
            Console.WriteLine(pagesDouble);

            // Q06. Declare a double price = 49.99; then convert it into an int using a cast.
            double price = 49.99;
            int priceInt = (int)price;
            Console.WriteLine(priceInt);

            // Q07. Given string pagesText = "464";, convert it into an int using the Convert class.
            string pagesText = "464";
            int pagesFromText = Convert.ToInt32(pagesText);
            Console.WriteLine(pagesFromText);

            // Q08. Given string yearText = "2023";, convert it using int.Parse().
            //      Then given string badText = "abc";, use int.TryParse() to safely try
            //      converting it, and print "Invalid number" if it fails.
            string yearText = "2023";
            int year = int.Parse(yearText);
            Console.WriteLine(year);

            string badText = "abc";
            int badNumber;
            if (int.TryParse(badText, out badNumber))
            {
                Console.WriteLine(badNumber);
            }
            else
            {
                Console.WriteLine("Invalid number");
            }

            // Q09. Given int pages = 464;, convert it into a string using ToString()
            //      and print its type using GetType() to prove it's now a string.
            int pagesNumber = 464;
            string pagesString = pagesNumber.ToString();
            Console.WriteLine(pagesString.GetType());

            // Q10. Declare int copies = 100;. Box it into an object variable,
            //      then unbox it back into a new int variable, and print both.
            int copies = 100;
            object boxedCopies = copies;
            int unboxedCopies = (int)boxedCopies;
            Console.WriteLine(boxedCopies);
            Console.WriteLine(unboxedCopies);

            Console.ReadKey();
        }
    }
}