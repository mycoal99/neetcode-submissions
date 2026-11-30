public class Solution {
    // .NET strings encode each "character" as UTF16, certain characters can exceed 2 bytes, but luckily we're restricted to the ASCII alphabet, which are always represented with 2 bytes.
    // Our "wire" format here is string so there's nothing really fancy we can do with the info above. We know each string length is at most 256 characters, so we can reserve 3 slots at the head of each word payload
    // Someting like "005hello005world" can work because we don't need to dynamically find the length of the string length header. Granted this padding is "wasted" space, but we can explore packing optimizations as a follow up.
    public string Encode(IList<string> strs) {
        var builder = new StringBuilder();

        foreach (var str in strs) {
            var count = str.Length;
            if (count > 99)
            {
                builder.Append(count);
            }
            else if (count > 9) 
            {
                builder.Append($"0{count}");
            }
            else 
            {
                builder.Append($"00{count}");
            }
            
            builder.Append(str);
        }

        return builder.ToString();
    }


    // Based on our encoding above, we need to read 3 values to find the string size then add that string to our result list. We should try out best to avoid unnecessary allocations.
    //"005hello005world"
    public List<string> Decode(string s) {
        var result = new List<string>();
        var span = s.AsSpan();
        int cursor = 0;

        while (cursor < s.Length)
        {
            int.TryParse(span[cursor..(cursor + 3)], out var length);
            cursor += 3;
            result.Add(s[cursor..(cursor + length)]);
            cursor += length;
        }

        return result;
   }
}
