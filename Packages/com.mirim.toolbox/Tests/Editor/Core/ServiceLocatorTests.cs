using System;
using Mirim.Toolbox.Core;
using NUnit.Framework;

namespace Mirim.Toolbox.Tests.Editor
{
    public class ServiceLocatorTests
    {
        private interface IFakeService { }
        private class FakeService : IFakeService { }

        [SetUp]
        public void SetUp() => ServiceLocator.Clear();

        [TearDown]
        public void TearDown() => ServiceLocator.Clear();

        [Test]
        public void Register_ThenGet_ReturnsSameInstance()
        {
            var l_service = new FakeService();
            ServiceLocator.Register<IFakeService>(l_service);

            Assert.AreSame(l_service, ServiceLocator.Get<IFakeService>());
            Assert.IsTrue(ServiceLocator.IsRegistered<IFakeService>());
        }

        [Test]
        public void Register_Twice_KeepsFirstInstance()
        {
            var l_first = new FakeService();
            ServiceLocator.Register<IFakeService>(l_first);
            ServiceLocator.Register<IFakeService>(new FakeService());

            Assert.AreSame(l_first, ServiceLocator.Get<IFakeService>());
        }

        [Test]
        public void Get_Unregistered_Throws()
        {
            Assert.Throws<Exception>(() => ServiceLocator.Get<IFakeService>());
        }

        [Test]
        public void TryGet_Unregistered_ReturnsFalse()
        {
            Assert.IsFalse(ServiceLocator.TryGet(out IFakeService l_service));
            Assert.IsNull(l_service);
        }
    }
}
