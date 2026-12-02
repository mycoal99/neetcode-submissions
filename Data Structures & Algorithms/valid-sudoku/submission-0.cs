public class Solution {
    // We can map the seen numbers to each collection
    // 1 2 3
    // 3 2 1
    // 2 3 1
    /*
        Row
        1 2 3
        Col
        1
            2
                3
        Box
        1 2 3
    */
    // Another option would be to flatten the seen collections or if we're super memory-constrained, we can look into bitmasks
    // We're given matrix size and value constraints, so there are not any obvious edge cases at the moment.
    public bool IsValidSudoku(char[][] board) {
        bool[,] rows = new bool[board.Length,board[0].Length];
        bool[,] cols = new bool[board.Length,board[0].Length];
        bool[,] box = new bool[board.Length,board[0].Length];

        for (int i = 0; i < board.Length; ++i)
        {
            for (int j = 0; j < board[0].Length; ++j)
            {
                if (board[i][j] == '.')
                    continue;
                
                var boardVal = board[i][j] - '1';
                int boxIndex = (i / 3) * 3 + (j / 3);

                if (rows[i,boardVal] == true || cols[j,boardVal] == true || box[boxIndex,boardVal])
                {
                    return false;
                }
                else
                {
                    rows[i,boardVal] = true;
                    cols[j,boardVal] = true; 
                    box[boxIndex,boardVal] = true;
                }
            }
        }

        return true;
        // Row: use [i][value at index]
        // Col: use [value at index][j]
        // Box: [8][8] -> [6+X][6+Y]
        // 
    }
}
