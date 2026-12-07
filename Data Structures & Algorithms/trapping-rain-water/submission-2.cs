public class Solution {
    public int Trap(int[] height) {
        if (height == default || height.Length == 0)
            return 0;
        
        var fromLeftMax = new int[height.Length];
        var leftMax = height[0];
        
        for (int i = 1; i < height.Length; ++i)
        {
            fromLeftMax[i] = Math.Max(leftMax, fromLeftMax[i-1]);
            leftMax = Math.Max(leftMax, height[i]);
        }

        var fromRightMax = new int[height.Length];
        var rightMax = height[^1];

        for (int i = 1; i < height.Length; ++i)
        {
            fromRightMax[^(i + 1)] = Math.Max(rightMax, fromRightMax[^i]);
            rightMax = Math.Max(rightMax, height[^(i+1)]);
        }
        int water = 0;
        for (int i = 1; i < height.Length - 1; ++i)
        {
            water += Math.Max(Math.Min(fromRightMax[i], fromLeftMax[i]) - height[i], 0);
        }

        return water;
    }
}
