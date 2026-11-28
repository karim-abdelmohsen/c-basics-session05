namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question(1)
            /* 1- Add a private string password = "secret"; field to a Book class.
               Try to print it from Main (outside the class). What happens, and why?
            */
            Book book = new Book();
            // Console.WriteLine(book.password);  
            // Compile Error CS0122
            // What happens: compile error ('Book.password' is inaccessible due to its protection level).
            // Why: private members are accessible ONLY inside the class that declares them.
            #endregion
            #region Question(2)
            /* 2- Add an internal int copiesInStock = 5; field to Book.
               Print it from Main. Does it compile? Why?
            */
            Console.WriteLine(book.copiesInStock);
            // Yes, it compiles.
            // Why: internal members are accessible anywhere inside the SAME assembly (project),
            // and Program and Book are both in the same project.
            #endregion
            #region Question(3)
            /* 3- Add a public string Title; field to Book.
               Set it and print it from Main.
            */
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
            #endregion
            #region Question(4)
            /* 4- Declare an enum Genre { Fiction, NonFiction, Science }.
               Add a Genre property to Book, assign it Genre.Science, and print it.
            */
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);
            #endregion
            #region Question(5)
            /* 5- Using the Genre enum above, print the underlying int value of
               Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            */
            Console.WriteLine((int)Genre.Fiction);     
            Console.WriteLine((int)Genre.NonFiction);  
            Console.WriteLine((int)Genre.Science);     
            #endregion
            #region Question(6)
            /* 6- Given int genreNumber = 1;, cast it into a Genre value and print the result.
            */
            int genreNumber = 1;
            Genre genreFromNumber = (Genre)genreNumber;
            Console.WriteLine(genreFromNumber);
            #endregion
            #region Question(7)
            /* 7- Given Genre genre = Genre.Fiction;, convert it into a string
               using ToString() and print it.
            */
            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine(genreString);
            #endregion
            #region Question(8)
            /* 8- Given string genreText = "Science";, convert it into a Genre value
               using Enum.Parse() and print the result.
            */
            string genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsedGenre);
            #endregion
            #region Question(9)
            /* 9- Given string genreText = "Mystery"; (not a valid Genre value),
               use Enum.TryParse() to attempt the conversion.
               Print "Unknown genre" if it fails.
            */
            string genreText2 = "Mystery";
            if (Enum.TryParse(genreText2, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");   // Unknown genre
            }
            #endregion






        }
    }
}
