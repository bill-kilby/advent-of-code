using App.Common.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Advents._2026.Day3
{
    // This is not the best class ever but I'm running out of time and need to quickly store these values.
    internal class Square
    {
        public Vector2Int CornerOne { get; init; }
        public Vector2Int CornerTwo { get; init; }
        public Vector2Int CornerThree { get; init; }
        public Vector2Int CornerFour { get; init; }

        public override int GetHashCode()
        {
            return CornerOne.GetHashCode()
                ^ CornerTwo.GetHashCode()
                ^ CornerThree.GetHashCode()
                ^ CornerFour.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Square other) return false;

            var a = new HashSet<Vector2Int> { CornerOne, CornerTwo, CornerThree, CornerFour };
            var b = new HashSet<Vector2Int> { other.CornerOne, other.CornerTwo, other.CornerThree, other.CornerFour };

            return a.SetEquals(b);
        }
    }
}
