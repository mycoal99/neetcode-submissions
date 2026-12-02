public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        // 1 0 2
        Array.Sort(nums);
        var result = new List<List<int>>();
        for (int i = 0; i < nums.Length - 2; ++i)
        {
            if (nums[i] > 0)
                break; 
            if (i > 0 && nums[i] == nums[i-1])
                continue;

            var target = -1 * nums[i];
            int left = i + 1;
            int right = nums.Length - 1;                

            while (left < right)
            {
                var sum = nums[left] + nums[right] + nums[i];
                if (sum < 0)
                    ++left;
                else if (sum > 0)
                    --right;
                else
                {
                    result.Add(new() { nums[i], nums[left], nums[right]});
                    ++left;
                    --right;
                    while (left < right && nums[left] == nums[left - 1]) {
                        left++;
                    }
                }
            }
        }
        // -4 -1 -1 0 1 2
        return result;
    }
}
