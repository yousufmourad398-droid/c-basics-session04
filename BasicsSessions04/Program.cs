namespace BasicsSessions04
{
    internal class Program
    {
        static void Main(string[] args)
        {
{
                #region Question 1 - One-Dimensional Array
                double[] prices = { 25.5, 40.0, 33.75 };
                Console.WriteLine(prices[1]); // 40
                #endregion

                #region Question 2 - 2D Multidimensional Array
                int[,] shelfCopies =
                {
                { 3, 5 }, // shelf 0
                { 1, 4 }  // shelf 1
            };
                Console.WriteLine(shelfCopies[1, 0]); // 1
                #endregion

                #region Question 3 - Method with No Parameters
                PrintWelcomeMessage();
                #endregion

                #region Question 4 - Method with Parameter
                PrintBookTitle("Clean Code");
                #endregion

                #region Question 5 - Pass Value Type by Value
                int pages5 = 400;
                AddBonusPages(pages5);
                Console.WriteLine(pages5);
                // Expected: 400
                // Why: 'int' is a Value Type passed by value, so the method receives a copy of 'pages5' and the original variable remains unchanged.
                #endregion

                #region Question 6 - Pass Reference Type by Value
                double[] prices6 = { 25.5, 40.0 };
                ApplyDiscount(prices6);
                Console.WriteLine(prices6[0]);
                // Expected: 20.5
                // Why: Arrays are Reference Types, so the method receives a copy of the reference pointing to the same array in the Heap, modifying its elements directly.
                #endregion

                #region Question 7 - Pass Value Type by Reference (ref)
                int pages7 = 400;
                AddBonusPagesByRef(ref pages7);
                Console.WriteLine(pages7);
                // Difference from Q5: Prints 450 instead of 400 because 'ref' passes the memory address of the original variable, allowing the method to modify it directly.
                #endregion

                #region Question 8 - Reassign Reference Type using ref
                ReplaceArray(ref prices6);
                Console.WriteLine(prices6.Length); // 3
                #endregion

                #region Question 9 - out Parameter
                if (TryGetPrice("Clean Code", out double bookPrice))
                {
                    Console.WriteLine($"Price found: {bookPrice}");
                }
                else
                {
                    Console.WriteLine("Book not found.");
                }
                #endregion

                #region Question 10 - Optional Parameter
                PrintBookInfo("Clean Code");
                PrintBookInfo("Clean Code", 464);
                #endregion

                #region Question 11 - Named Arguments
                PrintBookInfo(pages: 464, title: "Clean Code");
                #endregion

                #region Question 12 - params Keyword
                PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
                #endregion
            }

            // Q3
            static void PrintWelcomeMessage()
            {
                Console.WriteLine("Welcome to the Library!");
            }

            // Q4
            static void PrintBookTitle(string title)
            {
                Console.WriteLine("Book title: " + title);
            }

            // Q5
            static void AddBonusPages(int pages)
            {
                pages += 50;
            }

            // Q6
            static void ApplyDiscount(double[] prices)
            {
                prices[0] -= 5;
            }

            // Q7
            static void AddBonusPagesByRef(ref int pages)
            {
                pages += 50;
            }

            // Q8
            static void ReplaceArray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }

            // Q9
            static bool TryGetPrice(string title, out double price)
            {
                if (title == "Clean Code")
                {
                    price = 25.5;
                    return true;
                }

                price = 0;
                return false;
            }

            // Q10 & Q11
            static void PrintBookInfo(string title, int pages = 300)
            {
                Console.WriteLine($"Title: {title}, Pages: {pages}");
            }

            // Q12
            static void PrintAllTitles(params string[] titles)
            {
                foreach (string title in titles)
                {
                    Console.WriteLine(title);
                }
            }
        }
    }
}
    

