using App.Common.Math;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Advents._2026.Day3.Map
{
    internal class ForestMap
    {
        private Tile[,] _map;

        internal int Width { get; init; }
        internal int Height { get; init; }
        internal Vector2Int[] TreePositions { get; init; }

        internal ForestMap(Tile[,] map, Vector2Int[] treePositions)
        {
            _map = map;

            Width = map.GetLength(1);
            Height = map.GetLength(0);

            TreePositions = treePositions;
        }

        internal bool IsTreeAt(int x, int y)
        {
            if (x < 0 || y < 0) return false;
            if (x >= Width || y >= Height) return false;

            return _map[x, y] == Tile.Tree;
        }
    }

    internal enum Tile
    {
        Ground,
        Tree
    }
}
