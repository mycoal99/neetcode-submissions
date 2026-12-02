public class Solution {
    // I think the solution starts with two pointers. We're validating against max water.
    // maxWater = Math.Pow((Math.Min(leftHeight,rightHeight), 2);
    public int MaxArea(int[] heights) {
        int left = 0;
        int right = heights.Length - 1;
        int maxWater = 0;
        while (left < right)
        {
            maxWater = Math.Max(maxWater, Math.Min(heights[left], heights[right]) * (right - left));
            if (heights[left] > heights[right])
                --right;
            else
                ++left;
        }

        return maxWater;
    }
}
