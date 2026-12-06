public class Solution {
    // waterAtIndex = Math.Min(highestLeft, highestRight);
    // Going from r->l l->r, we can track the highest height seen from each side
    // To save space, we can always progress two pointers at the same time, then
    // progress the right pointer once we stop upon a height where it's >= the highest
    // left height seen.
    public int Trap(int[] height) {
        int highestRight = 0;
        int highestLeft = 0;
        int left = 0;
        int right = height.Length - 1;
        int water = 0;

        while (left < right)
        {
            if (height[left] < height[right])
            {
                highestLeft = Math.Max(highestLeft, height[left]);
                water += highestLeft - height[left];
                ++left;
            }
            else
            {
                highestRight = Math.Max(highestRight, height[right]);
                water += highestRight - height[right];
                --right;
            }
        }

        return water;
    }
}
