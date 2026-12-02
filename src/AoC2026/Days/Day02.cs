using AoC2026.Core;
using System.Collections;
using System.Net.WebSockets;
using System.Text;

namespace AoC2026.Days;

// https://adventofcode.com/2026/day/2
public class Day02 : Solution
{

    public char[] board = { 'r', 'o', 'y', 'g', 'b', 'v' };

    public int GetStepsToNextColor(char current, char next)
    {
        var currentIndex = board.IndexOf(current);
        int counter = 1;
        for (var i = currentIndex+1; i< board.Length + currentIndex; i++)
        {
            char temp = board[i % board.Length];
            if (temp == next)
                break;
            counter++;
        }

        return counter;
    }

    public string Rearrange(string text)
    {
        var groupped = text.GroupBy(x => x)
           .Select(g => new { Value = g.Key, Count = g.Count() })
           .ToList();

        string rearranged = "";
        for (int i = 6; i >=1 ; i--)
        {
            var current = board[i % board.Length];
            var currentCount = 0;
            var founded = groupped.FirstOrDefault(x => x.Value == current);
            if (founded == null)
                continue;
            currentCount = founded.Count;
            string intend = new String(current, currentCount);
            rearranged += intend;
        }

        return rearranged;
    }

    public int GetResult(string input)
    {
        char currentColor = 'r';
        int result = 0;
        for (int i = 0; i < input.Length; i++)
        {
            result += GetStepsToNextColor(currentColor, input[i]);
            currentColor = input[i];
        }
        return result;
    }
    public override object? Part1(string input)
    {
        return GetResult(input);
    }

    public override object? Part2(string input)
    {  
        return GetResult(Rearrange(input));
    }
}

