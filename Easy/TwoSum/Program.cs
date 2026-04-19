using System;

class Program
{
    static void Main()
    {
        var solution = new Solution();
        int[] nums = { 2, 2, 11, 7 };
        int target = 9;
        int[] result = solution.TwoSum(nums, target);

        if (result != null)
        {
            Console.WriteLine($"[{result[0]}],[{result[1]}]");
            Console.WriteLine($"[{nums[result[0]]}], [{nums[result[1]]}]");
        }
        else
            Console.WriteLine("No solution found");
    }
}