public class Solution {
    // What I did was use a dictionary + NlogN sort. To get it to O(n), we'll need to use bucket sort. Bucket sort works by using an int array as the frequency map and count each frequency in a dict first
    public int[] TopKFrequent(int[] nums, int k) {
        var dict = new Dictionary<int, int>();
        var freq = new List<int>[nums.Length + 1];

        for (int i = 0; i < nums.Length; ++i) {
            dict[nums[i]] = dict.GetValueOrDefault(nums[i]) + 1;
        }

        // Each list index acts as a frequency while the value at the index contains a list of numbers with that frequency
        foreach (var (key, value) in dict) {
            if (freq[value] == default)
                freq[value] = new List<int>() { key };
            else {
                freq[value].Add(key);
            }
        }
        // { [1,2,3], default, [4]}
        var result = new int[k];
        var resultCount = 0;

        for (int i = 0; i < freq.Length; ++i) {
            if (freq[^(i + 1)] == default)
                continue;            
            foreach (var j in freq[^(i + 1)]) {
                if (resultCount < k) {
                    result[resultCount] = j;
                    resultCount += 1;
                }
                else {
                    return result;
                }
            }
        }

        return result;
    }
}
