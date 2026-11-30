public class Solution {
    // Edge cases: empty, overflow
    // Empty is not an issue in this problem because of the constraints
    // Overflow could be an issue for a really large negative and large positive
    public int[] TwoSum(int[] nums, int target) {
        var dict = new Dictionary<int, int>();
        var result = new int[2];

        for (int i = 0; i < nums.Length; ++i) {
            if (dict.ContainsKey(checked(target - nums[i]))) {
                return [dict[target-nums[i]], i];
            }
            else {
                dict[nums[i]] = i;
            }
        }

        return null;
    }
}
