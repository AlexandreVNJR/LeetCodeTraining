public class Solution
{
    public int[] TwoSum(int[] nums, int target)
    {
        var hash = new Dictionary<int, int>();
        for (int idx = 0; idx < nums.Length; idx++)
        {
            /*
             Neste complemento iremos pegar o target (numero resultado da soma) 
             e reduzir pelo numero da nums na posição do idx
            ex int[] nums = { 2, 2, 11, 7 }; int target = 9; o complement seria 7
            */
            int complement = target - nums[idx];

            // se o complemento , no caso 7 conter no hash ele irá retornar uma lista com o a posição
            // do complemento e a posição valor que completa o hash para dar o targe
            if (hash.ContainsKey(complement))
            {
                return new int[] { hash[complement], idx };
            }
            //Caso não esteja no hash ele adiciona
            hash[nums[idx]] = idx;
        }
        return null;
    }
}