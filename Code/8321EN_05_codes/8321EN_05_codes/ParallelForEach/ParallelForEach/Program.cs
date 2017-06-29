using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

class SimpleForEach
{
    static void Main()
    {
        string[] localStrings = "I am doing a simple example of a Parallel foreach loop".Split(' ');

        Parallel.ForEach(localStrings, currentString =>
                {

                    Console.WriteLine("Current word is - {0}, and the current thread is - {1}", currentString,
                                        Thread.CurrentThread.ManagedThreadId);
                } 
             ); 

        Console.ReadLine();
    }
}
