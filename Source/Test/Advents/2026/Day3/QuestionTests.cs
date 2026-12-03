using App.Advents._2026.Day3;
using App.Common.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Common;

namespace Test.Advents._2026.Day3
{
    internal class QuestionTests : IQuestionTests<int>
    {
        [TestCase("2026/Day3/input.txt", 392, 1976)]
        [TestCase("2026/Day3/edge1.txt", 30, 50)]
        [TestCase("2026/Day3/edge2.txt", 5, 6)]
        [TestCase("2026/Day3/edge3.txt", 1, 5)]
        [TestCase("2026/Day3/edge4.txt", 1, 1)]
        [TestCase("2026/Day3/edge5.txt", 0, 1)]
        [TestCase("2026/Day3/edge6.txt", 91, 196)]
        [TestCase("2026/Day3/edge7.txt", 5, 6)]
        [TestCase("2026/Day3/edge8.txt", 0, 6)]
        public void SolvingQuestion_ReturnsCorrectResult(string path, int silverAnswer, int goldAnswer)
        {
            // Assemble
            var question = new Question();

            // Act
            var answer = question.Solve(path);

            // Assert
            Assert.That(answer.Silver, Is.EqualTo(silverAnswer));
            Assert.That(answer.Gold, Is.EqualTo(goldAnswer));
        }
    }
}
