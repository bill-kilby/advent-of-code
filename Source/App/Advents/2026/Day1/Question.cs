using App.Common.Exceptions;
using App.Common.Input;
using App.Common.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Advents._2026.Day1
{
    /// <summary>
    /// https://adventofcode.com/2026/day/1
    /// </summary>
    public class Question : QuestionBase<int>
    {
        protected override int SolveSilver(string path)
        {
            var input = InputHelper.GetLines(path);
            var count = GetNumberCounts(input);

            var maxMin = Comparer<int>.Create((x, y) => y.CompareTo(x));
            var sortedQueue = ToSortedQueue(count, maxMin);
            return sortedQueue.Dequeue() 
                * sortedQueue.Dequeue() 
                * sortedQueue.Dequeue();
        }

        protected override int SolveGold(string path)
        {
            var input = InputHelper.GetLines(path);
            var count = GetNumberCounts(input);

            var maxMin = Comparer<int>.Create((x, y) => x.CompareTo(y));
            var sortedQueue = ToSortedQueue(count, maxMin);
            return sortedQueue.Dequeue()
                * sortedQueue.Dequeue()
                * sortedQueue.Dequeue();
        }

        private Dictionary<int, int> GetNumberCounts(string[] input)
        {
            var numberCounts = new Dictionary<int, int>();

            foreach (var line in input)
            {
                var value = int.Parse(line.Trim());

                if (numberCounts.ContainsKey(value))
                {
                    numberCounts[value]++;
                }
                else
                {
                    numberCounts.Add(value, 1);
                }
            }

            return numberCounts;
        }

        private PriorityQueue<int, int> ToSortedQueue(Dictionary<int, int> dict, IComparer<int> comparer)
        {
            var queue = new PriorityQueue<int, int>(comparer);

            foreach(var kvp in dict)
            {
                queue.Enqueue(kvp.Key, kvp.Value);
            }

            return queue;
        }
    }
}
