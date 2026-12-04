using System.Collections.Generic;
using AdventOfCode.Lib;

namespace AdventOfCode.Year2026.Day03;

[PuzzleName("Foggy Forest")]
public class Solution : Solver
{
    public override object SolvePartOne(string[] input)
    {
        int count = 0;
        Dictionary<int, List<int>> yIndexToTreePositions = [];

        int width = input[0].Length;
        int height = input.Length;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (input[y][x] == '#')
                {
                    yIndexToTreePositions[y] = [.. yIndexToTreePositions.GetValueOrDefault(y) ?? [], x];
                }
            }
        }

        foreach (KeyValuePair<int, List<int>> keyValuePair in yIndexToTreePositions)
        {
            int y = keyValuePair.Key;
            List<int> treePositions = keyValuePair.Value;

            for (int x1 = 0; x1 < treePositions.Count; x1++)
            {
                int treePosOne = treePositions[x1];

                for (int x2 = x1 + 1; x2 < treePositions.Count; x2++)
                {
                    int treePosTwo = treePositions[x2];
                    int distance = treePosTwo - treePosOne;
                    int bottomYIndex = y + distance;
                    
                    if (bottomYIndex < height && input[bottomYIndex][treePosOne] == '#' && input[bottomYIndex][treePosTwo] == '#')
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    public override object SolvePartTwo(string[] input)
    {
        return "Not Solved Yet";
    }
}
