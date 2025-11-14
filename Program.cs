using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Write("Enter the number of test cases t (1 ≤ t ≤ 100), or enter 'q' to quit: ");
            string input = Console.ReadLine();

            // Check if user wants to quit
            if (input.ToLower() == "q")
            {
                Console.WriteLine();
                Console.WriteLine("Program exited!");
                break;
            }

            // Check if input is an integer and within range 1-100
            if (!int.TryParse(input, out int t) || t < 1 || t > 100)
            {
                Console.WriteLine("Invalid input, please enter an integer between 1-100 or 'q' to quit!!");
                Console.WriteLine();
                continue;
            }

            // Store all test case results
            List<string> results = new List<string>();
            bool testCancelled = false;

            for (int i = 0; i < t; i++)
            {
                Console.WriteLine($"\nTest Case {i + 1}:");

                // Input x (x ≥ 1, no upper limit)
                int x = 0;  // Initialize x
                bool xInputCompleted = false;

                while (true)
                {
                    Console.Write("Enter energy value x (x ≥ 1), or enter 'q' to quit, 'c' to cancel: ");
                    string xInput = Console.ReadLine();

                    if (xInput.ToLower() == "q")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Program exited!");
                        return;
                    }

                    if (xInput.ToLower() == "c")
                    {
                        testCancelled = true;
                        break;
                    }

                    if (int.TryParse(xInput, out x) && x >= 1)
                    {
                        xInputCompleted = true;
                        break;
                    }
                    Console.WriteLine();
                    Console.WriteLine("Invalid input, please enter an integer greater than or equal to 1, 'q' to quit, or 'c' to cancel!");
                }

                if (testCancelled) break;
                if (!xInputCompleted) continue;  // If x input not completed, continue to next test case

                // Input n (0 ≤ n ≤ 10, required input)
                int n = 0;  // Initialize n
                bool nInputCompleted = false;

                while (true)
                {
                    Console.Write($"Current energy value is {x}, enter wave count n (0 ≤ n ≤ 10), or enter 'q' to quit, 'c' to cancel: ");
                    string nInput = Console.ReadLine();

                    if (nInput.ToLower() == "q")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Program exited!");
                        return;
                    }

                    if (nInput.ToLower() == "c")
                    {
                        testCancelled = true;
                        break;
                    }

                    if (int.TryParse(nInput, out n) && n >= 0 && n <= 10)
                    {
                        nInputCompleted = true;
                        break;
                    }
                    Console.WriteLine();
                    Console.WriteLine("Invalid input, please enter an integer between 0-10, 'q' to quit, or 'c' to cancel!");
                }

                if (testCancelled) break;
                if (!nInputCompleted) continue;  // If n input not completed, continue to next test case

                // Calculate total energy
                int total = 0;
                for (int j = 0; j < Math.Abs(n); j++)
                {
                    if (j % 2 == 0)
                        total += x;  // even index: +x
                    else
                        total -= x;  // odd index: -x
                }

                // Save result
                results.Add($"Test {i + 1} Energy value: {x} Wave count: {n} Total energy: {total}");

                // Display completion message
                Console.WriteLine($"Test Case {i + 1} completed! Current test energy value: {total}");
            }

            // After all test cases are completed or cancelled, output results
            Console.WriteLine();

            if (testCancelled)
            {
                Console.WriteLine("Test cancelled! Displaying completed test cases:");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("All Test Cases Results Summary:");
                Console.WriteLine();
            }

            if (results.Count > 0)
            {
                foreach (string result in results)
                {
                    Console.WriteLine(result);
                }
            }
            else
            {
                Console.WriteLine("No test cases completed.");
            }

            Console.WriteLine();
            Console.Write("Press Enter to continue new tests, or enter 'q' to quit: ");
            string finalInput = Console.ReadLine();
            if (finalInput.ToLower() == "q")
            {
                Console.WriteLine();
                Console.WriteLine("Program exited!");
                break;
            }
            Console.Clear();
        }
    }
}