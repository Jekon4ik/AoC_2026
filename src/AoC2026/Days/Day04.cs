using AoC2026.Core;
using System.Xml;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AoC2026.Days;

// https://adventofcode.com/2026/day/4
public class Day04 : Solution
{
    public bool IsMatching(char i, char j)
    {
        if (i == '?' || j == '?') return true;
        else return i == j;
    }
    public int CountInstructions(string barcode)
    {
        var barcodeLenght = barcode.Length;
        var unique = barcode.Distinct();
        var isQuestionMarkPresent = false;
        var uniqueCount = 0;

        foreach (char c in unique)
            if (c == '?')
                isQuestionMarkPresent = true;
          
        if (isQuestionMarkPresent)
            uniqueCount = unique.Count() - 1;
        else
            uniqueCount = unique.Count();
        if (uniqueCount == 0) return 1;

        var sample = barcode.Take(uniqueCount).ToArray();

        var sampleLenght = uniqueCount;
        var search = true;
        bool flag;
        do
        {
            flag = false;
            for (int i = 0; i < barcodeLenght; i += sample.Length)
            {
                for(int j = 0; j < sample.Length; j++)
                {
                    if (i + j > barcodeLenght - 1) break;
                    if (sample[j] == '?') sample[j] = barcode[i + j];
                    if (!IsMatching(sample[j], barcode[i + j]))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            if(!flag)
                search = false;
            else
            {
                sampleLenght++;
                sample = barcode.Take(sampleLenght).ToArray();
            }

        } while (search);

        return sample.Length;
    }
    public override object? Part1(string input)
    {
        var barcodes = Extensions.Lines(input);
        int result = 0;
        foreach (var barcode in barcodes)
        {
            result += CountInstructions(barcode);
        }
        return result;
    }

    public override object? Part2(string input)
    {
        var barcodes = Extensions.Lines(input);
        var longBarcode = string.Concat(barcodes);
        return CountInstructions(longBarcode);
    }
}
