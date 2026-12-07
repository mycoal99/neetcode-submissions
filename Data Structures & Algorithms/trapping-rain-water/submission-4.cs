public class Solution {
    public int Trap(int[] height) {
        if (height == default || height.Length == 0)
            return 0;
        int left = 0;
        int right = height.Length - 1;
        int maxLeft = 0;
        int maxRight = 0;
        int water = 0;

        while (left < right)
        {
            if (height[left] < height[right])
            {
                maxLeft = Math.Max(maxLeft, height[left]);
                water += maxLeft - height[left];
                ++left;
            }
            else
            {
                maxRight = Math.Max(maxRight, height[right]);
                water += maxRight - height[right];
                --right;
            }
        }

        return water;
        
        // var fromLeftMax = new int[height.Length];
        // var leftMax = height[0];
        // var fromRightMax = new int[height.Length];
        // var rightMax = height[^1];

        // for (int i = 1; i < height.Length; ++i)
        // {
        //     fromLeftMax[i] = Math.Max(leftMax, fromLeftMax[i-1]);
        //     leftMax = Math.Max(leftMax, height[i]);

        //     fromRightMax[^(i + 1)] = Math.Max(rightMax, fromRightMax[^i]);
        //     rightMax = Math.Max(rightMax, height[^(i+1)]);            
        // }

        // int water = 0;
        // for (int i = 1; i < height.Length - 1; ++i)
        // {
        //     water += Math.Max(Math.Min(fromRightMax[i], fromLeftMax[i]) - height[i], 0);
        // }

        // return water;
    }
}
