using App.Advents._2026.Day3.Map;
using App.Common.Exceptions;
using App.Common.Input;
using App.Common.Math;
using App.Common.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Advents._2026.Day3
{
    /// <summary>
    /// https://adventofcode.com/2026/day/3
    /// </summary>
    public class Question : QuestionBase<int>
    {
        private ForestMapFactory _mapFactory = new();

        protected override int SolveSilver(string path)
        {
            var input = InputHelper.GetLines(path);
            var map = _mapFactory.Create(input);

            var squareCount = 0;
            for (var x = 0; x < map.Width; x++)
            {
                for (var y = 0; y < map.Height; y++)
                {
                    squareCount += GetCardinalSquareCountAt(map, x, y);
                }
            }

            return squareCount;
        }

        protected override int SolveGold(string path)
        {
            var input = InputHelper.GetLines(path);
            var map = _mapFactory.Create(input);

            var squares = new HashSet<Square>();
            for (var x = 0; x < map.Width; x++)
            {
                for (var y = 0; y < map.Height; y++)
                {
                    var squaresAt = GetRotatedSquaresAt(map, x, y);
                    foreach(var square in squaresAt)
                    {
                        squares.Add(square);
                    }
                }
            }

            return squares.Count;
        }

        private int GetCardinalSquareCountAt(ForestMap map, int x, int y)
        {
            if (!map.IsTreeAt(x, y)) return 0;
            var squareCount = 0;

            // Scan right
            for(var xScan = x + 1; xScan < map.Width; xScan++)
            {
                if (!map.IsTreeAt(xScan, y)) continue;

                var difference = xScan - x;

                // Scan down from both for square.
                var bottomLeft = map.IsTreeAt(x, y + difference);
                var bottomRight = map.IsTreeAt(xScan, y + difference);
                if (bottomLeft && bottomRight)
                {
                    squareCount++;
                }
            }

            // If here, no square found.
            return squareCount;
        }

        private Square[] GetRotatedSquaresAt(ForestMap map, int x, int y)
        {
            if (!map.IsTreeAt(x, y)) return Array.Empty<Square>();
            var squares = new List<Square>();

            // Scan every other tree.
            foreach (var tree in map.TreePositions)
            {
                if (tree == new Vector2Int(x, y)) continue;

                var dx = tree.X - x;
                var dy = tree.Y - y;

                // Check offsets clockwise.
                if (map.IsTreeAt(x + dy, y - dx)
                    && map.IsTreeAt(tree.X + dy, tree.Y - dx))
                {
                    squares.Add(new Square()
                    {
                        CornerOne = tree,
                        CornerTwo = new Vector2Int(x, y),
                        CornerThree = new Vector2Int(x + dy, y - dx),
                        CornerFour = new Vector2Int(tree.X + dy, tree.Y - dx)
                    });
                }

                // Check offsets anti clockwise.
                if (map.IsTreeAt(x - dy, y + dx)
                    && map.IsTreeAt(tree.X - dy, tree.Y + dx))
                {
                    squares.Add(new Square()
                    {
                        CornerOne = tree,
                        CornerTwo = new Vector2Int(x, y),
                        CornerThree = new Vector2Int(x - dy, y + dx),
                        CornerFour = new Vector2Int(tree.X - dy, tree.Y + dx)
                    });
                }
            }

            return squares.ToArray();
        }
    }
}
