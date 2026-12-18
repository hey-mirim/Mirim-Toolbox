using System.Collections.Generic;
using Mirim.Toolbox.Core;
using NUnit.Framework;

namespace Mirim.Toolbox.Tests.Editor
{
    public class ToolboxUtilsTests
    {
        [TestCase(0f, 0f)]
        [TestCase(1f, 1f)]
        [TestCase(0.5f, 0.875f)]
        public void EaseOutCubic(float p_time, float p_expected)
        {
            Assert.AreEqual(p_expected, ToolboxUtils.EaseOutCubic(p_time), 0.0001f);
        }

        [Test]
        public void Shuffle_KeepsAllElements()
        {
            var l_list = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            l_list.Shuffle();

            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }, l_list);
        }

        [Test]
        public void Shuffle_EmptyAndSingle_DoNotThrow()
        {
            Assert.DoesNotThrow(() => new List<int>().Shuffle());
            Assert.DoesNotThrow(() => new List<int> { 1 }.Shuffle());
        }

        [TestCase(100, 0)]
        [TestCase(50, 1)]
        [TestCase(30, 3)]
        [TestCase(0, 4)]
        public void GetPlacementByPoints_ReturnsZeroBasedPlacement(int p_playerPoints, int p_expected)
        {
            Assert.AreEqual(p_expected, ToolboxUtils.GetPlacementByPoints(new[] { 100, 50, 50, 30 }, p_playerPoints));
        }

        [TestCase("dev@studio.com", true)]
        [TestCase("a.b+c@sub.domain.io", true)]
        [TestCase("no-at.com", false)]
        [TestCase("spaces in@mail.com", false)]
        [TestCase("missing@tld", false)]
        [TestCase("", false)]
        [TestCase(null, false)]
        public void IsValidEmail(string p_email, bool p_expected)
        {
            Assert.AreEqual(p_expected, ToolboxUtils.IsValidEmail(p_email));
        }
    }
}
