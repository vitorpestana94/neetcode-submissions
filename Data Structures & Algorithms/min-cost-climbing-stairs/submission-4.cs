public class Solution {
     public int MinCostClimbingStairs(int[] cost)
{
    int first = cost[0];
    int second = cost[1];

    for (int i = 2; i < cost.Length; i++)
    {
        int current = cost[i] + Math.Min(first, second);
        first = second;
        second = current;
    }

    return Math.Min(first, second);
}
}
