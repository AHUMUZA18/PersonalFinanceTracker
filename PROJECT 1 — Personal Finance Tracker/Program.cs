using System;
using System.Collections.Generic; // Needed to use List<T>

namespace PersonalFinanceTracker
{
    class Program
    {
        static decimal income = 0m; // stores the user's income
        static List<Expense> expenses = new List<Expense>(); // stores all expenses

        static List<string> allowedCategories = new List<string>
        {
            "Food",
            "Rent",
            "Transport",
            "Entertainment",
            "Utilities",
            "Shopping",
            "Health",
            "Other"
        };

        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.Clear();// Clears the screen each time the menu shows

                Console.WriteLine("=== Personal Finance Tracker ===");
                Console.WriteLine("1. Enter Income");
                Console.WriteLine("2. Add Expense");
                Console.WriteLine("3. View Summary");
                Console.WriteLine("4. View Category Breakdown");
                Console.WriteLine("5. View Spending graph");
                Console.WriteLine("6. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();// Reads what the user typed

                switch (choice)
                {
                    case "1":
                        income = GetIncome();
                        break;
                    case "2":
                        AddExpenses(expenses);
                        break;
                    case "3":
                        decimal totalExpenses = CalculateTotalExpenses(expenses);
                        DisplaySummary(income, totalExpenses);
                        Console.WriteLine("Press Enter to return to the menu...");
                        Console.ReadLine(); // <-- This is the missing piece

                        break;
                    case "4":
                        DisplayCategoryBreakdown(expenses);
                        Console.WriteLine("\nPress Enter to return to the menu...");
                        Console.ReadLine();

                        break;
                    case "5":
                        DisplaySpendingGraph(expenses);
                        Console.WriteLine("Press Enter to go back to Main Menu");
                        Console.ReadLine();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Good Bye");
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;

                }
            }



        }

        // This method asks the user for their income and returns it as a decimal
        static decimal GetIncome()
        {
            Console.Write("Enter your monthly income: ");

            // Convert the user's input (string) into a decimal number
            decimal income = Convert.ToDecimal(Console.ReadLine());

            return income; // Send the value back to Main()
        }

        // This method allows the user to enter multiple expenses
        static void AddExpenses(List<Expense> expenses)
        {
            while (true) // Loop until the user types "done"
            {
                Console.WriteLine("Allowed categories");
                foreach (String category in allowedCategories)
                {
                    Console.WriteLine($"-{category}");
                }
                // Create a new Expense object for each entry
                Expense expense = new Expense();

                Console.Write("Enter expense category (or 'done' to finish): ");
                expense.Category = Console.ReadLine();

                // If the user types "done", stop asking for expenses
                if (expense.Category.ToLower() == "done")
                {
                    break;
                }

                // Validating category
                if (!allowedCategories.Contains(expense.Category))
                {
                    Console.WriteLine("Invalid category. Please choose from the list provided");
                    continue; // Ask again
                }

                Console.Write("Enter expense amount: ");

                // Convert the amount from string to decimal
                expense.Amount = Convert.ToDecimal(Console.ReadLine());

                // Add the new expense object to the list
                expenses.Add(expense);

                Console.WriteLine("Expense added!");
                Console.WriteLine();
            }
        }
        static decimal CalculateTotalExpenses(List<Expense> expenses)
        {
            decimal total = 0m;

            // Loop through each expense and add it to the total
            foreach(Expense expense in expenses)
            {
                total += expense.Amount;
            }
            return total;
        }
        static void DisplayCategoryBreakdown(List<Expense> expenses)
        {
            Console.WriteLine("\n----- Expense Breakdown by Category -----");

            // Dictionary to store totals per category
            Dictionary<string, decimal> categoryTotals = new Dictionary<string, decimal>();

            // Initialize all categories with 0
            foreach (string category in allowedCategories)
            {
                categoryTotals[category] = 0m;
            }

            // Add expenses to their categories
            foreach (Expense expense in expenses)
            {
                if (categoryTotals.ContainsKey(expense.Category))
                {
                    categoryTotals[expense.Category] += expense.Amount;
                }
            }

            // Display results
            foreach (var entry in categoryTotals)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($"{entry.Key}: {entry.Value:C}");
            }

            Console.WriteLine("-----------------------------------------");
        }
        static void DisplaySummary(decimal income, decimal totalExpenses)
        {
            Console.WriteLine();
            Console.WriteLine("------------Summary--------");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Income: {income:C}");

            Console.ForegroundColor= ConsoleColor.Red;
            Console.WriteLine($"TotalExpenses: {totalExpenses:C}");

            // Calculating remaining balance
            decimal remaining = income - totalExpenses;
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Remaining balance: {remaining:C}");

            // Calculate percentage spent
            decimal percentSpent = 0m;
            if (income > 0)
            { 
                percentSpent = Math.Round((totalExpenses /  income) * 100, 2);
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Percentage of income spent: {percentSpent}%");
            Console.WriteLine("-------------------");
        }
        static void DisplaySpendingGraph(List<Expense> expenses)
        {
            Console.WriteLine("\n----- Spending Graph by Category -----");

            // 1. Build category totals (same idea as before)
            Dictionary<string, decimal> categoryTotals = new Dictionary<string, decimal>();

            // Initialize all categories with 0
            foreach (string category in allowedCategories)
            {
                categoryTotals[category] = 0m;
            }

            // Add each expense to its category total
            foreach (Expense expense in expenses)
            {
                if (categoryTotals.ContainsKey(expense.Category))
                {
                    categoryTotals[expense.Category] += expense.Amount;
                }
            }

            // 2. Decide how much money each "#" represents
            decimal scale = 10m; // 1 hash = $10 (you can change this)

            // 3. Draw a bar for each category
            foreach (var entry in categoryTotals)
            {
                string categoryName = entry.Key;
                decimal total = entry.Value;

                // Calculate how many "#" characters to draw
                int barLength = (int)(total / scale);

                // Make sure categories with very small amounts still show at least 1 bar if > 0
                if (total > 0 && barLength == 0)
                {
                    barLength = 1;
                }

                string bar = new string('#', barLength);

                // Optional: color based on size
                if (total == 0)
                {
                    Console.ForegroundColor = ConsoleColor.DarkGray;
                }
                else if (total < 50)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                }
                else if (total < 200)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                }

                // Align the category names so the bars line up nicely
                Console.WriteLine($"{categoryName,-12} | {bar}  ({total:C})");

                Console.ResetColor();
            }

            Console.WriteLine("--------------------------------------");
        }
    }

    // This class represents a single expense with a category and amount
    class Expense
    {
        public string Category { get; set; } // e.g., "Food", "Rent"
        public decimal Amount { get; set; }  // e.g., 50.75
    }
}