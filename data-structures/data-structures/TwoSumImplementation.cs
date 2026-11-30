using System.Collections.Generic;

public static class TwoSumImplementation
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Enter maximum dictionary size:");
        int maxDictionarySize = int.Parse(Console.ReadLine());
        Dictionary<int, int> sampleIntegers = new Dictionary<int, int>();
        int c = 0;
        while (c < maxDictionarySize)
        {
            Console.WriteLine($"Enter sample no. {c + 1}:");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int number))
            {
                sampleIntegers[c] = number;
                c++;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }
        }
        Console.WriteLine($"Enter target sum:");
        int target = int.Parse(Console.ReadLine());
        int[] result = TwoSum(sampleIntegers, target);
        if (result.Length == 2)
        {
            Console.WriteLine($"Indices: {result[0]} and {result[1]}.");
        }
        else
        {
            Console.WriteLine("No solution found.");
        }
    }
    public static int[] TwoSum(Dictionary<int, int> dictInt, int desiredNumber)
    {
        foreach(var kvp in dictInt)
        {
            int num = kvp.Value;
            int index = kvp.Key;
            int complement = desiredNumber - num;
            if (dictInt.ContainsKey(complement))
            {
                return new int[] { index, dictInt.FirstOrDefault(kvp => kvp.Value == complement).Key };
            }
            if (!dictInt.ContainsKey(num))
            {
                dictInt[num] = index;
            }
        }        
        return new int[0];
    }
}