// Online C# compiler (editor) for free
// Write and run C# online using this editor.
using System;
using System.Collections.Generic;

namespace Name{
public class program {
    public static void Main(string[] args) {
        string choice = "";
        do{
        Console.WriteLine( "Choose from the following options: \n" +
"P- Print numbers: \n" +
"A- Add a number: \n"  +
"M- Display mean of the numbers: \n" +
"S- Display the smallest number: \n" +
"L- Display the largest number: \n" +
"F- Search for a number in the list and if found display the index: \n" +
"C- Clearing out the list: \n" +
"Q- Quit \n");
         Console.WriteLine("Enter your choice : " );
        string input = Console.ReadLine()?? "";
         choice = input.Trim().ToUpper();
        List<int>num = new List<int> {1, 2 , 3, 4, 5};
        switch (choice){
            case "P":
                if(num == null || num.Count == 0){
                    Console.WriteLine("The list is empty");
                }
                else
                {
                 Console.WriteLine( $"[{string.Join(",", num)} ]");   
                }
                break;
                case "A":
                Console.WriteLine("Enter the number: ");
               int number = int.Parse(Console.ReadLine());
                num.Add(number);
                Console.WriteLine($"{number} added");
                break;
                case "M":
                if(num == null|| num.Count == 0){
                     Console.WriteLine("Unable to calculate");
                }
                else{
                    double sum = 0;
                    foreach (var n in num)
                    {
                        sum+=n;
                    }
                    double mean = sum / num.Count;
                    Console.WriteLine($"Mean: {mean}");
                    
                }
                 break;
                case "S":
                if (num == null || num.Count == 0) {
                    Console.WriteLine("Unable to determine the smallest number");
             }
                else
                {
                int smallest = num[0];
                foreach (int n in num)
                {
                    if(n < smallest){
                        smallest = n;
                    }
                    
                }
                
                    Console.WriteLine($"The smallest number is: {smallest}");
                }
                break;
                case "L":
                     if (num == null || num.Count == 0 ) {
                    Console.WriteLine("Unable to determine largest number");
             }
                else
                {
                int largest = num[0];
                foreach (int n in num)
                {
                    if(n > largest) {
                        largest = n;
                    }
                    
                }
                
                    Console.WriteLine($"The largest number is: {largest}");
                }
                break;
                case "Q":
                                   Console.WriteLine("GOOD BYE");
                break; 
                default:
            Console.WriteLine("Unknown selection");
            break;
    }
} while (choice != "Q");
    

    
}
        }
}
