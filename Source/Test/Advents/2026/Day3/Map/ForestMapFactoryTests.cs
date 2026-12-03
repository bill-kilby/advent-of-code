using App.Advents._2026.Day3.Map;
using App.Common.Math;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Advents._2026.Day3.Map
{
    internal class ForestMapFactoryTests
    {
        [Test]
        public void Create_BuildsInternalMap_FromInput()
        {
            // Assemble
            var factory = new ForestMapFactory();
            var input = new string[] 
            {
                "#...#",
                ".....",
                ".....",
                ".....",
                "#...#",
            };

            // Act
            var result = factory.Create(input);

            // Assert
            Assert.That(result.IsTreeAt(0, 0), Is.True);
            Assert.That(result.IsTreeAt(4, 0), Is.True);
            Assert.That(result.IsTreeAt(0, 4), Is.True);
            Assert.That(result.IsTreeAt(4, 4), Is.True);

            Assert.That(result.IsTreeAt(2, 2), Is.False);
            Assert.That(result.IsTreeAt(3, 3), Is.False);
        }

        [Test]
        public void Create_BuildsTreeList_FromInput()
        {
            // Assemble
            var factory = new ForestMapFactory();
            var input = new string[]
            {
                "#...#",
                ".....",
                ".....",
                ".....",
                "#...#",
            };

            // Act
            var result = factory.Create(input);

            // Assert
            Assert.That(result.TreePositions.Length, Is.EqualTo(4));

            Assert.That(result.TreePositions[0], Is.EqualTo(new Vector2Int(0, 0)));
            Assert.That(result.TreePositions[1], Is.EqualTo(new Vector2Int(0, 4)));
            Assert.That(result.TreePositions[2], Is.EqualTo(new Vector2Int(4, 0)));
            Assert.That(result.TreePositions[3], Is.EqualTo(new Vector2Int(4, 4)));
        }
    }
}
