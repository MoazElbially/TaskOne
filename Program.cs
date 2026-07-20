namespace ConsoleApp2
{
    internal class Book
    {
        public string Title { get; set; }
        public int pages { get; set; }
        public override string ToString()
        {
            return $"Title:{Title} , pages:{pages}";
        }
        static void Main(string[] args)
        {
            #region Q1
            //Book book = new Book();
            //book.Title = "Hello";
            //book.pages = 200;
            //Console.WriteLine(book.ToString());
            #endregion

            #region Q2
            //Console.WriteLine( book.ToString());
            //Console.WriteLine( book.Equals(book));
            //Console.WriteLine( book.GetHashCode());
            //Console.WriteLine( book.GetType());
            #endregion

            #region Q3
            //int pages = 464;
            //int pages = int.Parse("464");
            //int pages = Convert.ToInt32("464");
            #endregion

            #region Q4
            //int x = 0;
            //try
            //{
            //    int result = 10 / x;
            //}
            //catch (DivideByZeroException)
            //{
            //    Console.WriteLine("Cannot divide by zero");
            //}
            //finally { Console.WriteLine("Done");

            #endregion

            #region Q5
            //int pages = 300;
            //double totelPages = pages;
            //Console.WriteLine(totelPages);
            #endregion

            #region Q6
            //double prise = 49.99;
            //int cost=(int) prise;
            //Console.WriteLine(cost);
            #endregion

            #region Q7
            //string pagestext = "464";
            //int peges = Convert.ToInt32(pagestext);
            //Console.WriteLine(peges);
            #endregion

            #region Q8
            //string YearsText = "2023";
            //int Years=int.Parse(YearsText); 
            //Console.WriteLine(Years);

            //string YearsText = "2023";
            //bool result = int.TryParse(YearsText, out int Years);
            //if (result == true)
            //{
            //    Console.WriteLine($"Validyears , {Years}");
            //}
            //else
            //{ 
            //    Console.WriteLine("Invalidyears");
            //}
            #endregion

            #region Q9
            //int Pages = 464;
            //string Pagestext = Pages.ToString();
            //Console.WriteLine(Pagestext);
            //Console.WriteLine(Pagestext.GetType());
            #endregion

            #region Q10
            //int copise = 100;
            //int x = (int) copise;
            //Console.WriteLine(x);
            #endregion

            

























        }

    }
}

