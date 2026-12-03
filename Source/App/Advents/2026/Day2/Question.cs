using App.Common.Exceptions;
using App.Common.Input;
using App.Common.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Advents._2026.Day2
{
    /// <summary>
    /// https://adventofcode.com/2026/day/2
    /// </summary>
    public class Question : QuestionBase<int>
    {
        private const string Pattern = "roygbv";

        protected override int SolveSilver(string path)
        {
            var input = InputHelper.GetText(path);
            var distanceMap = BuildDistanceMap();
            var total = distanceMap[('r', input[0])]; // We have to move from the start (r).

            for (int i = 0; i < input.Length - 1; i++)
            {
                var current = input[i];
                var next = input[i + 1];

                total += distanceMap[(current, next)];
            }

            return total;
        }

        protected override int SolveGold(string path)
        {
            var input = InputHelper.GetText(path);
            var instructions = BuildOptimalInstructions(input);

            var distanceMap = BuildDistanceMap();
            var total = 0;
            for (int i = 0; i < instructions.Length - 1; i++)
            {
                var current = instructions[i];
                var next = instructions[i + 1];

                total += distanceMap[(current, next)];
            }

            return total;
        }

        private Dictionary<(char, char), int> BuildDistanceMap()
        {
            var distances = new Dictionary<(char, char), int>();
            var length = Pattern.Length;
            for (var i = 0; i < length; i++)
            {
                for (var j = 0; j < length; j++)
                {
                    var distance = (j - i + length) % length;
                    if (distance == 0)
                        distance = length;
                    distances[(Pattern[i], Pattern[j])] = distance;
                }
            }
            return distances;
        }

        private string BuildOptimalInstructions(string input)
        {
            var remaining = input.ToList();
            var instructions = "r";
            var current = 'r';

            for (var i = 0; i < input.Length; i++)
            {
                var destinations = GetDestinationsByLength(current);

                foreach (var destination in destinations)
                {
                    if (DoesDestinationExist(remaining, destination))
                    {
                        remaining.Remove(destination);
                        instructions += destination;
                        break;
                    }
                }
            }

            return instructions;
        }

        private bool DoesDestinationExist(List<char> destinations, char destination)
        {
            return destinations.Contains(destination);
        }

        private string GetDestinationsByLength(char start)
        {
            var reversed = string.Concat(Pattern.Reverse());
            var i = reversed.IndexOf(start);
            return reversed[i..] + reversed[..i];
        }
    }
}
