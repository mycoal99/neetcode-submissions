public class Solution {
    // Initial sol': we could track the seen numbers per row/col/box in a HashSet with an array index corresponding to each row/col/box. We'd do a single pass and when we see a number, can perform a check in each category's set for conflict and return false if seen, else we add it to the set. Run: O(n^2) Space O(n^2)
    // Optimized: We can never get better than n^2 because every value needs to be seen exactly once, but we can use less space with far fewer heap allocations. I would keep a separate array for each category for readability and have an int[9] per array.
    public bool IsValidSudoku(char[][] board) {
        int[] row = new int[9];
        int[] col = new int[9];
        int[] box = new int[9];

        for (int r = 0; r < 9; ++r)
        {
            for (int c = 0; c < 9; ++c)
            {
                // Skip for empty
                if (board[r][c] == '.')
                    continue;
                
                // Check the value bitmask against our int array state
                var val = board[r][c] - '1';
                var mask = 1 << val;
                var b = ((r / 3) * 3) + (c / 3);

                if ((row[r] & mask) != 0 ||
                    (col[c] & mask) != 0 || 
                    (box[b] & mask) != 0)
                    return false;
                
                row[r] |= mask;
                col[c] |= mask;
                box[b] |= mask;
            }
        }

        return true;
    }
}
