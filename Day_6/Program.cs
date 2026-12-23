// using System.Data.Common; //can't find file

// class Progaram {
// static void Main()
// {
//     try
//     {
//         //Your logic goes here
//     }
//     catch (Exception ex)
//     {
//     // Exception logging code goes here
//     }
//     finally{
//     // Always execute whether an exception occured or not 
//     //cleaning up codes goes here
//               }
// }
// }








// class Program
// {
//     static void Main()
//     {
//         try
//         {
//             Console.Write("Enter a number to divide 100 by: ");
//             string input = Console.ReadLine();
//             int divisor = int.Parse(input); // Can throw FormatException or OverflowException
            
//             int result = 100 / divisor;     // Can throw DivideByZeroException
//             Console.WriteLine($"Result: {result}");

//             throw new Exception("Something is broken :(");
           
//         }
//         catch (FormatException ex)
//         {
//             Console.WriteLine($"Invalid input format: {ex.Message}");
//         }
//         catch (DivideByZeroException)
//         {
//             Console.WriteLine("Cannot divide by zero.");
//         }
//         catch (Exception ex) // Catch-all fallback (must come last)
//         {
//             Console.WriteLine("------------------------------------------");
//             Console.WriteLine($"Message: {ex.Message}");
//             // Console.WriteLine($"StackTrace: {ex.StackTrace}");
//             // Console.WriteLine($"InnerException: { ex.InnerException }");
//             Console.WriteLine("------------------------------------------");

//         }
//         finally
//         {
//             // Always executes, whether an exception occurred or not
//             Console.WriteLine("Execution attempt finished. Cleaning up resources...");
//         }
//     }
// }








// List<string> hey = new List<string>();









    // public class Program
    // {
    //     static void Main()
    //     {
    //         // Usage
    //         var intStore = new DataStore<int>();
    //         intStore.Save(42); // Compile-time type safety!

    //     }
    // }

    // // Generic Class Example
    // public class DataStore<T> where T: new()
    // {
    //     private T _data;

    //     public void Save(T item) => _data = item;
    //     public T Load() => _data;
    // }

    // public class GenericsTest : DataStore<string>
    // {
    //     public GenericsTest()
    //     {
            
    //     }
        
    // }





