using App.Advents._2026.Day1;
using App.Common.Question;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Common;

namespace Test.Advents._2026.Day1
{
    internal class QuestionTests : IQuestionTests<int>
    {
        [TestCase("2026/Day1/input.txt", 125968030, 40129375)]
        [TestCase("2026/Day1/edge1.txt", 186276, 193050)]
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
