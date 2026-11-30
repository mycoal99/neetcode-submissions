public class Solution {
    // .NET strings encode each "character" as UTF16, certain characters can exceed 2 bytes, but luckily we're restricted to the ASCII alphabet, which are always represented with 2 bytes.
    // Our "wire" format here is string so there's nothing really fancy we can do with the info above. We know each string length is at most 256 characters, so we can reserve 3 slots at the head of each word payload
    // Someting like "005hello005world" can work because we don't need to dynamically find the length of the string length header. Granted this padding is "wasted" space, but we can explore packing optimizations as a follow up. Use # as delimiter if we're space concerned
    public string Encode(IList<string> strs) {
        var builder = new StringBuilder();

        foreach (var str in strs) {
            builder.Append(str.Length);
            builder.Append("#");
            builder.Append(str);
        }

        return builder.ToString();
    }


    //"5#hello5#world"
    public List<string> Decode(string s) {
        var result = new List<string>();
        var span = s.AsSpan();
        int cursor = 0;

        // cursor must always be at the start of the word or the start of the length header, never on a #
        // size cursor is the total length of the header
        while (cursor < s.Length)
        {
            int sizeCursor = 0;
            while (s[cursor + sizeCursor] != '#')
            {
                sizeCursor += 1;
            }

            int.TryParse(span[cursor..(cursor + sizeCursor)], out var length);
            cursor += sizeCursor + 1;
            result.Add(s[cursor..(cursor + length)]);
            cursor += length;
        }

        return result;
   }
}
