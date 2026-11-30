public class Solution {
    // Edge cases: empty, overflow
    public int[] TwoSum(int[] nums, int target) {
        var dict = new Dictionary<int, int>();
        var result = new int[2];

        for (int i = 0; i < nums.Length; ++i) {
            if (dict.ContainsKey(target - nums[i])) {
                return [dict[target-nums[i]], i];
            }
            else {
                dict[nums[i]] = i;
            }
        }

        return null;
    }
}
