using App.Common.Abstractions;
using App.Common.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Advents._2026.Day3.Map
{
    internal class ForestMapFactory : IFactory<ForestMap, string[]>
    {
        public ForestMap Create(string[] input)
        {
            var height = input.Length;
            var width = input[0].Length;
            var map = new Tile[width, height];
            var treePositions = new List<Vector2Int>();

            for (var x = 0; x < width; x++)
            {
                for (var y = 0; y < height; y++)
                {
                    var tile = ToTile(input[x][y]);
                    map[x, y] = tile;

                    if (tile == Tile.Tree)
                    {
                        treePositions.Add(new Vector2Int(x, y));
                    }
                }
            }

            return new ForestMap(
                map, 
                treePositions.ToArray()
            );
        }

        private Tile ToTile(char chr)
        {
            switch (chr)
            {
                case '.':
                    return Tile.Ground;
                case '#':
                    return Tile.Tree;
                default:
                    throw new NotImplementedException();
            }
        }
    }
}
