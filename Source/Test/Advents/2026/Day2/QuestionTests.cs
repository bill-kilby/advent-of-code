using App.Advents._2026.Day2;
using App.Common.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Common;

namespace Test.Advents._2026.Day2
{
    internal class QuestionTests : IQuestionTests<int>
    {
        [TestCase("2026/Day2/input.txt", 3769, 6175)]
        [TestCase("2026/Day2/edge1.txt", 11, 31)]
        [TestCase("2026/Day2/edge2.txt", 30, 31)]
        [TestCase("2026/Day2/edge3.txt", 35, 35)]
        [TestCase("2026/Day2/edge4.txt", 16, 32)]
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
