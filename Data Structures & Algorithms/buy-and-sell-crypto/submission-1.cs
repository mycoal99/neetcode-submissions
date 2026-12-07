public class Solution {
    // We could go N! if we literally calculate every valid combination where buy < sell
    // We're looking for the max prices[i] - prices[j] where i > j, so this may mean
    // minimizing losses as well, but problem gives us a cop out where we can just return 0.
    // If we go negative, we might as well go 0. We could iterate the array with two pointers
    // and move the right until we max profit, or we hit <= 0, in which case we might as well
    // start from the right again.
    public int MaxProfit(int[] prices) {
        if (prices == default || prices.Length == 0)
            return 0;

        int buy = 0;
        int maxProfit = 0;

        for (int i = 0; i < prices.Length; ++i)
        {
            int profit = prices[i] - prices[buy];
            
            if (profit <= 0)
            {
                buy = i;
            }
            else
            {
                maxProfit = Math.Max(maxProfit, profit);
            }
        }

        return maxProfit;
    }
}
