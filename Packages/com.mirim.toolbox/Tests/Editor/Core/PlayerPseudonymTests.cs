using System.Text.RegularExpressions;
using Mirim.Toolbox.Core;
using NUnit.Framework;

namespace Mirim.Toolbox.Tests.Editor
{
    public class PlayerPseudonymTests
    {
        private static readonly int[] k_blockedNumbers = { 14, 18, 69, 88 };

        [Test]
        public void FromPlayerId_SameId_ReturnsSameName()
        {
            Assert.AreEqual(PlayerPseudonym.FromPlayerId("player-123"), PlayerPseudonym.FromPlayerId("player-123"));
        }

        [TestCase(null)]
        [TestCase("")]
        public void FromPlayerId_EmptyId_ReturnsFallback(string p_playerId)
        {
            Assert.AreEqual("Player", PlayerPseudonym.FromPlayerId(p_playerId));
        }

        [Test]
        public void FromPlayerId_ManyIds_NeverContainsBlockedNumber()
        {
            for (int i = 0; i < 5000; i++)
            {
                string l_name = PlayerPseudonym.FromPlayerId($"id-{i}");
                Match l_match = Regex.Match(l_name, @"(\d+)$");
                if (!l_match.Success) continue;

                int l_number = int.Parse(l_match.Groups[1].Value);
                CollectionAssert.DoesNotContain(k_blockedNumbers, l_number, $"'{l_name}' ends with a blocked number.");
            }
        }

        [Test]
        public void FromPlayerId_DifferentIds_ProduceVariety()
        {
            var l_names = new System.Collections.Generic.HashSet<string>();
            for (int i = 0; i < 200; i++) l_names.Add(PlayerPseudonym.FromPlayerId($"id-{i}"));

            Assert.Greater(l_names.Count, 190);
        }

        [Test]
        public void GetDiscriminator_ReturnsTwoHexChars()
        {
            StringAssert.IsMatch("^[0-9A-F]{2}$", PlayerPseudonym.GetDiscriminator("player-123"));
            Assert.AreEqual("00", PlayerPseudonym.GetDiscriminator(null));
        }
    }
}
