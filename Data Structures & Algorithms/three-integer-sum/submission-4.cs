public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        Array.Sort(nums);
        var result = new List<List<int>>();

        for (int i = 0; i < nums.Length - 2; ++i)
        {
            var target = nums[i];

            if (target > 0)
                break;
            if (i > 0 && nums[i] == nums[i-1])
                continue;

            int left = i + 1;
            int right = nums.Length - 1;

            while (left < right)
            {
                var sum = nums[left] + nums[right] + target;

                if (sum == 0)
                {
                    result.Add(new() { target, nums[left], nums[right]});
                    ++left;
                    --right;
                    while (left < right && nums[left] == nums[left-1])
                        ++left;
                    while (left < right && nums[right] == nums[right+1])
                        --right;                       
                }
                else if (sum < 0)
                {
                    ++left;
                }
                else
                {
                    --right;
                }
            }
        }

        return result;
    }
}
