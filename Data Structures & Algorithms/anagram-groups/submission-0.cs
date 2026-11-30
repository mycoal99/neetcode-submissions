public class Solution {
    // Edge cases: empty strings exist and will be grouped by themselves
    // We're given all lower-case and ASCII English chars
    // Comparison is fairly easy with a set or even an array O(n), doing all comparisons can be expensive O(N!)
    // Hash every string to a unique value that takes into account value without factoring in order
    // Use Dictionary for constant-time lookup/append
    // Sort every string for NLogN + O(1)
    public List<List<string>> GroupAnagrams(string[] strs) {
        // 'dict' is our untransformed sol'
        // Need to generate freq maps for each string, then convert freq maps to string to use as key
        // Append to value on match
        var dict = new Dictionary<string, List<string>>();
        for (int i = 0; i < strs.Length; ++i) {
            var freq = new char[26];
            foreach (var j in strs[i]) {
                freq[j - 'a']++;
            }

            var keyString = new String(freq);
            
            if (dict.ContainsKey(keyString))
            {
                dict[keyString].Add(strs[i]);
            }
            else
            {
                dict[keyString] = new List<string>() { strs[i] };
            }
        }

        return dict.Values.ToList();
    }
}
