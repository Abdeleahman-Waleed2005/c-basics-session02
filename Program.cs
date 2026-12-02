namespace C__Basics_Session02_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q01 - Create a Book object and store it in an object variable
            object book1 = new Book("C# Programming", 300);
            Console.WriteLine(book1);


            // Q02 - Call ToString(), Equals(), GetHashCode(), and GetType()
            Book book2 = new Book("ASP.NET", 250);

            Console.WriteLine(book2.ToString());
            Console.WriteLine(book2.Equals(book2));
            Console.WriteLine(book2.GetHashCode());
            Console.WriteLine(book2.GetType());


            // Q03 - Fix the compile-time error
            int pages = 464;
            Console.WriteLine(pages);


            // Q04 - Divide by zero using try, catch, and finally
            try
            {
                int result = 10 / 0;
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


            // Q05 - Convert int to double without using a cast
            int pagesCount = 300;
            double doublePages = pagesCount;

            Console.WriteLine(doublePages);


            // Q06 - Convert double to int using a cast
            double price = 49.99;
            int intPrice = (int)price;

            Console.WriteLine(intPrice);


            // Q07 - Convert string to int using Convert class
            string pagesText = "464";
            int convertedPages = Convert.ToInt32(pagesText);

            Console.WriteLine(convertedPages);


            // Q08 - Use int.Parse() and int.TryParse()
            string yearText = "2023";
            int year = int.Parse(yearText);

            Console.WriteLine(year);

            string badText = "abc";
            int number;

            if (int.TryParse(badText, out number))
            {
                Console.WriteLine(number);
            }
            else
            {
                Console.WriteLine("Invalid number");
            }


            // Q09 - Convert int to string and print its type
            int pageNumber = 464;
            string pageString = pageNumber.ToString();

            Console.WriteLine(pageString);
            Console.WriteLine(pageString.GetType());


            // Q10 - Boxing and Unboxing
            int copies = 100;

            object boxedCopies = copies;

            int newCopies = (int)boxedCopies;

            Console.WriteLine(copies);
            Console.WriteLine(newCopies);
        }

    }
}
