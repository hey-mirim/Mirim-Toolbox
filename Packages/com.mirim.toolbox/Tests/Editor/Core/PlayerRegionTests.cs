using Mirim.Toolbox.Core;
using NUnit.Framework;

namespace Mirim.Toolbox.Tests.Editor
{
    public class PlayerRegionTests
    {
        [Test]
        public void GetLocalRegionCode_HasCountryAndOffset()
        {
            StringAssert.IsMatch(@"^[A-Z]{2}:-?\d+$", PlayerRegion.GetLocalRegionCode());
        }

        [TestCase("BR:-180", "BR:-120", true)]
        [TestCase("BR:-180", "US:-180", false)]
        [TestCase("BR:-180", "invalid", false)]
        [TestCase(null, "BR:-180", false)]
        public void AreSameCountry(string p_regionA, string p_regionB, bool p_expected)
        {
            Assert.AreEqual(p_expected, PlayerRegion.AreSameCountry(p_regionA, p_regionB));
        }

        [TestCase("BR:-180", "PT:0", 3f)]
        [TestCase("IN:330", "GB:0", 5.5f)]
        [TestCase("BR:-180", "BR:-180", 0f)]
        [TestCase("BR:abc", "BR:0", -1f)]
        public void GetHourDistance(string p_regionA, string p_regionB, float p_expected)
        {
            Assert.AreEqual(p_expected, PlayerRegion.GetHourDistance(p_regionA, p_regionB), 0.0001f);
        }
    }
}
