public class Solution {
    // Edge cases: empty? non-ASCII chars? different lengths?
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) {
            return false;
        }

        var charArray = new int[26];

        for (int i = 0; i < s.Length; ++i)
        {
            var sIndex = s[i] - 'a';
            var tIndex = t[i] - 'a';
            charArray[sIndex] += 1;
            charArray[tIndex] -= 1;
        }

        for (int i = 0; i < charArray.Length; ++i)
        {
            if (charArray[i] != 0)
                return false;
        }

        return true;
    }
}
