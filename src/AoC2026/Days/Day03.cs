using AoC2026.Core;

namespace AoC2026.Days;

// https://adventofcode.com/2026/day/3
public class Day03 : Solution
{
    public static char tree = '#';
    public int FindSquares(int startRow, int startCol, char[,] grid)
    {
        int res = 0;
        for(int col = startCol+1 ; col < grid.GetLength(1); col++)
        {
            if (grid[startRow, col] == tree)
            {
                int possibleRowPosition = col - startCol + startRow;
                if (possibleRowPosition < 0 || possibleRowPosition >= grid.GetLength(0)) continue;
                if (grid[possibleRowPosition, startCol] == tree && grid[possibleRowPosition, col] == tree) res++;
            }
        }
        return res;
    }

    public int FindRhombuses(int startRow, int startCol, char[,] grid)
    {
        int res = 0;
        for (int col = startCol + 1; col < grid.GetLength(1); col++)
        {
            for(int row = startRow;  row < grid.GetLength(0); row++)
            {
                if (grid[row, col] == tree)
                {
                    int rowDifference = row - startRow;
                    int colDiffrence = col - startCol;
                    if (startCol - rowDifference < 0 || col - rowDifference < 0) continue;
                    if (startRow + colDiffrence >= grid.GetLength(0) || row + colDiffrence >= grid.GetLength(0)) continue;
                    if (grid[startRow + colDiffrence, startCol - rowDifference] == tree
                       && grid[row + colDiffrence, col - rowDifference] == tree)
                        res++;
                }
            }        
        }
        return res;
    }

    public int GetResult(string input, int part)
    {
        var grid = Extensions.Grid(input);

        int result = 0;
        for (int k = 0; k < grid.GetLength(0); k++)
        {
            for (int l = 0; l < grid.GetLength(1); l++)
            {
                if (grid[k, l] == tree)
                {
                    if (part == 1) result += FindSquares(k, l, grid);
                    if (part == 2) result += FindRhombuses(k, l, grid);
                }
            }
        }
        return result;
    }
    public override object? Part1(string input)
    {
        return GetResult(input, 1);
    }

    public override object? Part2(string input)
    {
        return GetResult(input, 2);
    }
}
