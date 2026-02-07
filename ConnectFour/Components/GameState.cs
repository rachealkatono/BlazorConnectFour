namespace ConnectFour.Components;

public class GameState
{
    public enum WinState
    {
        NoWinner,
        Player1_Wins,
        Player2_Wins,
        Tie
    }

    private readonly int[] board = new int[42];
    private int currentTurn = 0;

    public int PlayerTurn => currentTurn % 2 == 0 ? 1 : 2;
    public int CurrentTurn => currentTurn;

    public void ResetBoard()
    {
        Array.Clear(board, 0, board.Length);
        currentTurn = 0;
    }

    public int PlayPiece(byte column)
    {
        if (column > 6)
            throw new ArgumentException("Invalid column.");

        for (int row = 5; row >= 0; row--)
        {
            int index = row * 7 + column;
            if (board[index] == 0)
            {
                board[index] = PlayerTurn;
                currentTurn++;
                return row;
            }
        }

        throw new ArgumentException("That column is full.");
    }

    public WinState CheckForWin()
    {
        // Horizontal, vertical, diagonal checks
        int[,] directions = { { 1, 0 }, { 0, 1 }, { 1, 1 }, { 1, -1 } };

        for (int r = 0; r < 6; r++)
            for (int c = 0; c < 7; c++)
            {
                int player = board[r * 7 + c];
                if (player == 0) continue;

                for (int dir = 0; dir < directions.GetLength(0); dir++)
                {
                    int count = 1;
                    for (int i = 1; i < 4; i++)
                    {
                        int nr = r + directions[dir, 1] * i;
                        int nc = c + directions[dir, 0] * i;
                        if (nr < 0 || nr >= 6 || nc < 0 || nc >= 7)
                            break;

                        if (board[nr * 7 + nc] == player)
                            count++;
                    }

                    if (count == 4)
                        return player == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
                }
            }

        return currentTurn == 42 ? WinState.Tie : WinState.NoWinner;
    }
}
