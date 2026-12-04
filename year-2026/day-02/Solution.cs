using System.Collections.Generic;
using AdventOfCode.Lib;

namespace AdventOfCode.Year2026.Day02;

[PuzzleName("Fulminating Farmland")]
public class Solution : Solver
{
    public override object SolvePartOne(string[] input)
    {
        int distance = 0;
        int[] rJumpDistances = [6, 1, 2, 3, 4, 5];
        Dictionary<char, int> waypointToIndex = new(){
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5},
        };
        char current = 'r';

        foreach (char waypoint in input[0])
        {
            int index = (waypointToIndex[waypoint] - waypointToIndex[current] + 6) % 6;
            distance += rJumpDistances[index];
            current = waypoint;
        }

        return distance;
    }

    public override object SolvePartTwo(string[] input)
    {
        Dictionary<char, int> waypointCounts = [];
        int distance = 0;

        Dictionary<char, int> waypointToIndex = new(){
            {'r', 0},
            {'o', 1},
            {'y', 2},
            {'g', 3},
            {'b', 4},
            {'v', 5},
        };
        char current = 'r';
        string what = "roygbv";

        foreach (char waypoint in input[0])
        {
            waypointCounts[waypoint] = waypointCounts.GetValueOrDefault(waypoint) + 1;
        }

        int jumps = 0;

        while (jumps < input[0].Length)
        {
            for (int i = 0; i < 6; i++)
            {
                int index = (waypointToIndex[current] - i + 6) % 6;
                char nextWaypoint = what[index];
                if (waypointCounts.GetValueOrDefault(nextWaypoint) > 0)
                {
                    distance += 6 - i;
                    waypointCounts[nextWaypoint]--;
                    current = nextWaypoint;
                    break;
                }
            }

            jumps++;
        }

        return distance;
    }
}
