public class Solution {
    // Proposed: Our best-case is O(n) and it's also the requirement. No sorting is allowed.
    // Probably not a sliding window/two-pointer problem. Potentially a pass to hash then a hash
    // to iterate through all of the starts
    public int LongestConsecutive(int[] nums) {
        var dict = new HashSet<int>();
    
        foreach (var (index, item) in nums.Index())
        {
            dict.Add(item);
        }

        var longestCount = 0;

        foreach (var item in dict) 
        {
            if (!dict.Contains(item - 1))
            {
                var count = 1;
                var startingPoint = item;
                while (dict.Contains(startingPoint + 1))
                {
                    startingPoint += 1;
                    count += 1;
                }

                longestCount = Math.Max(longestCount, count);
            }
        }

        return longestCount;
    }
}
